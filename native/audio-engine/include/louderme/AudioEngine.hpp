#pragma once
#include <array>
#include <cstddef>
#include <vector>

namespace louderme::audio {
// Portable, Michel's Lab-owned PCM processor; OS audio routing is a separate adapter.
class AudioEngine final {
public:
    static constexpr std::size_t BandCount = 7;
    // Shared product band order: Android UI + stable Desktop Equalizer APO.
    // Native experimental DSP must map the same slider index to the same Hz.
    static constexpr std::array<float, BandCount> CenterHz{
        60.0f, 150.0f, 400.0f, 1000.0f, 2500.0f, 6000.0f, 12000.0f
    };
    AudioEngine(int sampleRate, int channels);
    int sampleRate() const noexcept { return sampleRate_; }
    int channels() const noexcept { return channels_; }
    // Call setters from the audio thread or while processing is stopped.
    void setBoostEnabled(bool enabled) noexcept;
    void setBoostPercent(int percent) noexcept;
    void setEqEnabled(bool enabled) noexcept;
    // Exact product frequencies only. A nonzero unavailable band rejects
    // the entire request without changing either filter bank or pending intent.
    unsigned supportedEqMask() const noexcept;
    bool setEqBandsDb(const std::array<float, BandCount>& gainsDb) noexcept;
    void reset() noexcept;
    // In-place interleaved normalized float32 PCM. Invalid inputs are sanitized;
    // shared per-frame sample-peak reduction preserves relative channel balance.
    // No allocations in process(); no true-peak or acoustic guarantee.
    void process(float* samples, std::size_t frames) noexcept;

private:
    struct Biquad {
        double b0{1}, b1{0}, b2{0}, a1{0}, a2{0};
        double z1{0}, z2{0};
        void configurePeak(double sampleRate, double centerHz, double gainDb) noexcept;
        void clear() noexcept { z1 = z2 = 0; }
        double tick(double x) noexcept;
    };
    // Preserve recursive state for unchanged coefficients when retargeting
    // a live bank. A null previous configuration requests a full rebuild.
    void configureFilters(const std::array<float, BandCount>* previous = nullptr) noexcept;
    void configureLimiterTarget() noexcept;
    void startBandTransition(const std::array<float, BandCount>& gains) noexcept;
    int sampleRate_;
    int channels_;
    bool boostEnabled_{false};
    bool eqEnabled_{false};
    int boostPercent_{100};
    double currentGain_{1.0};
    double targetGain_{1.0};
    // Crossfade between dry and seven-band EQ to avoid abrupt bypass clicks.
    double currentEqMix_{0.0};
    double targetEqMix_{0.0};
    double smoothingCoefficient_;
    // Limit only when non-flat processing is active, fade its engagement to
    // avoid an instantaneous crest change when Boost/EQ toggles.
    double limiterMix_{0.0};
    double targetLimiterMix_{0.0};
    std::array<float, BandCount> bandGainsDb_{};
    std::vector<std::array<Biquad, BandCount>> filters_;
    // Preallocated previous EQ bank permits click-safe in-flight band changes.
    std::vector<std::array<Biquad, BandCount>> previousFilters_;
    double currentBandTransition_{1.0};
    // One latest-wins request while the two preallocated banks are fading.
    std::array<float, BandCount> pendingBandGainsDb_{};
    bool hasPendingBands_{false};
    bool previousBandShaped_{false};
    bool currentBandShaped_{false};
};
} // namespace louderme::audio
