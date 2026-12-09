#include "louderme/AudioEngine.hpp"
#include <algorithm>
#include <cmath>
#include <stdexcept>

namespace louderme::audio {
namespace {
constexpr double Pi = 3.14159265358979323846;
constexpr double KneeStart = 0.88;
constexpr double KneeWidth = 1.0 - KneeStart;

// Bounded soft limiter. This is a safety stage, not a transparent true-peak limiter.
double limitOutput(double x) noexcept {
    if (!std::isfinite(x)) return 0.0;
    const auto magnitude = std::abs(x);
    if (magnitude <= KneeStart) return x;
    const auto limited = KneeStart + KneeWidth *
        std::tanh((magnitude - KneeStart) / KneeWidth);
    return std::copysign(std::min(1.0, limited), x);
}
}

AudioEngine::AudioEngine(int rate, int channels)
    : sampleRate_(rate), channels_(channels),
      smoothingCoefficient_(rate > 0
          ? 1.0 - std::exp(-1.0 / (0.005 * rate)) : 1.0),
      filters_(channels >= 1 && channels <= 8
          ? static_cast<std::size_t>(channels) : 0),
      previousFilters_(filters_.size()) {
    if (rate < 8000 || rate > 384000 || channels < 1 || channels > 8)
        throw std::invalid_argument("Unsupported sample rate or channels");
    configureFilters();
}

void AudioEngine::setBoostEnabled(bool enabled) noexcept {
    boostEnabled_ = enabled;
    targetGain_ = enabled ? boostPercent_ / 100.0 : 1.0;
    configureLimiterTarget();
}

void AudioEngine::setBoostPercent(int percent) noexcept {
    boostPercent_ = std::clamp(percent, 100, 300);
    targetGain_ = boostEnabled_ ? boostPercent_ / 100.0 : 1.0;
    configureLimiterTarget();
}

void AudioEngine::setEqEnabled(bool enabled) noexcept {
    // Reset when engaging an idle EQ bank, never midway through fade-out.
    // The processing loop continues the filter while its wet mix fades.
    // Only clear stale histories after bypass has completely settled.
    // A rapid off→on toggle during fade-out must preserve the wet bank.
    if (enabled && !eqEnabled_ && currentEqMix_ == 0.0) reset();
    eqEnabled_ = enabled;
    targetEqMix_ = enabled ? 1.0 : 0.0;
    configureLimiterTarget();
}

void AudioEngine::setEqBandsDb(
    const std::array<float, BandCount>& gainsDb) noexcept {
    std::array<float, BandCount> next{};
    for (std::size_t i = 0; i < BandCount; ++i)
        next[i] = std::isfinite(gainsDb[i])
            ? std::clamp(gainsDb[i], -10.0f, 10.0f) : 0.0f;
    if (next == bandGainsDb_) {
        hasPendingBands_ = false;
        return;
    }
    if (currentEqMix_ > 0.0 && currentBandTransition_ < 1.0) {
        // Retargeting a two-bank fade immediately would discard its still
        // audible old bank and jump to an un-warmed filter. Coalesce instead.
        pendingBandGainsDb_ = next;
        hasPendingBands_ = true;
        return;
    }
    hasPendingBands_ = false;
    startBandTransition(next);
}

void AudioEngine::startBandTransition(
    const std::array<float, BandCount>& next) noexcept {
    if (currentEqMix_ > 0.0) {
        std::copy(filters_.begin(), filters_.end(), previousFilters_.begin());
        previousBandShaped_ = currentBandShaped_;
        currentBandTransition_ = 0.0;
    } else {
        previousBandShaped_ = false;
        currentBandTransition_ = 1.0;
    }
    bandGainsDb_ = next;
    configureFilters();
    configureLimiterTarget();
}

void AudioEngine::Biquad::configurePeak(
    double sampleRate, double frequency, double gainDb) noexcept {
    // Exact identity for flat bands, including when neighbouring bands are shaped.
    if (gainDb == 0.0) {
        b0 = 1.0; b1 = b2 = a1 = a2 = 0.0;
        clear();
        return;
    }
    const auto freq = std::min(frequency, sampleRate * 0.45);
    const double omega = 2.0 * Pi * freq / sampleRate;
    const double amplitude = std::pow(10.0, gainDb / 40.0);
    const double alpha = std::sin(omega) / (2.0 * 1.2); // peaking EQ, Q=1.2
    const double a0 = 1.0 + alpha / amplitude;
    b0 = (1.0 + alpha * amplitude) / a0;
    b1 = (-2.0 * std::cos(omega)) / a0;
    b2 = (1.0 - alpha * amplitude) / a0;
    a1 = b1;
    a2 = (1.0 - alpha / amplitude) / a0;
    clear();
}

double AudioEngine::Biquad::tick(double input) noexcept {
    const double output = b0 * input + z1;
    z1 = b1 * input - a1 * output + z2;
    z2 = b2 * input - a2 * output;
    if (!std::isfinite(output) || !std::isfinite(z1) || !std::isfinite(z2)) {
        clear();
        return 0.0;
    }
    return output;
}

void AudioEngine::configureLimiterTarget() noexcept {
    // A 100% Boost, inactive EQ or active but FLAT EQ is bypass.
    // No limiter should compress the source near 0 dBFS in that state.
    const bool boosting = boostEnabled_ && boostPercent_ > 100;
    const bool shapedEq = eqEnabled_ && (currentBandShaped_ ||
        (currentBandTransition_ < 1.0 && previousBandShaped_));
    targetLimiterMix_ = boosting || shapedEq ? 1.0 : 0.0;
}

void AudioEngine::configureFilters() noexcept {
    currentBandShaped_ = std::any_of(bandGainsDb_.begin(), bandGainsDb_.end(),
        [](float gain) { return gain != 0.0f; });
    for (auto& channel : filters_)
        for (std::size_t band = 0; band < BandCount; ++band)
            channel[band].configurePeak(
                sampleRate_, CenterHz[band], bandGainsDb_[band]);
}

void AudioEngine::reset() noexcept {
    for (auto& channel : filters_)
        for (auto& band : channel) band.clear();
    for (auto& channel : previousFilters_)
        for (auto& band : channel) band.clear();
    currentBandTransition_ = 1.0;
    previousBandShaped_ = false;
    if (hasPendingBands_) {
        bandGainsDb_ = pendingBandGainsDb_;
        hasPendingBands_ = false;
        configureFilters();
    }
    configureLimiterTarget();
}

void AudioEngine::process(float* samples, std::size_t frames) noexcept {
    if (!samples || frames == 0) return;
    for (std::size_t frame = 0; frame < frames; ++frame) {
        currentGain_ += smoothingCoefficient_ * (targetGain_ - currentGain_);
        currentEqMix_ += smoothingCoefficient_ * (targetEqMix_ - currentEqMix_);
        limiterMix_ += smoothingCoefficient_ * (targetLimiterMix_ - limiterMix_);
        if (std::abs(targetLimiterMix_ - limiterMix_) < 1e-7)
            limiterMix_ = targetLimiterMix_;
        // Snap only when inaudibly close so a fully bypassed EQ uses no
        // biquad work and never drifts from bit-exact dry samples.
        if (std::abs(targetEqMix_ - currentEqMix_) < 1e-7)
            currentEqMix_ = targetEqMix_;
        if (hasPendingBands_ && (currentBandTransition_ >= 1.0 || currentEqMix_ == 0.0)) {
            hasPendingBands_ = false;
            startBandTransition(pendingBandGainsDb_);
        }
        if (currentBandTransition_ < 1.0) {
            // Finite 5-ms linear fade guarantees bounded retarget delay.
            currentBandTransition_ = std::min(1.0,
                currentBandTransition_ + 1.0 / (0.005 * sampleRate_));
            if (currentBandTransition_ >= 1.0) {
                previousBandShaped_ = false;
                configureLimiterTarget();
            }
        }
        for (int channel = 0; channel < channels_; ++channel) {
            const auto index = frame * static_cast<std::size_t>(channels_) +
                static_cast<std::size_t>(channel);
            const double dry = std::isfinite(samples[index])
                ? static_cast<double>(samples[index]) : 0.0;
            double value = dry;
            if (currentEqMix_ > 0.0 &&
                (currentBandShaped_ || (currentBandTransition_ < 1.0 && previousBandShaped_))) {
                double wet = dry;
                if (currentBandShaped_)
                    for (auto& filter : filters_[channel])
                        wet = filter.tick(wet);
                if (currentBandTransition_ < 1.0) {
                    double previousWet = dry;
                    if (previousBandShaped_)
                        for (auto& filter : previousFilters_[channel])
                            previousWet = filter.tick(previousWet);
                    wet = previousWet + currentBandTransition_ * (wet - previousWet);
                }
                value = dry + currentEqMix_ * (wet - dry);
            }
            const double gained = value * currentGain_;
            // At true unity/flat bypass preserve full-scale input EXACTLY;
            // the previous always-on knee compressed valid 0.9..1.0 PCM.
            // Fade in soft limiting with processing to avoid a knee jump
            // when changing presets, while still respecting [-1, 1].
            const double output = limiterMix_ == 0.0 ? gained :
                gained + limiterMix_ * (limitOutput(gained) - gained);
            samples[index] = static_cast<float>(std::clamp(
                std::isfinite(output) ? output : 0.0, -1.0, 1.0));
        }
    }
}
} // namespace louderme::audio
