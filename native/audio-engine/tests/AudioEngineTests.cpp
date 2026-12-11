#include "louderme/AudioEngine.hpp"
#include <algorithm>
#include <array>
#include <cmath>
#include <cstring>
#include <iostream>
#include <limits>
#include <stdexcept>
#include <vector>

using louderme::audio::AudioEngine;

void check(bool condition, const char* message) {
    if (!condition) throw std::runtime_error(message);
}
double rms(const std::vector<float>& data, std::size_t offset) {
    double sum = 0.0;
    for (std::size_t i = offset; i < data.size(); ++i)
        sum += static_cast<double>(data[i]) * data[i];
    return std::sqrt(sum / (data.size() - offset));
}
void unityAndBoost() {
    AudioEngine engine(48000, 1);
    std::vector<float> mono(6000, 0.1f);
    engine.process(mono.data(), mono.size());
    check(std::abs(mono.back() - 0.1f) < 0.00001f, "unity gain");
    engine.setBoostPercent(150);
    engine.setBoostEnabled(true);
    std::fill(mono.begin(), mono.end(), 0.1f);
    engine.process(mono.data(), mono.size());
    check(std::abs(mono.back() - 0.15f) < 0.001f, "150% gain");
    engine.setBoostPercent(300);
    std::fill(mono.begin(), mono.end(), 0.1f);
    engine.process(mono.data(), mono.size());
    check(std::abs(mono.back() - 0.30f) < 0.001f, "300% DSP gain");
    engine.setBoostEnabled(false);
    std::fill(mono.begin(), mono.end(), 0.1f);
    engine.process(mono.data(), mono.size());
    check(std::abs(mono.back() - 0.1f) < 0.001f, "boost disable");
}
void limiterAndChannels() {
    AudioEngine engine(48000, 2);
    engine.setBoostPercent(300);
    engine.setBoostEnabled(true);
    std::vector<float> pcm(12000, 0.95f);
    for (std::size_t i = 1; i < pcm.size(); i += 2) pcm[i] = -0.95f;
    engine.process(pcm.data(), pcm.size() / 2);
    for (float v : pcm)
        check(std::isfinite(v) && v >= -1.0f && v <= 1.0f, "full-scale overflow");
    check(pcm.back() < 0.0f, "channel sign");
}
void equalizerFrequencyResponse() {
    constexpr int rate = 48000;
    constexpr int frames = rate;
    constexpr std::array<float, AudioEngine::BandCount> productBands{
        60.0f, 150.0f, 400.0f, 1000.0f, 2500.0f, 6000.0f, 12000.0f
    };
    check(AudioEngine::CenterHz == productBands,
          "Native seven-band ordering differs from Android/Desktop product EQ");
    // One independent 48-kHz DSP instance per advertised band. Each peak
    // must affect the ACTUAL tone at its own frequency, not only a hardcoded
    // legacy index. Synthetic low-amplitude PCM cannot prove physical audio.
    for (std::size_t band = 0; band < AudioEngine::BandCount; ++band) {
        AudioEngine engine(rate, 1);
        std::array<float, AudioEngine::BandCount> gains{};
        gains[band] = 8.0f;
        engine.setEqBandsDb(gains);
        engine.setEqEnabled(true);
        std::vector<float> original(frames), treated(frames);
        for (int frame = 0; frame < frames; ++frame) {
            const float sample = 0.02f * static_cast<float>(
                std::sin(2.0 * 3.14159265358979323846 *
                         productBands[band] * frame / rate));
            original[frame] = treated[frame] = sample;
        }
        engine.process(treated.data(), treated.size());
        const double ratio = rms(treated, frames / 2) /
                             rms(original, frames / 2);
        check(ratio > 1.85 && ratio < 3.15,
              "Configured EQ band fails response at advertised center Hz");
    }

    AudioEngine bypassEngine(rate, 1);
    std::array<float, AudioEngine::BandCount> oneKhz{};
    oneKhz[3] = 8.0f; // index 3 is 1 kHz in all product EQs.
    bypassEngine.setEqBandsDb(oneKhz);
    bypassEngine.setEqEnabled(true);
    std::vector<float> warm(frames, 0.05f);
    bypassEngine.process(warm.data(), warm.size());
    bypassEngine.setEqEnabled(false);
    std::vector<float> bypass(frames, 0.05f);
    bypassEngine.process(bypass.data(), bypass.size());
    check(std::abs(bypass.back() - 0.05f) < 0.0001f, "EQ bypass");
}
// An abrupt EQ bypass used to jump from a strongly boosted 1 kHz crest
// to the unprocessed sample in a single frame (an audible click). The wet/dry
// ramp must preserve the first frame and settle to exact dry output.
void smoothEqBypassTransition() {
    constexpr int sampleRate = 48000;
    AudioEngine engine(sampleRate, 1);
    std::array<float, AudioEngine::BandCount> eq{};
    eq[3] = 10.0f;
    engine.setEqBandsDb(eq);
    engine.setEqEnabled(true);

    // End one sample before the crest, then switch EQ off at the crest.
    std::vector<float> warm(sampleRate + 12);
    for (std::size_t frame = 0; frame < warm.size(); ++frame)
        warm[frame] = 0.08f * static_cast<float>(std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * frame / sampleRate));
    engine.process(warm.data(), warm.size());
    check(warm.back() > 0.18f, "EQ wet baseline not established");

    engine.setEqEnabled(false);
    float firstDry = 0.08f; // Next input frame: 1 kHz sine crest.
    engine.process(&firstDry, 1);
    check(firstDry > 0.14f && firstDry < 0.30f,
          "EQ bypass jumped immediately instead of fading");

    std::vector<float> settle(9600, 0.04f);
    engine.process(settle.data(), settle.size());
    check(std::abs(settle.back() - 0.04f) < 0.00001f,
          "EQ bypass did not settle to exact dry PCM");

    engine.setEqEnabled(true);
    float firstWet = 0.08f;
    engine.process(&firstWet, 1);
    check(std::abs(firstWet - 0.08f) < 0.005f,
          "EQ enable caused an abrupt gain jump");

    // Multichannel bypass must not introduce bleed during a fade.
    AudioEngine stereo(sampleRate, 2);
    stereo.setEqBandsDb(eq);
    stereo.setEqEnabled(true);
    std::vector<float> interleaved(4096 * 2, 0.0f);
    for (std::size_t i = 0; i < interleaved.size(); i += 2)
        interleaved[i] = 0.06f;
    stereo.process(interleaved.data(), 4096);
    stereo.setEqEnabled(false);
    stereo.process(interleaved.data(), 4096);
    for (std::size_t i = 1; i < interleaved.size(); i += 2)
        check(interleaved[i] == 0.0f, "EQ transition leaked into silent channel");
}

// Live EQ slider moves must fade between filter banks rather than resetting
// the active biquads and abruptly swapping their gain.
void smoothEqBandUpdate() {
    constexpr int rate = 48000;
    AudioEngine engine(rate, 1);
    std::array<float, AudioEngine::BandCount> bands{};
    bands[3] = 10.0f;
    engine.setEqBandsDb(bands);
    engine.setEqEnabled(true);

    std::vector<float> warm(rate + 12);
    for (std::size_t i = 0; i < warm.size(); ++i)
        warm[i] = 0.05f * static_cast<float>(std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * i / rate));
    engine.process(warm.data(), warm.size());
    check(warm.back() > 0.12f, "Live EQ baseline not established");

    bands[3] = -10.0f;
    engine.setEqBandsDb(bands);
    float first = 0.05f; // Continue the same tone at its crest.
    engine.process(&first, 1);
    check(first > 0.10f && first < 0.19f,
          "Live EQ band change jumped to new filter response in one sample");

    std::vector<float> next(rate), original(rate);
    for (int i = 0; i < rate; ++i)
        next[i] = original[i] = 0.05f * static_cast<float>(std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * (i + 13) / rate));
    engine.process(next.data(), next.size());
    check(rms(next, rate / 2) < 0.55 * rms(original, rate / 2),
          "Live EQ attenuation did not settle to the new -10 dB band");

    // The second channel must remain absolutely silent during dual-bank fade.
    AudioEngine stereo(rate, 2);
    bands[3] = 10.0f;
    stereo.setEqBandsDb(bands);
    stereo.setEqEnabled(true);
    std::vector<float> interleaved(4096 * 2, 0.0f);
    for (std::size_t i = 0; i < interleaved.size(); i += 2)
        interleaved[i] = 0.04f;
    stereo.process(interleaved.data(), 4096);
    bands[3] = -10.0f;
    stereo.setEqBandsDb(bands);
    stereo.process(interleaved.data(), 4096);
    for (std::size_t i = 1; i < interleaved.size(); i += 2)
        check(interleaved[i] == 0.0f, "Live EQ change leaked to silent channel");
}

// A second command during a fade must not throw away the audible old
// bank. Compare the exact PCM before the first fade ends, then verify the
// newest request really reaches steady state without allocating a third bank.
void rapidEqRetargetKeepsContinuity() {
    constexpr int rate = 48000;
    AudioEngine reference(rate, 2), changed(rate, 2);
    std::array<float, AudioEngine::BandCount> bands{};
    bands[3] = 10.0f;
    for (auto* engine : {&reference, &changed}) {
        engine->setEqBandsDb(bands);
        engine->setEqEnabled(true);
    }
    auto tone = [rate](int offset, int frames) {
        std::vector<float> pcm(static_cast<size_t>(frames) * 2, 0.0f);
        for (int f = 0; f < frames; ++f)
            pcm[static_cast<size_t>(f) * 2] = 0.04f * static_cast<float>(
                std::sin(2.0 * 3.14159265358979323846 * 1000.0 * (offset + f) / rate));
        return pcm;
    };
    auto a = tone(0, 4800), b = a;
    reference.process(a.data(), 4800); changed.process(b.data(), 4800);
    bands[3] = -10.0f;
    reference.setEqBandsDb(bands); changed.setEqBandsDb(bands);
    a = tone(4800, 60); b = a;
    reference.process(a.data(), 60); changed.process(b.data(), 60);
    bands[3] = 2.0f; changed.setEqBandsDb(bands);
    bands[3] = 8.0f; changed.setEqBandsDb(bands);
    a = tone(4860, 100); b = a;
    reference.process(a.data(), 100); changed.process(b.data(), 100);
    check(a == b, "Rapid EQ retarget discarded audible filter bank during fade");
    a = tone(4960, rate); b = a;
    changed.process(b.data(), rate);
    double inputPower = 0.0, outputPower = 0.0;
    for (size_t i = b.size() / 2; i < b.size(); i += 2) {
        inputPower += a[i] * a[i]; outputPower += b[i] * b[i];
        check(b[i+1] == 0.0f, "Coalesced EQ leaked to another channel");
    }
    const double gain = std::sqrt(outputPower / inputPower);
    check(gain > 2.35 && gain < 2.65, "Latest 8 dB EQ command did not settle");
}

// A user may toggle EQ off then on faster than one PCM callback. With no
// processed audio between those commands the result must be identical to
// uninterrupted EQ (filter history must not be reset).
void rapidEqTogglePreservesHistory() {
    AudioEngine steady(48000, 1), toggled(48000, 1);
    std::array<float, AudioEngine::BandCount> bands{};
    bands[3] = 10.0f;
    for (auto* engine : {&steady, &toggled}) {
        engine->setEqBandsDb(bands);
        engine->setEqEnabled(true);
    }
    std::vector<float> warm(3000);
    for (std::size_t i = 0; i < warm.size(); ++i)
        warm[i] = 0.05f * static_cast<float>(std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * i / 48000.0));
    std::vector<float> copied = warm;
    steady.process(warm.data(), warm.size());
    toggled.process(copied.data(), copied.size());
    toggled.setEqEnabled(false);
    toggled.setEqEnabled(true);
    std::vector<float> a(256), b(256);
    for (std::size_t i = 0; i < a.size(); ++i)
        a[i] = b[i] = 0.05f * static_cast<float>(std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * (i + 3000) / 48000.0));
    steady.process(a.data(), a.size());
    toggled.process(b.data(), b.size());
    for (std::size_t i = 0; i < a.size(); ++i)
        check(std::abs(a[i] - b[i]) < 0.000001f,
              "Rapid EQ off-on reset live filter history");
}

// A clean native DSP must NOT change full-scale music when boost and EQ
// are off. The previous always-on soft-knee compressed 0.88..1.0 peaks.
void transparentFullScaleBypass() {
    for (int rate : {44100, 48000, 96000}) {
        AudioEngine engine(rate, 2);
        const std::array<float, 10> peaks{
            -1.0f, -0.9999f, -0.96f, -0.90f, -0.88f,
            -0.0f, 0.88f, 0.92f, 0.9999f, 1.0f
        };
        std::vector<float> pcm;
        pcm.reserve(8000);
        for (int i = 0; i < 800; ++i)
            pcm.insert(pcm.end(), peaks.begin(), peaks.end());
        auto original = pcm;
        engine.process(pcm.data(), pcm.size() / 2);
        check(pcm == original, "unity bypass compressed full-scale PCM");
        engine.setBoostPercent(300);
        engine.setBoostEnabled(false);
        pcm = original;
        engine.process(pcm.data(), pcm.size() / 2);
        check(pcm == original, "disabled 300% Boost altered dry PCM");
        engine.setEqEnabled(true); // all seven gains at EXACT 0 dB
        pcm = original;
        engine.process(pcm.data(), pcm.size() / 2);
        check(std::memcmp(pcm.data(), original.data(), pcm.size() * sizeof(float)) == 0,
              "flat enabled EQ altered dry PCM bits");
        engine.setEqEnabled(false);
        pcm = original;
        engine.process(pcm.data(), pcm.size() / 2);
        check(std::memcmp(pcm.data(), original.data(), pcm.size() * sizeof(float)) == 0,
              "return to flat bypass changed PCM bits");
    }
}

// A high-band slider edit must not erase the low-frequency recursive
// history. Exercise the actual two-bank PCM path across rates and layouts,
// compare to an independently warmed reference with untouched 60 Hz EQ.
void unchangedBassSurvivesTrebleRetarget() {
    for (int rate : {32000, 48000, 96000, 192000}) {
        AudioEngine reference(rate, 2), changed(rate, 2);
        std::array<float, AudioEngine::BandCount> eq{};
        eq[0] = 10.0f;
        for (auto* e : {&reference, &changed}) {
            e->setEqBandsDb(eq);
            e->setEqEnabled(true);
        }
        auto tone = [rate](int offset, int frames) {
            std::vector<float> pcm(static_cast<size_t>(frames) * 2, 0.0f);
            for (int i = 0; i < frames; ++i)
                pcm[static_cast<size_t>(i) * 2] = 0.04f * static_cast<float>(
                    std::sin(2.0 * 3.14159265358979323846 * 60.0 * (offset+i) / rate));
            return pcm;
        };
        auto a = tone(0, rate), b = a;
        reference.process(a.data(), rate); changed.process(b.data(), rate);
        check(a == b, "Independent warmed bass references differ");
        eq[6] = -10.0f;
        changed.setEqBandsDb(eq);
        // Also retarget during the existing fade: latest-wins must retain
        // the same untouched bass history in subsequent bank swaps.
        const int first = rate / 500;
        a = tone(rate, first); b = a;
        reference.process(a.data(), first); changed.process(b.data(), first);
        eq[6] = 8.0f;
        changed.setEqBandsDb(eq);
        const int frames = rate / 40;
        a = tone(rate + first, frames); b = a;
        reference.process(a.data(), frames);
        for (int f = 0; f < frames;) {
            const int n = std::min(frames-f, 1+f%127);
            changed.process(b.data()+2*f, n); f += n;
        }
        const double ratio = rms(b, 0) / rms(a, 0);
        check(ratio > 0.98 && ratio < 1.02,
              "Unrelated EQ retarget erased unchanged bass history");
        for (size_t i = 0; i < b.size(); i += 2) {
            check(std::abs(b[i] - a[i]) < 0.003f,
                  "Treble edit produced unrelated bass transient");
            check(b[i+1] == 0.0f, "Retarget leaked into silent lane");
        }
        // Reset must still clear all histories, even with unchanged gains.
        changed.reset();
         auto silent = std::vector<float>(rate / 10 * 2, 0.0f);
        changed.process(silent.data(), silent.size()/2);
        check(std::all_of(silent.begin(), silent.end(), [](float x) { return x == 0.0f; }),
              "Explicit reset retained stale recursive audio");
    }
    std::cout << "PASS: live treble retarget preserves unchanged 60 Hz history across four rates and fragmented PCM; explicit reset clears history\n";
}

void exactDryAfterActiveBoost() {
    for (int rate : {8000, 44100, 48000, 192000, 384000}) {
        AudioEngine engine(rate, 2);
        engine.setBoostPercent(300); engine.setBoostEnabled(true);
        std::vector<float> warm(static_cast<size_t>(rate / 5) * 2, 0.1f);
        engine.process(warm.data(), warm.size()/2);
        check(std::abs(warm.back()-0.3f) < 0.000001f, "Active Boost failed to settle");
        engine.setBoostEnabled(false);
        // 85 ms reaches the existing 1e-7 snap threshold, but still
        // distinguishes the old asymptotic residual from true unity.
        warm.resize(static_cast<size_t>(rate * 85 / 1000) * 2);
        std::fill(warm.begin(), warm.end(), 0.0f);
        engine.process(warm.data(), warm.size()/2);
        std::array<float, 10> dry{ -0.0f, 0.0f, -1.0f, 1.0f, -0.99f, 0.99f,
            -0.125f, 0.125f, -0.001f, 0.001f };
        const auto expected = dry;
        engine.process(dry.data(), dry.size()/2);
        check(std::memcmp(dry.data(), expected.data(), sizeof(dry)) == 0,
              "Settled active-to-dry Boost did not return exact PCM");
    }
    std::cout << "PASS: active 300% Boost settles to bit-exact dry PCM at five rates\n";
}

void limiterEngagementAndSafeBoundaries() {
    constexpr int rate = 48000;
    AudioEngine engine(rate, 1);
    // At 0.99 normalized input, the old always-on limiter immediately
    // changed the sample even before Boost/EQ was turned on.
    float untouched = 0.99f;
    engine.process(&untouched, 1);
    check(untouched == 0.99f, "limiter changed dry 0.99 peak");
    engine.setBoostPercent(250);
    engine.setBoostEnabled(true);
    float first = 0.99f;
    engine.process(&first, 1);
    check(first > 0.97f && first <= 1.0f,
          "turning Boost on introduced abrupt dry-to-knee compression");
    std::vector<float> pcm(rate, 0.99f);
    engine.process(pcm.data(), pcm.size());
    for (const float v : pcm)
        check(std::isfinite(v) && v >= -1.0f && v <= 1.0f,
              "engaging Boost exceeded bounded float PCM");
    float limited = 0.4f; // 250% pre-limiter -> 1.0 peak
    engine.process(&limited, 1);
    check(limited > 0.90f && limited < 0.995f,
          "active Boost did not engage the soft knee at 0 dBFS");
    engine.setBoostEnabled(false);
    std::vector<float> off(rate, 0.99f);
    engine.process(off.data(), off.size());
    check(off.back() == 0.99f,
          "limiter remained active after fully settled Boost bypass");

    // EQ on/off should fade limiter engagement independently. A 0 dB EQ
    // should never cause the limiter's knee to engage at all.
    std::array<float, AudioEngine::BandCount> bands{};
    bands[3] = 10.0f;
    engine.setEqBandsDb(bands);
    engine.setEqEnabled(true);
    std::vector<float> wet(rate, 0.91f);
    engine.process(wet.data(), wet.size());
    for (const float sample : wet)
        check(std::isfinite(sample) && std::abs(sample) <= 1.0f,
              "EQ with active limiter produced unsafe PCM");
    engine.setEqEnabled(false);
    std::vector<float> restore(rate, -0.99f);
    engine.process(restore.data(), restore.size());
    check(restore.back() == -0.99f,
          "disabled EQ kept compressing high-amplitude dry PCM");

    // Any invalid source float still becomes safe regardless of whether
    // the limiter is enabled: no NaN or infinity reaches speakers.
    std::vector<float> invalid{
        std::numeric_limits<float>::quiet_NaN(),
        std::numeric_limits<float>::infinity(),
        -std::numeric_limits<float>::infinity(),
        2.0f, -2.0f
    };
    engine.process(invalid.data(), invalid.size());
    for (const float value : invalid)
        check(std::isfinite(value) && value >= -1.0f && value <= 1.0f,
              "invalid or out-of-range PCM escaped dry bypass");
}

// Saturation must preserve the relative amplitudes of a frame rather than
// independently crushing only the louder speaker. All layouts use the same
// shared sample-peak reduction; this is not look-ahead/true-peak limiting.
void linkedLimiterPreservesSpatialBalance() {
    constexpr float peak = 0.8f;
    for (int rate : {8000, 44100, 48000, 96000, 192000, 384000}) {
        for (int channels : {1, 2, 6, 8}) {
            AudioEngine engine(rate, channels);
            engine.setBoostPercent(300);
            engine.setBoostEnabled(true);
            const size_t n = static_cast<size_t>(rate / 4);
            std::vector<float> pcm(n * static_cast<size_t>(channels));
            const std::array<float, 8> input{peak, -0.2f, 0.4f, 0.0f, -0.1f, 0.05f, -0.6f, 0.3f};
            for (size_t frame = 0; frame < n; ++frame)
                for (int ch = 0; ch < channels; ++ch)
                    pcm[frame * static_cast<size_t>(channels) + static_cast<size_t>(ch)] = input[ch];
            engine.process(pcm.data(), n);
            for (size_t frame = 0; frame < n; ++frame) {
                const size_t offset = frame * static_cast<size_t>(channels);
                const float loud = pcm[offset];
                check(loud > 0.0f && loud <= 1.0f, "linked limiter exceeded sample ceiling");
                for (int ch = 0; ch < channels; ++ch) {
                    const auto actual = pcm[offset + static_cast<size_t>(ch)];
                    check(std::isfinite(actual) && std::abs(actual) <= 1.0f,
                          "linked limiter produced unsafe PCM");
                    check(std::abs(actual - loud * (input[ch] / peak)) < 0.000002f,
                          "linked limiter altered stereo/surround amplitude ratio");
                }
            }
            // Low-level PCM remains a real 3x boost, no unnecessary gain reduction.
            std::fill(pcm.begin(), pcm.end(), 0.05f);
            engine.process(pcm.data(), n);
            check(std::abs(pcm.back() - 0.15f) < 0.00001f, "linked limiter altered quiet gain");
            engine.setBoostEnabled(false);
            std::fill(pcm.begin(), pcm.end(), 0.8f);
            engine.process(pcm.data(), n);
            check(std::abs(pcm.back() - 0.8f) < 0.00001f, "linked limiter failed dry return");
        }
    }
    // Combined EQ + Boost must not create inter-channel bleed or alter
    // relative amplitude for identical-phase, proportional input lanes.
    AudioEngine shaped(48000, 2);
    std::array<float, AudioEngine::BandCount> bands{};
    bands[3] = 10.0f;
    shaped.setEqBandsDb(bands); shaped.setEqEnabled(true);
    shaped.setBoostPercent(300); shaped.setBoostEnabled(true);
    std::vector<float> audio(96000);
    for (size_t i = 0; i < audio.size()/2; ++i) {
        const float sample = 0.8f * static_cast<float>(std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * i / 48000));
        audio[2*i] = sample; audio[2*i+1] = -sample / 4;
    }
    shaped.process(audio.data(), audio.size()/2);
    for (size_t i = 0; i < audio.size()/2; ++i)
        check(std::abs(audio[2*i+1] + audio[2*i]/4) < 0.000002f,
              "combined EQ + linked limiter broke proportional channels");
    std::cout << "PASS: linked sample ceiling, stereo/surround balance, quiet gain and combined EQ (24 rate/layout pairs)\n";
}

// A finite but non-normalized float must not poison recursive filter state.
// Match a deliberately normalized reference, including subsequent quiet PCM.
void malformedPcmDoesNotPoisonEq() {
    for (int rate : {8000, 48000, 192000}) {
        AudioEngine actual(rate, 2), reference(rate, 2);
        std::array<float, AudioEngine::BandCount> bands{};
        bands[0] = 10.0f; bands[3] = -4.0f;
        for (auto* e : {&actual, &reference}) {
            e->setEqBandsDb(bands); e->setEqEnabled(true);
            e->setBoostPercent(300); e->setBoostEnabled(true);
        }
        std::vector<float> warm(static_cast<size_t>(rate), 0.0f);
        for (size_t i = 0; i < warm.size(); i += 2) warm[i] = 0.01f;
        auto copy = warm;
        actual.process(warm.data(), warm.size()/2);
        reference.process(copy.data(), copy.size()/2);
        std::array<float, 6> bad{std::numeric_limits<float>::max(), 0.0f,
            -std::numeric_limits<float>::max(), 0.0f,
            std::numeric_limits<float>::quiet_NaN(), 0.0f};
        std::array<float, 6> normalized{1.0f, 0.0f, -1.0f, 0.0f, 0.0f, 0.0f};
        actual.process(bad.data(), 3); reference.process(normalized.data(), 3);
        check(bad == normalized, "malformed PCM was not normalized before DSP");
        std::vector<float> tail(static_cast<size_t>(rate), 0.0f), expected = tail;
        actual.process(tail.data(), tail.size()/2); reference.process(expected.data(), expected.size()/2);
        check(tail == expected, "invalid finite PCM poisoned subsequent recursive EQ history");
        for (size_t i = 1; i < tail.size(); i += 2)
            check(tail[i] == 0.0f, "malformed PCM leaked into silent channel");
    }
    std::cout << "PASS: finite oversized/NaN PCM normalized before recursive EQ; subsequent tail matches reference\n";
}

void limiterPacketBoundaryParity() {
    constexpr int rate = 48000;
    AudioEngine whole(rate, 2), fragmented(rate, 2);
    for (auto* engine : {&whole, &fragmented}) {
        engine->setBoostPercent(150);
        engine->setBoostEnabled(true);
    }
    std::vector<float> a(24000), b(24000);
    for (std::size_t i = 0; i < a.size(); ++i) {
        a[i] = static_cast<float>(0.94 * std::sin(
            2.0 * 3.14159265358979323846 * 1000.0 * i / (rate * 2)));
        b[i] = a[i];
    }
    whole.process(a.data(), a.size() / 2);
    std::size_t done = 0;
    while (done < b.size() / 2) {
        const std::size_t frames = std::min<std::size_t>(
            (done % 17) + 1, b.size() / 2 - done);
        fragmented.process(b.data() + 2 * done, frames);
        done += frames;
    }
    check(a == b, "limiter activation differs across PCM packet boundaries");
}

void exactBandCapability() {
    for (const auto rate : {8000, 11025, 16000, 22050, 24000, 32000, 48000, 192000}) {
        AudioEngine a(rate, 2), b(rate, 2);
        unsigned expected = 0;
        for (std::size_t i = 0; i < AudioEngine::BandCount; ++i)
            if (AudioEngine::CenterHz[i] * 20.0 < rate * 9.0) expected |= 1u << i;
        check(a.supportedEqMask() == expected, "Incorrect exact EQ capability mask");
        std::array<float, AudioEngine::BandCount> gains{};
        gains[0] = 4;
        check(a.setEqBandsDb(gains) && b.setEqBandsDb(gains), "Supported low band rejected");
        a.setEqEnabled(true); b.setEqEnabled(true);
        for (std::size_t i = 0; i < gains.size(); ++i) {
            if (expected & (1u << i)) continue;
            auto bad = gains; bad[0] = -4; bad[i] = 10;
            check(!a.setEqBandsDb(bad), "Unavailable band silently aliased");
        }
        std::vector<float> x(static_cast<std::size_t>(rate) * 2), y;
        for (std::size_t i = 0; i < x.size()/2; ++i) {
            x[2*i] = 0.03f * static_cast<float>(std::sin(2 * 3.141592653589793 * 60 * i / rate));
            x[2*i+1] = -x[2*i] / 2;
        }
        y = x;
        a.process(x.data(), x.size()/2); b.process(y.data(), y.size()/2);
        check(x == y, "Rejected EQ command changed prior valid PCM");
    }
    check(AudioEngine(8000, 1).supportedEqMask() == 0x1f &&
          AudioEngine(16000, 1).supportedEqMask() == 0x3f &&
          AudioEngine(32000, 1).supportedEqMask() == 0x7f,
          "Low-rate product frequency boundary changed");
    std::cout << "PASS: exact EQ band capability, no Nyquist alias and atomic invalid-control rejection at eight rates\n";
}

void invalidAndFormats() {
    bool failed = false;
    try { AudioEngine invalid(48000, 0); }
    catch (const std::invalid_argument&) { failed = true; }
    check(failed, "invalid channels accepted");
    for (int rate : {44100, 48000, 96000}) {
        AudioEngine engine(rate, 8);
        engine.setEqEnabled(true);
        std::vector<float> samples(800, 0.0f);
        for (std::size_t i = 0; i < samples.size(); i += 8)
            samples[i] = 0.1f;
        samples[80] = std::numeric_limits<float>::quiet_NaN();
        engine.process(samples.data(), samples.size() / 8);
        for (float v : samples) check(std::isfinite(v), "invalid PCM passed");
        for (std::size_t i = 0; i < samples.size(); i += 8)
            for (std::size_t c = 1; c < 8; ++c)
                check(samples[i+c] == 0, "channel bleed");
    }
}
int main() {
    try {
        unityAndBoost();
        limiterAndChannels();
        equalizerFrequencyResponse();
        smoothEqBypassTransition();
        smoothEqBandUpdate();
        rapidEqTogglePreservesHistory();
        rapidEqRetargetKeepsContinuity();
        unchangedBassSurvivesTrebleRetarget();
        transparentFullScaleBypass();
        exactDryAfterActiveBoost();
        limiterEngagementAndSafeBoundaries();
        limiterPacketBoundaryParity();
        linkedLimiterPreservesSpatialBalance();
        malformedPcmDoesNotPoisonEq();
        exactBandCapability();
        invalidAndFormats();
        std::cout << "LouderME native DSP: tests passed\n";
        return 0;
    } catch (const std::exception& ex) {
        std::cerr << "FAIL: " << ex.what() << '\n';
        return 1;
    }
}
