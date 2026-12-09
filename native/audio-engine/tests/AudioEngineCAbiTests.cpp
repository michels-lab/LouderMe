#include "louderme/AudioEngineC.h"

#include <array>
#include <cmath>
#include <cstdio>
#include <limits>
#include <stdexcept>
#include <vector>

void require(bool condition, const char* message) {
    if (!condition) throw std::runtime_error(message);
}

int main() {
    try {
        require(louderme_abi_version() == 1, "ABI version mismatch");
        require(louderme_engine_create(44100, 0) == nullptr, "unsupported channels accepted");
        const auto engine = louderme_engine_create(48000, 2);
        require(engine != nullptr, "valid engine creation failed");
        std::vector<float> samples(2 * 4800, 0.1f);
        require(louderme_engine_set_boost(engine, 1, 150) == 0, "boost setter failed");
        require(louderme_engine_set_boost(engine, 1, 301) != 0, "above-300 boost accepted");
        require(louderme_engine_set_boost(engine, 1, 99) != 0, "below-100 boost accepted");
        std::array<float, 7> flat{};
        require(louderme_engine_set_eq(engine, 0, flat.data()) == 0, "EQ setter failed");
        require(louderme_engine_set_eq(engine, 0, nullptr) != 0, "null EQ accepted");
        require(louderme_engine_process(engine, samples.data(), samples.size() / 2) == 0,
                "process failed");
        require(std::abs(samples.back() - 0.15f) < 0.001f, "ABI failed to process real gain");
        require(louderme_engine_set_boost(engine, 1, 300) == 0, "300% ABI boost rejected");
        for (auto& sample : samples) sample = 0.1f;
        require(louderme_engine_process(engine, samples.data(), samples.size() / 2) == 0,
                "300% ABI processing failed");
        require(std::abs(samples.back() - 0.30f) < 0.001f,
                "300% ABI failed to deliver 3x gain on low-level PCM");
        // Exercise the same real shared-library path used by the managed
        // bridge, after the 300% gain has settled.
        std::array<float, 2> crest{0.8f, -0.2f};
        require(louderme_engine_process_checked(engine, crest.data(), crest.size(), 2) == 0,
                "linked limiter C ABI processing failed");
        require(crest[0] <= 1.0f && crest[0] > 0.95f &&
                std::abs(crest[1] + crest[0] / 4) < 0.000002f,
                "C ABI changed stereo balance at high Boost");
        require(louderme_engine_process(engine, nullptr, 2) != 0, "null PCM accepted");
        require(louderme_engine_set_boost(engine, 2, 150) != 0, "non-boolean boost accepted");
        require(louderme_engine_set_eq(engine, -1, flat.data()) != 0, "non-boolean EQ accepted");
        for (float invalid : {std::numeric_limits<float>::quiet_NaN(),
                              std::numeric_limits<float>::infinity(), -10.1f, 10.1f}) {
            auto bad = flat; bad[3] = invalid;
            require(louderme_engine_set_eq(engine, 1, bad.data()) != 0, "invalid EQ accepted");
        }
        std::array<float, 8> guarded{0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 123.0f, -123.0f};
        const auto unchanged = guarded;
        require(louderme_engine_process_checked(engine, guarded.data(), 6, 1) != 0, "wrong channel count accepted");
        require(louderme_engine_process_checked(engine, guarded.data(), 5, 2) != 0, "partial frame accepted");
        require(louderme_engine_process_checked(engine, guarded.data(), 6, 0) != 0, "zero channels accepted");
        require(louderme_engine_process_checked(engine, guarded.data(), 6, -1) != 0, "negative channels accepted");
        require(louderme_engine_process(engine, guarded.data(), std::numeric_limits<size_t>::max()) != 0,
                "unrepresentable frame byte count accepted");
        require(guarded == unchanged, "rejected calls modified PCM");
        require(louderme_engine_process_checked(engine, nullptr, 0, 2) == 0, "empty checked PCM rejected");
        require(louderme_engine_process_checked(engine, nullptr, 2, 2) != 0, "null checked PCM accepted");
        require(louderme_engine_process_checked(engine, guarded.data(), 6, 2) == 0, "valid checked PCM rejected");
        require(std::abs(guarded[0] - 0.30f) < 0.001f, "rejected control changed last accepted gain");
        require(guarded[6] == 123.0f && guarded[7] == -123.0f, "checked PCM wrote beyond provided sample count");
        louderme_engine_destroy(engine);
        for (int channels : {1, 2, 6, 8}) {
            const auto h = louderme_engine_create(48000, channels);
            require(h != nullptr, "layout create failed");
            std::vector<float> pcm(static_cast<size_t>(channels) * 4 + 1, 0.125f);
            pcm.back() = 99.0f;
            require(louderme_engine_process_checked(h, pcm.data(), pcm.size() - 1, channels) == 0,
                    "supported layout failed");
            require(pcm.back() == 99.0f, "layout canary overwritten");
            louderme_engine_destroy(h);
        }
        std::puts("LouderME native C ABI: passed");
        return 0;
    } catch (const std::exception& ex) {
        std::fprintf(stderr, "FAIL: %s\n", ex.what());
        return 1;
    }
}
