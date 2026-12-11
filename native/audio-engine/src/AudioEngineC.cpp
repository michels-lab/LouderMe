#define LOUDERME_AUDIO_ENGINE_EXPORTS
#include "louderme/AudioEngineC.h"
#include "louderme/AudioEngine.hpp"

#include <array>
#include <cmath>
#include <limits>
#include <memory>
#include <new>

using louderme::audio::AudioEngine;

extern "C" {

uint32_t louderme_abi_version(void) { return 1; }

louderme_engine_handle louderme_engine_create(int sample_rate, int channels) {
    try {
        return static_cast<void*>(new AudioEngine(sample_rate, channels));
    } catch (...) {
        return nullptr;
    }
}

void louderme_engine_destroy(louderme_engine_handle handle) {
    delete static_cast<AudioEngine*>(handle);
}

int louderme_engine_set_boost(louderme_engine_handle handle, int enabled, int percent) {
    if (!handle || (enabled != 0 && enabled != 1) || percent < 100 || percent > 300) return -1;
    auto& engine = *static_cast<AudioEngine*>(handle);
    engine.setBoostPercent(percent);
    engine.setBoostEnabled(enabled != 0);
    return 0;
}

uint32_t louderme_engine_supported_eq_mask(louderme_engine_handle handle) {
    return handle ? static_cast<AudioEngine*>(handle)->supportedEqMask() : 0;
}

int louderme_engine_set_eq(
    louderme_engine_handle handle, int enabled, const float* gains) {
    if (!handle || !gains || (enabled != 0 && enabled != 1)) return -1;
    auto& engine = *static_cast<AudioEngine*>(handle);
    std::array<float, AudioEngine::BandCount> bands{};
    for (size_t i = 0; i < bands.size(); ++i) {
        if (!std::isfinite(gains[i]) || gains[i] < -10.0f || gains[i] > 10.0f)
            return -1;
        bands[i] = gains[i];
    }
    if (!engine.setEqBandsDb(bands)) return -1;
    engine.setEqEnabled(enabled != 0);
    return 0;
}

int louderme_engine_process(
    louderme_engine_handle handle, float* data, size_t frames) {
    if (!handle || (!data && frames != 0)) return -1;
    const auto& engine = *static_cast<AudioEngine*>(handle);
    const auto channels = static_cast<size_t>(engine.channels());
    if (frames > static_cast<size_t>(std::numeric_limits<std::ptrdiff_t>::max()) /
                     sizeof(float) / channels)
        return -1;
    if (frames) static_cast<AudioEngine*>(handle)->process(data, frames);
    return 0;
}

int louderme_engine_process_checked(
    louderme_engine_handle handle, float* data, size_t sample_count, int channels) {
    if (!handle || channels != static_cast<AudioEngine*>(handle)->channels() ||
        channels <= 0 || sample_count % static_cast<size_t>(channels) != 0)
        return -1;
    return louderme_engine_process(handle, data, sample_count / static_cast<size_t>(channels));
}

} // extern "C"
