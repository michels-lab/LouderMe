#pragma once

/* Stable C ABI for Michel's Lab DSP. Process PCM supplied by an audio host.
 * This API does not access or modify operating-system audio devices. */
#include <stddef.h>
#include <stdint.h>

#if defined(_WIN32)
#  if defined(LOUDERME_AUDIO_ENGINE_EXPORTS)
#    define LOUDERME_AUDIO_API __declspec(dllexport)
#  else
#    define LOUDERME_AUDIO_API __declspec(dllimport)
#  endif
#elif defined(__GNUC__)
#  define LOUDERME_AUDIO_API __attribute__((visibility("default")))
#else
#  define LOUDERME_AUDIO_API
#endif

#ifdef __cplusplus
extern "C" {
#endif

typedef void* louderme_engine_handle;

/* ABI revision is incremented for incompatible API changes. */
LOUDERME_AUDIO_API uint32_t louderme_abi_version(void);
/* Returns NULL if sample rate or channels are unsupported or allocation fails. */
LOUDERME_AUDIO_API louderme_engine_handle louderme_engine_create(int sample_rate, int channels);
LOUDERME_AUDIO_API void louderme_engine_destroy(louderme_engine_handle engine);
/* Return 0 on success; negative means invalid engine/arguments. */
LOUDERME_AUDIO_API int louderme_engine_set_boost(louderme_engine_handle engine, int enabled, int percent);
/* Additive ABI v1: exact supported center-frequency bitmask (bits 0..6).
 * Zero indicates invalid handle. Nonzero gain on an unavailable band
 * rejects the entire set_eq request, without changing the previous state. */
LOUDERME_AUDIO_API uint32_t louderme_engine_supported_eq_mask(louderme_engine_handle engine);
LOUDERME_AUDIO_API int louderme_engine_set_eq(louderme_engine_handle engine, int enabled, const float* seven_band_gains_db);
/* Interleaved 32-bit floating point PCM, frames per channel.
 * Caller owns the memory. No allocations are made within process().
 * Setters must NOT race with process(); marshal commands on the audio thread. */
LOUDERME_AUDIO_API int louderme_engine_process(
    louderme_engine_handle engine, float* interleaved_pcm, size_t frames);

/* Additive ABI v1 extension: counts actual available float samples, not
 * guessed frames. Reject wrong channel layout and incomplete frames before
 * touching PCM. Caller still owns a valid allocation of sample_count floats. */
LOUDERME_AUDIO_API int louderme_engine_process_checked(
    louderme_engine_handle engine, float* interleaved_pcm,
    size_t sample_count, int channels);

#ifdef __cplusplus
}
#endif
