# LouderMe

## Latest stable — Android 0.1.15 + Windows 0.1.22 (2026-12-10)

**[Download the official unified LouderMe stable release](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.15-desktop-v0.1.22)**: Android Direct v0.1.15 (versionCode 16) and Windows Desktop v0.1.22 (Setup x64 + Portable). Six assets and exact SHA-256 digests verified against the original Windows source release and unchanged Android assets. Both [Android Direct](https://github.com/michels-lab/LouderME-Releases/blob/main/louderme/latest.json) and [Windows Desktop](https://github.com/michels-lab/LouderME-Releases/blob/main/louderme-desktop/latest.json) manifests verified.

Windows includes actual embedded C++ DSP with direct A/B listening, Boost 100–300% and seven EQ bands. Owner reported excellent sound with Global Boost in other applications, then clarified this was not the native direct A/B test. Global third-party audio still uses configured Equalizer APO. Native direct physical listening and signed independent global routing remain unverified. See [PROJECT_LOG.md](PROJECT_LOG.md) for evidence and remaining validation.

**Current source checkpoint (2026-12-12):** [#254](https://github.com/michels-lab/LouderMe/pull/254) native negotiation, [#255](https://github.com/michels-lab/LouderMe/pull/255) explicit live neutralization, [#256](https://github.com/michels-lab/LouderMe/pull/256) surround A/B and [#257](https://github.com/michels-lab/LouderMe/pull/257) explicit preference recovery integrated after exact 3/3 CI each. [#258](https://github.com/michels-lab/LouderMe/pull/258) WASAPI format-client ownership and [#259](https://github.com/michels-lab/LouderMe/pull/259) final updater eligibility remain candidates. No physical independent/global audio or target upgrade acceptance; distribution standby. See [progress](docs/PROJECT_PROGRESS.md).

**Previous source checkpoint (2026-12-11):** [#231](https://github.com/michels-lab/LouderMe/pull/231), [#232/#233](https://github.com/michels-lab/LouderMe/pull/232), [#234](https://github.com/michels-lab/LouderMe/pull/234), [#235/#236](https://github.com/michels-lab/LouderMe/pull/236), [#237/#238](https://github.com/michels-lab/LouderMe/pull/238) and [#239](https://github.com/michels-lab/LouderMe/pull/239) integrated after exact applicable CI. [#240](https://github.com/michels-lab/LouderMe/pull/240) startup registry observation and exact hosted fixture, refreshed after #239; [#241](https://github.com/michels-lab/LouderMe/pull/241) cross-attempt native route identity/format candidate. See [current reconnect/registry audit](docs/audits/GRANADA_2026-12-11_NATIVE_RECONNECT_AND_REGISTRY_FIXTURE.md), [capability/startup audit](docs/audits/GRANADA_2026-12-11_NATIVE_CAPABILITY_STARTUP_AND_PACKAGE_QA.md) and [DSP/transport audit](docs/audits/GRANADA_2026-12-11_NATIVE_COMMAND_QUEUE_EQ_CAPABILITY.md). Candidates are not stable releases.

## Source status — December 9, 2026

[PR #185](https://github.com/michels-lab/LouderMe/pull/185) removed active separate Developer builds and hardened persisted audio state; [PR #186](https://github.com/michels-lab/LouderMe/pull/186) integrated checked native PCM and bridge safety after exact-head CI. [PR #187](https://github.com/michels-lab/LouderMe/pull/187) integrated native route safety and generated an unsigned WDK-validated VM kit; [PR #188](https://github.com/michels-lab/LouderMe/pull/188) integrated Android high-gain/EQ/runtime-state safety after exact-head CI; [PR #189](https://github.com/michels-lab/LouderMe/pull/189) integrated canonical identity and actual installed visual evidence after six green workflows; [PR #191](https://github.com/michels-lab/LouderMe/pull/191) integrated current managed agent instructions. [PR #190](https://github.com/michels-lab/LouderMe/pull/190) integrated cross-platform update integrity after all four exact-head workflows passed; actual in-place update remains unverified. [PR #193](https://github.com/michels-lab/LouderMe/pull/193) integrated Windows recovery generations and Android installed cache-cleanup verification. [PR #194](https://github.com/michels-lab/LouderMe/pull/194) integrated Windows portable preferences and historical Setup migration; [PR #195](https://github.com/michels-lab/LouderMe/pull/195) integrated native continuity, owned bridge lifecycle and updated WDK unsigned VM kit after six green workflows. [PR #197](https://github.com/michels-lab/LouderMe/pull/197) integrated normal Windows listening safety after three green exact-head workflows; not a published feature. See the [listening-safety audit](docs/audits/GRANADA_2026-12-09_WINDOWS_LISTENING_SAFETY.md). [PR #200](https://github.com/michels-lab/LouderMe/pull/200) integrated explicit Windows startup consent, verified registry UI and Setup/Portable ownership/upgrade/uninstall after three successful exact-head workflows; physical sign-in and target upgrade remain pending. [PR #201](https://github.com/michels-lab/LouderMe/pull/201) integrated complete runtime kit provenance after five successful exact workflows, including real unsigned WDK kit extraction validation. See [native kit audit](docs/audits/GRANADA_2026-12-09_NATIVE_KIT_PROVENANCE.md). [PR #203](https://github.com/michels-lab/LouderMe/pull/203) integrated shared cancellable Windows updater and strict feed validation after three successful workflows, including installed Setup/Portable synthetic lifecycle checks. See [updater audit](docs/audits/GRANADA_2026-12-09_WINDOWS_UPDATE_SESSION.md). [PR #204](https://github.com/michels-lab/LouderMe/pull/204) integrated OS-default source and reversible role restoration after six exact-head CI successes. [PR #205](https://github.com/michels-lab/LouderMe/pull/205) integrated final evidence binding and offline verification after five exact-head CI successes. [PR #206](https://github.com/michels-lab/LouderMe/pull/206) integrated bounded native diagnostics and close-safe endpoint selection after three exact CI successes. [PR #207](https://github.com/michels-lab/LouderMe/pull/207) integrated revision-guarded Windows preferences, stale edit rejection and guarded neutral import after all three exact CI workflows succeeded. See [settings revision audit](https://github.com/michels-lab/LouderMe/blob/2e8f45cd6b14b3886709f3beb810355f7445d342/docs/audits/GRANADA_2026-12-09_WINDOWS_SETTINGS_REVISION_FENCE.md). See the [diagnostic lifecycle audit](https://github.com/michels-lab/LouderMe/blob/1243750014c1786d32e41cb5e984df065bbe398d/docs/audits/GRANADA_2026-12-09_WINDOWS_NATIVE_DIAGNOSTIC_LIFECYCLE.md). [PR #208](https://github.com/michels-lab/LouderMe/pull/208) integrated seven-band selective direct native EQ and stronger independent PCM evidence at `609bc1f2` after four exact workflows succeeded (21/21 native PCM combinations). See [native EQ audit](https://github.com/michels-lab/LouderMe/blob/063c8e817e0493168b071fb49e7eef475fc0076b/docs/audits/GRANADA_2026-12-09_NATIVE_SEVEN_BAND_EQ_EVIDENCE.md). [PR #209](https://github.com/michels-lab/LouderMe/pull/209) integrated native evidence-safety changes at `7cb5fa6` after four exact PR workflows passed (all-channel RMS, per-lane coherence, direct route/cancel fence and 100/150/100 dry repeat); see [candidate audit](https://github.com/michels-lab/LouderMe/blob/0a3131cceafa38f9ae5eda278138681a660b7f88/docs/audits/GRANADA_2026-12-09_NATIVE_GAIN_ROUTE_EVIDENCE_FENCE.md). [PR #210](https://github.com/michels-lab/LouderMe/pull/210) integrated complete virtual/physical PCM receipt integrity at `8cb4588` after four exact PR workflows passed and offline revalidation; see [audit](https://github.com/michels-lab/LouderMe/blob/c0f32899483df37908726ff899c1a38ae0b3e6da/docs/audits/GRANADA_2026-12-09_NATIVE_PCM_RECEIPT_INTEGRITY.md). [PR #211](https://github.com/michels-lab/LouderMe/pull/211) integrated linked multichannel sample-peak limiting and malformed PCM normalization at `5f7a3dd` after four exact PR workflows passed; see [audit](https://github.com/michels-lab/LouderMe/blob/c3bc5406295c942f18651493a208632c4a27aa13/docs/audits/GRANADA_2026-12-09_NATIVE_LINKED_LIMITER.md). [PR #212](https://github.com/michels-lab/LouderMe/pull/212) integrated consent-only Windows APO connection and bounded rollback at `72557d4` after three exact PR workflows passed; see [audit](https://github.com/michels-lab/LouderMe/blob/980b41a5b7154d285cdee70a57bffc5cb27316b0/docs/audits/GRANADA_2026-12-09_WINDOWS_APO_CONSENT_TRANSACTION.md). [PR #213](https://github.com/michels-lab/LouderMe/pull/213) integrated stable updater consent revalidation at `17ec40d` after all three exact PR workflows passed; see [audit](https://github.com/michels-lab/LouderMe/blob/7ead228b828b07b7ffbc2ce49a36846472c4ba57/docs/audits/GRANADA_2026-12-09_WINDOWS_UPDATE_FEED_REVALIDATION.md). Exact CI status is recorded in the project log. These source changes are not published features. See [infrastructure audit](docs/INFRASTRUCTURE_AUDIT.md), [progress](docs/PROJECT_PROGRESS.md) and [project log](PROJECT_LOG.md). Stable Windows still requires Equalizer APO; signed native driver and physical acceptance are unverified. The separate Developer signer instructions are retired; do not execute them.

## Historical stable — Android 0.1.14 + Windows 0.1.19 (2026-11-12)

**[Download the official unified LouderMe stable release](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.14-desktop-v0.1.19)**: Android Direct v0.1.14 (`versionCode 15`, permanent Direct signer) and Windows Desktop v0.1.19 (Setup x64 + Portable). The release contains **six immutable files**: signed APK, Windows Setup and Portable, and their individual SHA-256 sidecars.

Both source tags `v0.1.14` and `desktop-v0.1.19` resolve to the same commit `09f50a02c6feff6e8173fe9b4741bef607501333`. Android's [release pipeline](https://github.com/michels-lab/LouderMe/actions/runs/43315685300), Windows' [release pipeline](https://github.com/michels-lab/LouderMe/actions/runs/43315685361) and [unified publication](https://github.com/michels-lab/LouderME-Releases/actions/runs/43326490451) all succeeded. Official [Android Direct](https://github.com/michels-lab/LouderME-Releases/blob/main/louderme/latest.json) and [Windows Desktop](https://github.com/michels-lab/LouderME-Releases/blob/main/louderme-desktop/latest.json) update feeds identified these versioned files and checksums at that historical release.

**What was new in that release:** Global Boost control can select **100–300%**, including 275% and 300% quick levels, with **+9.54 dB target signal gain** at 300%. This is not equivalent to three times perceived loudness: full-level signals may hit clipping/limiting; increase cautiously. Windows still needs user-installed, configured **Equalizer APO** for Global Boost/EQ; a standalone signed virtual audio driver is **not** bundled. Android's session-0 audio effects are device/vendor-dependent. No unverified physical acoustic A/B, universal third-party playback, Google Play release, or Authenticode code-signing claim. Native Windows driver/physical-routing work remains open under [#48](https://github.com/michels-lab/LouderMe/issues/48). No RC or beta.

## Operación Granada — prueba directa del DSP nativo en salida física Windows (2026-10-30)

Código experimental integrado ([PR #130](https://github.com/michels-lab/LouderMe/pull/130), CI nativa aprobada), todavía sin release: `--probe-direct-dsp` permite probar el **motor C++ propio** con un tono breve y una salida física Windows elegida explícitamente, aun sin driver virtual. La prueba recoge únicamente evidencia WASAPI local de identidad de señal; no capta audio general de terceros ni certifica sonido acústico o integración global. [Auditoría técnica](docs/audits/GRANADA_2026-10-30_DIRECT_NATIVE_DSP_PHYSICAL_PROBE.md). **No publicado; #46/#48 todavía abiertos.**

## Operación Granada — preflight seguro de ruta nativa Windows (2026-10-30)

El [PR #129](https://github.com/michels-lab/LouderMe/pull/129) integró `--diagnose-route` (read-only, respuesta JSON sin IDs/nombres de endpoints) y el mismo validador antes de abrir la ruta experimental: distingue dispositivo virtual ausente, output físico equivocado, formatos incompatibles y selecciones peligrosas. [Auditoría y requisitos físicos aún pendientes](docs/audits/GRANADA_2026-10-30_NATIVE_ROUTE_PREFLIGHT.md). **La compilación/CI del puente pasó; no se ha demostrado driver firmado, PCM de otras apps, Boost/EQ audible ni audio físico. No hay release nuevo.**

## Operación Granada — resguardo de render Windows (30 de octubre de 2026)

Implementación experimental integrada en código fuente mediante [PR #128](https://github.com/michels-lab/LouderMe/pull/128), sin publicación de binarios nuevos: detecta una ruta Windows que muestra reproducción activa pero deja de consumir PCM real: el nuevo vigilante supervisa la cola y las lecturas del renderer, interrumpe de modo controlado los atascos prolongados y no confunde el silencio legítimo con una avería. [Auditoría y límites técnicos](docs/audits/GRANADA_2026-10-30_RENDER_PROGRESS_WATCHDOG.md). **No está publicado ni constituye evidencia de audio físico.**

## Operación Granada — Windows v0.1.17 estable (2026-10-26)

La [distribución oficial unificada Android v0.1.12 + Windows v0.1.17](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.12-desktop-v0.1.17) ya está publicada y verificada; Windows conserva las correcciones del About, fotografía grande, logotipo auténtico de Michel's Lab y encabezado LouderMe alineado a la izquierda. El [release de origen](https://github.com/michels-lab/LouderMe/releases/tag/desktop-v0.1.17) aprobó instalación, renderizado y checksums. Android v0.1.12 se conservó byte por byte; el motor global nativo independiente de Equalizer APO sigue sin validación física.


## Operación Granada — reparación visual de Windows (2026-10-24)

El [PR #107](https://github.com/michels-lab/LouderMe/pull/107) integró la recuperación del About, logotipo transparente adaptado al tema oscuro y ecualizador de siete bandas más grande e interactivo. [Notas de mantenimiento Windows v0.1.16](desktop/releases/v0.1.16.md). El audio físico sigue pendiente; una gráfica funcional no demuestra audio nativo independiente.

## Granada — restablecer el logotipo oficial de Windows (2026-10-23)

[Auditoría del error visual `auderMe` y de los recursos oficiales](docs/audits/GRANADA_2026-10-23_OFFICIAL_WINDOWS_LOGO.md): el encabezado, Splash, About y la barra de título usarán el branding aprobado, sin ondas ni palabras reconstruidas. Windows v0.1.15 se publicó el 23 de octubre de 2026 y fue sustituido posteriormente por v0.1.16 y v0.1.17.

## Operación Granada — audio de aplicaciones externas en Windows (2026-10-22)

[Ver investigación y corrección de inicialización nula del puente nativo](docs/audits/GRANADA_2026-10-22_EXTERNAL_AUDIO_NULL_ROUTE.md). Ambos modos de prueba quedan separados en el código. **Aún no hay evidencia de audio físico ni una versión nativa publicada.**

## Operación Granada — recuperación segura del test de audio Windows (2026-10-22)

[Ver auditoría del test de atenuación temporal de −18 dB](docs/audits/GRANADA_2026-10-22_APO_DIAGNOSTIC_RECOVERY.md): el código nuevo recupera al reiniciar solo una prueba identificada con exactitud, preservando ediciones externas. La integración no prueba el audio físico ni actualiza el instalador público.

## Operación Granada — ecualizador nativo, contrato de siete bandas (2026-10-21)

[Ver auditoría de alineación de frecuencias entre Android/Windows y el DSP experimental](docs/audits/GRANADA_2026-10-21_NATIVE_EQ_PARITY.md). **No modifica la versión pública** ni demuestra audio físico del driver virtual.

## Operación Granada — auditoría de aplicación y plugins (2026-10-21)

[Ver auditoría y bitácora propias de este producto](docs/GRANADA_APP_PLUGIN_AUDIT_2026-10-21.md): evidencia de GitHub Actions, conectores ChatGPT aplicables, servicios existentes, costo cero adicional por defecto, pendientes reales y separación estricta de los demás productos. La documentación no prueba QA físico ni publica una versión.

**Make everything louder.**

LouderMe is an Android audio utility by **Michel's Lab** for increasing quiet media output, shaping sound with a real equalizer, and exposing the state of the Android audio engine instead of hiding it behind fake controls.

## Current public release bundle

**Historical verified public bundle: Android v0.1.14 + Windows Desktop v0.1.19 (2026-11-12).** The official [unified release](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.14-desktop-v0.1.19) contains the signed Android Direct APK, Windows Setup and Portable, plus individual SHA-256 checksums. The owner subsequently confirmed **that all features work following personal testing**; this records successful user acceptance of the released LouderMe experience, including the **300% Boost** feature, without claiming measured SPL or universal device compatibility. [Acceptance log](docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md).

Michel's Lab publishes the current stable Android and Windows binaries together on one public GitHub release page. Platform versions remain explicit when their release lines differ.

### Global Boost
- 100%, 125%, 150%, 175%, 200%, 225%, 250%, 275%, 300%.
- Fine 100–300% slider.
- Target signal-gain readout.
- Output-route and engine diagnostics.

### Equalizer
Seven LouderMe target bands:
60 Hz, 150 Hz, 400 Hz, 1 kHz, 2.5 kHz, 6 kHz, 12 kHz.

Presets:
Flat, Bass, Deep Bass, Dialogue, Treble, Speaker, Headphones, plus Custom.

## Updates

LouderMe now has two explicit distribution flavors.

### Google Play
The `play` flavor:
- uses Google Play In-App Updates;
- checks automatically;
- exposes Check/Install actions;
- does **not** request `REQUEST_INSTALL_PACKAGES`.

### Michel's Lab direct / sideload
The `sideload` flavor:
- checks a public Michel's Lab update manifest automatically;
- downloads a newer APK automatically;
- validates SHA-256;
- validates package ID and versionCode;
- validates that the APK is signed by the same LouderMe sideload release key;
- then hands installation to Android.

Android still requires system/user confirmation for APK installation.

Public feed:
`michels-lab/LouderME-Releases/louderme/latest.json` — current LouderMe Direct source accepts **only** the dedicated product feed. Previously installed old versions may still contain earlier fallback logic.

The LouderMe source is maintained separately from the **public binary-release repository** `michels-lab/LouderME-Releases`. Do not confuse the source repo's GitHub releases with the customer-facing unified release.

## One-time signing transition

Versions through v0.1.3 were GitHub CI debug APKs. Hosted CI debug certificates are not a durable update identity.

v0.1.11 established the current permanent Michel's Lab Direct signer (SHA-256 certificate starts `4a5bb9d9`), different from prior v0.1.10 and earlier. Versions v0.1.11 and later must retain this signer for in-place Direct updates. Earlier signers cannot update into this line in place.

For Direct installations at v0.1.10 or earlier, back up settings, uninstall the old package (this may remove app-local data), then install v0.1.11 or later. Users already on v0.1.11 can use the unchanged permanent-signing v0.1.12 Direct release; Android still requires installation confirmation.

## Visual system

LouderMe follows the current IG Cleaner Pro family language:
near-black workspace, layered blue-black surfaces, cyan/blue operational accents, gold highlights, compact status badges and dashboard cards.

## Identity
- Product: `LouderMe`
- Studio: **Michel's Lab**
- Android package: `com.michelslab.louderme`
- Current verified public Android version: `0.1.12` (versionCode `13`)
- Current verified public Windows Desktop version: `0.1.17`
- Developer: Michel Duarte / Michel Armando Duarte Flores
- License: Proprietary — All Rights Reserved


## Direct auto-updates

LouderMe now has two update channels:

- **Google Play** builds use Play In-App Updates.
- **Michel's Lab Direct** builds use a public manifest and stable signed APKs; the source repository is maintained separately from the public binary channel.

Direct updates verify SHA-256, package identity, version and signing identity before Android receives the package.

v0.1.11 is the current permanent-signing baseline for Direct updates. Versions signed with an older key cannot upgrade in place to this certificate. Future releases retain the v0.1.11 signing identity.

Android still shows the required system installation confirmation.


## Unified public release

The customer-facing public binary channel groups the current stable Android and Windows builds in one GitHub release. Android and Desktop keep separate updater manifests and real platform version numbers, but both manifests point to the same release page.

When one platform is updated, the public publisher carries forward the validated current binaries of the other platform so the release remains complete.

## Historical release — October 12, 2026

- [Historical public Android v0.1.12 + Windows v0.1.13 download](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.12-desktop-v0.1.13) — six APK/Setup/Portable and checksum assets verified by GitHub release metadata; runtime tests remain separate.
- [Release-publisher CI](https://github.com/michels-lab/LouderME-Releases/actions/runs/38231448218) passed; source commit for both tags: `ed0bd6da54c022ac05eba0b3760361f4bce056ff`.
- Android Direct APK SHA-256: `0947e7f6b21f4c5beb10ebebe914d3420586504aa0bac7de42d1a565625a68a7`.
- Windows Setup SHA-256: `9bc5def136fc35d01317e9892d599f6aefe5701758fafbf20941c0b459707501`.
- Windows Portable SHA-256: `b18953af1fbd5d023a828c37eb8b691b1ee88297e91fa9ab6e684de670dcd324`.
- As of the historical 2026-10-12 release, real-device audio acceptance had not been reported. On 2026-11-12 the owner confirmed the then-current v0.1.14/v0.1.19 product works; quantitative acoustic SPL, standalone native Windows driver and Authenticode signing are separate evidence categories.
