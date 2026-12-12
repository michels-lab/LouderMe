## Optional default-selected Windows source proof (candidate, #48, 2026-12-09)

## Granada 2026-12-12 — native format negotiation candidate

The pinned SysVAD derivation now adds explicit mono, stereo and standard surround PCM16/24/24-in-32/full-width signed PCM32/IEEE float32 exact formats at 44.1/48/96 kHz (retaining stock stereo PCM16 and mode-default indices). Host and loopback pin data ranges enumerate actual channel counts and PCM/float subtypes; upstream intersection compares MaximumChannels exactly. Existing offload pointers are untouched. System-render and loopback pin instance limits are both one, matching the single destructive FIFO (Windows shared-mode mixing happens upstream; additional hardware streams are not silently dropped). The relay refuses unsupported partial or zero valid bits; full signed PCM32 transport tests exercise actual ring wrap. The separate external source rejects wrong mono/stereo positions and inconsistent byte rates. This is source/WDK lab work, not proof of successful Windows negotiation, installed signed driver, physical output or acoustic gain.


The ordinary explicit-endpoint lab remains unchanged by default. For a separately consented, snapshot-backed disposable VM with a fresh exact matching kit, an interactive operator may add `-DefaultRouteConsent I_WILL_MANUALLY_SELECT_AND_RESTORE_VM_DEFAULT_PLAYBACK` to the trusted checkout's existing `run_disposable_lab.ps1` invocation. **Never use this on a real workstation, never enable it in unattended CI.** The runner performs the existing signed-driver, kit, pre-install gain, virtual-only and channel-map tests first. Only then the operator manually selects LouderMe Virtual Render as the default playback for Console/Multimedia while leaving the original Communications role unchanged. The script never changes Windows defaults. It waits up to 90 seconds plus one bounded read-only query for the exact approved role tuple. Do not play other audio or change endpoints during the measurement.

The independent Windows tone process resolves the actual OS Multimedia default, checks it against the approved virtual ID, and rejects route changes; bridge pins the same role tuple before opening PCM and uses its sticky route-notification guard. The existing 100/150% A/B and pre/post silence controls require matching role/binary/device/session evidence. A separate receipt is emitted only after the operator restores the original three roles, owned PnP device cleanup and all integrity checks pass. Failure requires restoring the VM snapshot. This exercises one synthetic separate Windows process using the OS default, not all applications, EQ, hardware formats, acoustic SPL, or production signing. No physical proof claimed until the consented lab is actually run.

---

## 2026-12-09 — Complete runtime kit provenance (candidate, #48)

The VM operator must obtain the **approved outer ZIP SHA-256, source SHA and Actions run ID independently** from the completed successful WDK CI job's `VM_KIT_SOURCE_RECEIPT`, independently matching the selected Actions artifact. Its `kit_sha256` identifies the inner complete test-kit ZIP, not the outer Actions artifact download wrapper. The archive manifest is not its own trust anchor. Use a separately trusted exact-source checkout, Python 3.11+, and extract the entire kit into a fresh direct local directory. Keep the signed driver directory and evidence outside the extracted kit. Before signing or running any supplied code, use the trusted checkout `build_vm_testkit.py --verify <kit.zip> --verify-runtime <kit-root> --expected-kit-sha256 <approved-hash> --source-sha <approved-sha> --run-id <approved-run> --runner-dir <trusted-checkout-native-virtual-driver> --bridge-path <kit-bridge-dll> --source-path <kit-tone-dll> --inner-zip-path <kit-inner-zip> --inner-sidecar-path <kit-inner-sidecar>`. Use the checkout runner (not an unverified script extracted from the kit); its executable helpers must be byte-identical to the approved kit.

The consented manual VM runner now requires `-KitZip`, `-KitRoot`, `-KitSha256`, `-KitSourceSha`, and `-KitRunId` in addition to its existing signed-package and selected-output parameters. It repeats the full payload and exact executable-path binding at phase boundaries, before the first bridge query and after owned-device removal. Older kits lacking the two verifier sources cannot satisfy this new contract; build a fresh matching kit. The signed CAT remains separately verified against exact inner INF/SYS; only approved local VM trust is accepted. No real PnP, physical audio, signing or release is claimed. This does not make the VM immune to hostile concurrent filesystem writers or a compromised trusted Python/runtime; isolate the lab and restore its snapshot on failure. Explicit endpoint selection remains distinct from normal-app default routing.

---

## 2026-11-13 — Granada #48: kit de VM integrado (WDK virtual driver + .NET WASAPI + DSP C++ + segunda app)

- **Problema funcional resuelto en la cadena de pruebas:** los únicos artefactos anteriores eran el **controlador virtual WDK sin firma** y, por separado, una interfaz/bridge de audio; la VM no recibía un paquete coincidente y completo con el **mismo código fuente** del kernel, el DSP y la **aplicación independiente**. El flujo WDK ahora, después de validar realmente `StampInf/InfVerif/Inf2Cat`, compila **el C++ DSP de LouderMe**, publica `LouderMeAudioBridge.dll` y `LouderMeIndependentTone.dll` con dependencias .NET 10, ejecuta sus verificaciones PCM/ABI/controles y copia los scripts completos de instalación/medición/rollback.
- **Nuevo resultado de GitHub Actions:** `LouderMe-Windows-VM-TEST-LAB.zip` junto con `.zip.sha256` (en artefacto **privado de Actions de 7 días**, nunca en GitHub Releases). Incluye `driver/` con el ZIP WDK **aún sin firma**, `bridge/` con motor de audio real, `source/` con la aplicación externa generadora de PCM y `lab/` con los procedimientos VM-only.
- **`build_vm_testkit.py`** genera un manifiesto con commit exacto, ID de ejecución y SHA-256 de cada archivo, verifica ZIP interno WDK + checksum externo y rechaza manipulación del DSP, piezas ausentes, alias de mayúsculas, rutas peligrosas, enlaces simbólicos y banderas engañosas de controlador firmado, audio físico verificado o publicación Store. [CI propio](https://github.com/michels-lab/LouderMe/actions/workflows/native-vm-testkit-ci.yml) prueba estos contratos sin instalar dispositivos.
- **La VM necesita todavía:** certificado LAB confiable preconfigurado, snapshot realmente restaurable, Windows SDK SignTool/WDK Devcon y una salida de audio física accesible. El operador debe firmar el catálogo **localmente**, verificarlo con `SignedLabCatalogGuard.ps1`, iniciar la prueba `run_disposable_lab.ps1` con consentimiento explícito y exigir evidencia de una segunda aplicación → render virtual → DSP C++ → salida física y rollback. El kit **no instala, firma ni prueba audio físico en CI**.
- **Estados de producto:** #48 abierto, el EXE estable sigue APO como compatibilidad, desarrollo futuro Windows Store solo con motor propio. No publicar una RC ni un release hasta completar el driver de producción y la ruta sonora física.

---

## 2026-11-12 — Granada: WDK validated virtual-driver LAB artifact for disposable VM

- **Functional blocker addressed:** existing [Windows WDK driver lab CI #43329002049](https://github.com/michels-lab/LouderMe/actions/runs/43329002049) had already compiled `TabletAudioSample.sys` and passed real Desktop `StampInf`, `InfVerif /h` and `Inf2Cat`, but left the resulting files only inside the ephemeral GitHub runner. It was impossible to carry forward the exact built package as a verifiable lab handoff.
- Added **`native/virtual-driver/package_wdk_lab.py`**, a packaging and verification tool (never executes, signs or installs a driver). Accepts exactly **`LouderMeVirtualRenderLab.inf`, `LouderMeVirtualRenderLab.cat` and `TabletAudioSample.sys`** from the actual WDK job; rejects additional/missing/symlinked inputs, wrong SysVAD identity, demo remnants, missing MS-PL license, unpinned upstream commit, altered manifest, wrong KMDF, non-PE SYS and forged production/physical audio claims.
- The output **`LouderMe-VirtualRender-LAB-UNSIGNED.zip`** contains exactly those three WDK files, original derivation metadata, Microsoft MS-PL license, a **source/runner/build provenance JSON**, individual SHA-256 sums and an emphatic **DO-NOT-INSTALL** notice; paired `.zip.sha256` also generated. Archive verifier rejects duplicate/unexpected entries, corrupted bytes, tampered digests and success-claim forgeries.
- The WDK workflow now performs a **catalog signing-state gate** on the real `Inf2Cat` output, invokes ZIP builder and verifier *only after successful full WDK INF/CAT qualification*, checks the ZIP's SHA-256 and retains an artifact in Actions for **7 days**. No production release asset, private key, certificate, driver installation, Windows test mode, default-device switch or store submission.
- Cross-platform no-driver unit tests exercise clean/invalid package sets, checksum tampering, ZIP duplicates, unsupported identities and claims. The artifact **still needs a separately trusted lab-signed catalog, disposable snapshot-backed VM and an independently confirmed physical output** before `run_disposable_lab.ps1` can perform its consented PnP/audio tests. **Do not install this unsigned lab package on a user's PC**. Issue [#48](https://github.com/michels-lab/LouderMe/issues/48) remains OPEN.
- Distinction: the present public **Windows Desktop 0.1.19** still uses APO for supported global effects, only as legacy compatibility. Future Microsoft Store path is independent of APO; no new stable release or RC was made here.

### Reproducing unsigned driver LAB handoff

Run [Virtual Render Driver Lab CI](https://github.com/michels-lab/LouderMe/actions/workflows/native-virtual-device-ci.yml) on the connected development branch (or after integration). The **driver_build** job must finish with actual `package_validated=true`. In its artifacts, select `LouderMe-UNSIGNED-VirtualDriver-LAB-<commit>-<run>`. It contains a ZIP plus `.zip.sha256`, each named as an **unsigned catalog**. Verify the ZIP and per-file hashes before any local VM signing process; never pretend an unsigned Inf2Cat catalog is a trusted driver.

Unzip or test only in an authorized isolated VM after obtaining local lab driver-signing/trust under that VM's security policy; source code for the VM runner requires a **pre-signed trusted catalog** and refuses a non-VM or an existing unowned LouderMe root device. Do not disable Secure Boot or modify boot signing policies automatically. Local test-signing **is not a substitute** for Microsoft's production driver signing and Store certification.

---

## 2026-11-12 — Shipped LouderMe accepted; unsigned native virtual driver still experimental

The owner confirms the **stable LouderMe product** functions after testing Android Direct 0.1.14 and Windows Desktop 0.1.19, including Boost up to 300%. This applies to the **published application**. The native Windows virtual-driver project remains a **separate unsigned lab prototype** excluded from the product installers. Its 100/150 physical-route test ceiling, driver signing/integration, third-party PCM and measurement evidence remain unchanged by the acceptance statement. [Owner acceptance record](../../docs/audits/GRANADA_2026-11-12_OWNER_ACCEPTANCE_LOUDERME_300PCT.md).

---

## Granada 2026-11-09 — 5.1/7.1 Windows speaker-position proof (PR #156)

An external Windows source can previously send 440 Hz in every virtual speaker lane, but that could not distinguish lane swaps or duplication. The isolated VM lab now launches a **second, independent source process** in `--speaker-map` mode: each speaker lane is tagged with 440+53×lane Hz, and a new receive-only `--probe-virtual-speaker-map` WASAPI listener checks the expected frequency and rejects strong foreign-channel energy. This runs after the original 440 Hz causal proof and before the source-absent post control, with bounded child processes and write-once evidence. For 2/6/8 channels the final independent physical Boost 100/150 validator **requires** source-channel-matched speaker-map evidence. Mono has no channel permutation and retains the original 440 Hz proof. Native and PowerShell CI cover synthetic swaps, missing lanes, crossmixing, false source-completion markers and fixture proof. No driver signing, real installed endpoint or acoustic proof from hosted CI. Audit: ../../docs/audits/GRANADA_2026-11-09_WINDOWS_SPEAKER_MAP.md.

## Granada 2026-11-09 — native Windows 100/150 Boost comparison requires same source format

The independent Windows-process virtual-to-physical LAB gain acceptance now rejects comparisons where 100% and 150% Boost sources have different PCM channel counts or frame durations. A 2-channel signal and 5.1/7.1 signal can legitimately downmix to different physical amplitudes, without any DSP gain change. When the disposable-VM pipeline requires virtual-only causal proof, it also verifies that both physical runs match the recorded independent virtual-source channels and two-second source frames. Real PowerShell CI fixtures cover valid equal-format 5.1/7.1, 2ch-to-5.1 switches, changed source rates, invalid channel counts and false/missing virtual metadata. No physical audio test or release is claimed. Audit: ../../docs/audits/GRANADA_2026-11-09_SOURCE_FORMAT_AB_GAIN.md.

## Granada 2026-11-09 — virtual 5.1/7.1 lane-by-lane independent Windows source proof

The separate Windows application source can produce genuine 5.1 and 7.1 PCM, and the virtual-only proof runner now actually accepts 1/2/6/8 channel completion; it previously rejected 6/8 in spite of driver/bridge support. Source process completion is validated independently (exactly one marker, bounded 2-second frame count, no crash/stderr), and its channel/frame counts are included in write-once lab evidence. The virtual WASAPI tone verifier checks **each channel** for 440Hz, not just an average that could hide a missing 5.1 or 7.1 speaker lane; it refuses unusual speaker masks and remains separate from the physical monitor. Both hardware-free PowerShell and real managed Windows tests exercise missing lanes, masks, sample types and invalid source markers. Does not install a driver or prove physical sound. Audit: ../../docs/audits/GRANADA_2026-11-09_VIRTUAL_SURROUND_SOURCE_PROOF.md.

## Granada 2026-11-08 — actual SysVAD 5.1/7.1 format negotiation

The pinned Microsoft speaker format table was stereo/16-bit only. The lab SysVAD derivation now adds explicit 5.1 back/side and 7.1 host+engine speaker formats (44.1/48/96 kHz PCM16/24/24in32/float32) while retaining stock stereo mode defaults and the offload pin. The loopback pin shares host formats. Source derivation guard + host tests prove declared formats but **not** actual signed/installed Windows negotiation. The driver package still requires WDK INF/CAT validation and a consented disposable-VM physical route proof.

## Granada 2026-11-08 — frame-aligned kernel relay for 5.1/7.1 Windows mixes

LouderMe's pinned SysVAD LAB relay now accepts only explicit 5.1 back/side and 7.1 WAVEFORMATEXTENSIBLE masks alongside mono/stereo, preserving exact channel layouts across WaveRT capture/render. The bounded nonpaged ring uses 65376 bytes (multiple of 288), so 8-channel 32-bit and 6-channel packed PCM24 packets cannot be torn at wrap; host-compiled tests check real byte identity, mask switches and clock frame sizes. This does **not** prove that the SysVAD render pin advertises multichannel formats, nor that a signed driver is installed or audible. Audit: ../../docs/audits/GRANADA_2026-11-08_WAVERT_SURROUND_FRAMES.md.

## Granada 2026-11-05 — PCM24 in a 32-bit integer container

Windows WAVEFORMATEXTENSIBLE endpoints can expose 24 valid, left-aligned signed bits in a 32-bit container. The native SysVAD LAB relay understands this but the bridge previously rejected the mix. The Windows bridge, independent source, virtual evidence receiver, physical-tone test and preflight now recognize **only** explicitly declared PCM24/32 (not full-width integer PCM32 or fake float32); unused low eight bits must be zero. Numeric regressions include signed rails, PCM24 packed↔aligned conversion and 44.1/48/96k probes. Does not prove a signed driver, installed endpoint or acoustic audio. Audit: ../../docs/audits/GRANADA_2026-11-05_PCM24_IN_32_WINDOWS.md.

## Granada 2026-11-03 — formatos PCM/float32 equivalentes en el loopback virtual

Un source de Windows puede usar el encabezado `WAVE_FORMAT_PCM` mientras la captura usa `WAVE_FORMAT_EXTENSIBLE` con la misma representación de PCM, o la variante equivalente de float32. El relé anterior descartaba esas muestras por comparar el tipo de encabezado en lugar de la clase de sample. El nuevo `LouderMeLabPcmRelay.h` normaliza únicamente representaciones **byte-identical**: clase PCM vs IEEE float32, bits significativos, tasa, canales, frame y máscara de altavoces deben coincidir. No convierte muestras, jamás confunde float32 con PCM32 y no permite mapas de canales arbitrarios. [Pruebas y límites](../../docs/audits/GRANADA_2026-11-03_CANONICAL_WAVEFORMAT_PCM_MATCHING.md).

Código experimental sujeto a CI y a ensayo en VM con driver firmado de laboratorio; sin release.

## Granada 2026-11-03 — reloj DMA WaveRT con frames completos

El clock del sample SysVAD contaba fracciones en **bytes**, por lo que un stream 44.1 kHz/24-bit estéreo podía avanzar primero 264 y después 265 bytes por milisegundo, violando frames de seis bytes y provocando descarte de PCM en el buffer virtual. La nueva `LouderMeLabFrameClock.h` avanza solo frames completos con carry fraccional; aplica al render y loopback LAB, reinicia la fracción al detener el stream y limita cada callback a **250 ms de frames** cuando la VM se suspende, evitando un procesamiento de recuperación descontrolado. Los tests ejecutan el mismo C++ en 8/44.1/48/96/192 kHz con intervalos regulares e irregulares. [Auditoría técnica](../../docs/audits/GRANADA_2026-11-03_WAVERT_FRAME_CLOCK.md).

Esto sigue siendo una corrección del driver experimental, no prueba de audio real instalado. No hay release.

## Granada 2026-11-03 — habilitar la apertura del loopback IEEE float32

Se identificó en el SysVAD original que `ToneGenerator::Init`, usado por el ejemplo de captura, **rechaza float32 incluso cuando su generación de tono está desactivada**. LouderMe ahora evita la inicialización de ese generador en el pin de loopback virtual; los frames continúan llegando por el relé propio render DMA → captura. El parche exacto se protege con tests de derivación y compilación WDK. [Causa y límite de prueba](../../docs/audits/GRANADA_2026-11-03_FLOAT32_LOOPBACK_INIT.md).

Esto corrige un bloqueo potencial de apertura del stream, **no** valida todavía hardware instalado, sonido físico ni un producto listo para distribuir. Sin release.

## Granada 2026-11-03 — revocación de copia, cola PCM y `cbSize` extensible

Cuando el render de SysVAD detecta contenido `CopyProtect`, loopback restringido o ausencia de listener, **invalida todo el PCM pendiente** del buffer, no solo el paquete nuevo. La captura restringida también descarta esa época: al volver a permitir copia, solo puede reproducirse PCM posteriormente publicado. El buffer ahora valida los 22 bytes mínimos de `WAVEFORMATEXTENSIBLE.cbSize` sin depender del tamaño alineado de una estructura C++; pruebas host cubren la transición de política y publicación/captura/reset simultáneos con frames estéreo 24-bit. [Auditoría técnica](../../docs/audits/GRANADA_2026-11-03_PCM_COPY_POLICY_AND_EXTENSIBLE_ABI.md).

La compilación WDK no es evidencia de audio físico ni sustituye el ensayo completo en VM con driver firmado para laboratorio. No hay release.

## Granada 2026-11-03 — whole-frame 24-bit PCM and explicit IEEE float formats

The prototype render→loopback ring now uses **65520 bytes**, a multiple of every supported mono/stereo 16/24/32-bit PCM frame size, rather than 65536 (which splits six-byte stereo 24-bit frames). The DMA publish and loopback consume paths reject non-frame-aligned byte counts, unknown WaveFormatExtended subtypes, invalid sample metadata and float samples other than 32-bit IEEE. Capture format mismatches flush stale PCM. The existing source-derived SysVAD driver and the same C++ relay header are tested through expanded host/WDK CI. [Root-cause audit](../../docs/audits/GRANADA_2026-11-03_PCM_FRAME_FORMAT_INTEGRITY.md).

Still lab source only. No production-signed device, installed driver or actual independent-app PCM verified in a VM. Do not release.

## Granada 2026-11-03 — actual render DMA → virtual loopback PCM relay (experimental)

The pinned SysVAD derivation now includes a **per-miniport, bounded kernel PCM ring** that forwards samples **already consumed** by the one system-render WaveRT stream to its loopback capture stream, replacing the Microsoft sample's synthetic capture tone. The original SysVAD example generated capture PCM itself; LouderMe had muted that generator without yet implementing an explicit render→loopback data path. Format mismatch/DRM/underrun yields silence rather than synthetic PCM; the kernel buffer is nonpaged, synchronized and wiped on shutdown. Source-derivation tests inspect this behavior and CI must compile the real pinned WDK project.

This code is **a laboratory prototype, not a signed/installed driver**. It has not been verified on an installed Windows endpoint, and must complete the existing separate-app PCM, pre/post silence, native Boost A/B and physical speaker checks in an owner-consented disposable VM before any release. [Technical audit and constraints](../../docs/audits/GRANADA_2026-11-03_SYSVAD_RENDER_PCM_RELAY.md).

## Granada 2026-11-02 — virtual PCM pre/post no-source controls

The independent Windows-process virtual-only PCM proof now brackets its two-second stimulus with TWO complete five-second **source-absent virtual WASAPI loopback** runs. Each receive-only probe must reject 440 Hz (exit 3), have exactly one capture-ready and a numeric post-stop frame/amplitude report, and measure no residual 440-Hz amplitude >0.003. The native DSP/physical A/B final acceptance requires both write-once negative records and the positive separate-process record from the same session and binary/endpoint SHA-256 identities. Tests reject missing or changed files and a 440-Hz signal already present before or persisting after the independent executable. [Audit](../../docs/audits/GRANADA_2026-11-02_VIRTUAL_LOOPBACK_SILENCE_CONTROLS.md).

No real signed LAB driver, PCM from independent Windows applications or acoustic sound is demonstrated by hosted CI. The operator-consented disposable VM run remains required; no consumer release.

## Granada 2026-10-30 — independent application PCM on virtual-only loopback

The disposable VM lab now has a **virtual-only causal proof before native DSP/physical rendering**: `probe_independent_virtual_pcm.ps1` starts `--probe-virtual-external`, waits for real capture readiness, launches the *separate* Windows tone executable into the selected virtual render endpoint and requires measured 440-Hz PCM returned by that exact endpoint's WASAPI loopback. The bridge in this mode does **not** generate tone samples or open a physical sink. If this stage fails, the lab refuses to run its later DSP/physical tests. The intermediate output is a session-bound, write-once, numeric JSON file with SHA-256 identities, no recorded waveform. [Detailed source evidence, test sequence and limitations](../../docs/audits/GRANADA_2026-10-30_INDEPENDENT_VIRTUAL_PCM_STAGE.md).

This distinguishes a SysVAD/virtual-loopback transport defect from downstream DSP and physical sink defects. **Still requires a trusted, already installed lab driver in a disposable VM; never claim the actual PCM stage passed from CI alone.** No stable release or general Windows audio interception proven.

## Granada 2026-10-30 — prove selected physical DSP/sink BEFORE virtual-driver install (candidate)

The existing snapshot-backed disposable Windows VM runner now runs the **actual native C++ DSP physical WASAPI 100%-to-150% gain A/B** before invoking Devcon. It captures only sanitized numeric evidence in `direct-physical-gain-before-driver.log`, requires a single explicit `PHYSICAL_LOOPBACK_NATIVE_GAIN_AB_PASS` line plus exit code 0, and verifies original Windows render defaults and all seven pinned lab inputs again. A failing or unobservable physical route aborts **without installing the virtual driver**. Two passes run with a strict 40-second subprocess ceiling. The normal independent app → virtual SysVAD → DSP → physical sequence still follows *only if* this prerequisite passes.

This is manual, expressly consented VM audio with a safe speaker volume, never hosted GitHub CI and never an automatic stable app action. [Failure diagnosis and acceptance limits](../../docs/audits/GRANADA_2026-10-30_PREINSTALL_PHYSICAL_GAIN_GATE.md). An A/B loopback PASS does **not** mean the virtual driver supplies PCM, that speakers audibly amplified or that arbitrary Windows apps are processed; issues #46/#48 remain open.

## Input identity across the entire disposable VM session (2026-10-27)

The manual driver-VM lab snapshots **seven exact local files** with SHA-256
*before* privileged PnP activity: the LAB INF, signed CAT, kernel SYS, managed
bridge DLL, matching C++ DSP DLL, separate Windows tone application, and WDK
Devcon.exe. Per-session metadata contains only the seven hashes, not
private endpoints, installation paths, signing keys or audio PCM.

The runner rechecks all seven inputs immediately before device installation,
device discovery, virtual and physical loopback tone phases, each of the
before/after silence controls, both independent 100%/150% source applications,
and **after removing its own virtual device**. A missing, truncated, same-size
modified, symlinked or substituted file fails closed. The guard does not
change Windows' default playback or the device-removal policy. Raw PnP
instance IDs are withheld from public CI logs.

The source-only Windows CI runs the hardware-free
native/virtual-driver/test_LabInputIntegrity.ps1 to simulate same-size
bridge mutation, truncated C++ DSP, missing kernel binary, path aliasing,
empty signed catalog and mandatory phase-check coverage.

**Important distinction:** unchanged hashes prove only *same bytes across
this one isolated session*, not trusted Microsoft production signing, a
working virtual audio driver, tested acoustic loudness or reproducible
source-to-binary provenance. A separately owner-consented VM with real
hardware, trusted driver package and rollback evidence is still mandatory.

# LouderME Virtual Render Endpoint — WDK lab prototype

**Status: real driver SOURCE DERIVATION + WDK build experiment, not a signed or installed product.**

This work derives a **single render-only virtual device** from Microsoft's
SysVAD reference at pinned commit `2dc3fd3a0cc84a2933f2194e7ec0871584979071`.
The upstream project is distributed under the **Microsoft Public License
(MS-PL)**. The derivation script checks that license and copies the full MS-PL
text alongside any patched source. All Microsoft copyright and attribution
notices remain intact. Reproduced/modified source must preserve MS-PL terms.

The derivation modifies the local checkout, **not** the official upstream
repository. It does not publish a signed driver or install an audio device.

## Actual changes to the Microsoft driver source

- Hardware ID becomes `Root\LouderMe_VirtualRender_Lab` (isolated from
  unmodified SysVAD and other vendors' drivers).
- Manufacturer, device, service and speaker-friendly labels identify
  **Michel's Lab / LouderME Virtual Audio (Lab)**.
- Endpoint miniport list contains only the virtual **speaker render** endpoint.
  No sample capture/microphone endpoints are installed; unrelated demo render
  miniports (headphone/HDMI/SPDIF) are excluded.
- Optional SysVAD render-to-disk saving is **permanently disabled** and its
  registry override is removed; the sample-generated test-tone feature is
  disabled so sound-proof tests cannot mistake synthetic driver tones for
  PCM originating from Windows playback clients.
- The selected virtual speaker is configured with a loopback-support flag,
  allowing the existing WASAPI bridge to investigate its actual PCM stream.
  **This flag is not evidence that virtual SysVAD supplies non-silent PCM to
  loopback. Test on real Windows hardware before claiming it works.**
- The WDK project now explicitly targets **Windows Desktop**, rather than
  the reference sample's Universal driver model. This is a deliberate
  product-scope decision: LouderME targets Windows desktop PCs, not IoT/Core
  or other Universal platforms. The required Desktop/WHQL INF validation
  uses `InfVerif /h`; package signing, runtime functionality and applicable
  Microsoft signing requirements are still mandatory.
- The sample extension INF remains in source for upstream build consistency
  but **must not be installed**: it contains Microsoft's demo APOs.

## Source preparation

Requires Python 3.11+ and an ordinary Git checkout of upstream source at the
pinned commit. The CI workflow checks out that revision automatically.

```powershell
git clone https://github.com/microsoft/Windows-driver-samples.git upstream
git -C upstream checkout 2dc3fd3a0cc84a2933f2194e7ec0871584979071
git -C upstream submodule update --init --recursive
python native/virtual-driver/prepare_sysvad.py --upstream-root upstream
```

The script refuses to operate on a non-pinned revision or a source tree
without the Microsoft Public License. It writes a machine-readable
`LOUDERME_LAB_MANIFEST.json` that explicitly reports:

```text
render_endpoints=1
capture_endpoints=0
driver_signed=false
driver_installed=false
real_audio_verified=false
```

## Building with WDK

Windows 11 x64 development environment needs matching Visual Studio
C++ build tools, Windows SDK, WDK headers/libraries, the WDK NuGet packages,
and upstream WIL submodule. SysVAD contains dependencies beyond its driver
project, so compile its solution rather than a bare .cpp file:

```powershell
nuget restore upstream/packages.config -PackagesDirectory upstream/packages
msbuild upstream/audio/sysvad/sysvad.sln /m /p:Configuration=Release /p:Platform=x64
```

**WDK qualification status:** earlier Universal-target attempts compiled
the `.sys` but failed the separate Universal `ApiValidator` stage.
For this Windows-only product we now build the explicit **Desktop** target
instead. Microsoft's Desktop classification does not require achieving
Universal API compatibility; it does require its own `InfVerif /h`,
compatible system APIs, proper INF/CAT packaging, Microsoft-trusted driver
signing and real-device testing. Universal compatibility can be investigated
later without mislabeling the consumer target.

**Updated qualification (2026-10-11):** the full WDK helper has now passed
on a provisioned GitHub Windows lab runner (example run
[38127383524](https://github.com/michels-lab/LouderMe/actions/runs/38127383524)):
compiled x64 kernel SYS; officially stamped INF; completed `InfVerif /h`
and `Inf2Cat` on the unsigned lab package. This proves packaging and
build reproducibility, **not** signing, installation, a usable audio endpoint,
non-silent PCM from other applications, or physical speaker processing.

The workflow `native-virtual-device-ci.yml` validates pinned Microsoft
source derivation in Ubuntu, x64 WDK compile and full INF/CAT validation
on Windows. Separate manually provisioned Windows lab machine/VM evidence
remains mandatory for driver installation and real audio acceptance.

**Do not install, publish or add the unsigned/test-signed driver to stable
LouderME installers.** Building the WDK solution may generate unsigned or
development-signed artifacts; that is not sufficient for consumer deployment.

## INF/CAT preparation on a complete Windows driver lab (unverified)

Microsoft's [WDK setup guidance](https://learn.microsoft.com/en-us/windows-hardware/drivers/download-the-wdk)
calls for matching SDK/WDK components. On a **separate lab machine** with
Windows 11 and Visual Studio 2026, install the official WDK if missing
(for example, `winget install Microsoft.WindowsWDK.10.0.28000`; follow
Microsoft's instructions for the matching SDK).

After the upstream source is prepared and the kernel `.sys` is compiled
in x64 Release, use the **validation-only** helper:

```powershell
pwsh native/virtual-driver/validate_lab_package.ps1 `
  -SysVadRoot upstream/audio/sysvad `
  -OutDir upstream/louderme-lab-package
```

It requires real `StampInf.exe`, `InfVerif.exe` and `Inf2Cat.exe`
and **fails closed** if the INF violates Windows requirements, references
missing files or cannot produce an unsigned CAT. It preserves the exact
LouderME hardware ID and checks the source manifest. It does not install
the driver, touch defaults or sign it for distribution.

**Not yet run on a fully configured driver lab.** This script alone does
not satisfy applicable Windows driver API requirements, Microsoft's driver signing,
installation, rollback or real PCM loopback acceptance.

## Device bring-up acceptance (pending, not yet passed)

A dedicated **Windows test VM or lab PC**, not a production workstation,
must validate these conditions with properly signed test binaries:

1. Driver package INF passes `InfVerif` / WDK package validation; service
   starts and exposes exactly one **render** device, no microphone.
2. Verify endpoint hardware-ID and label in Windows PnP, and that uninstall
   restores the original output device.
3. Emit a known sine-tone test signal **to the virtual endpoint itself**.
   Confirm it produces non-silent, correctly timestamped PCM via **WASAPI
   loopback of that same virtual render endpoint**. If SysVAD's virtual
   ring buffer returns silence, implement the missing render-to-loopback
   mechanism first; a device icon alone is not success.
4. With **only a lab virtual device installed**, use the bridge's dedicated
   **signal proof** mode. The test program synthesizes a low-amplitude 440 Hz
   signal and directs it to the virtual render endpoint selected by ID; it
   measures loopback PCM from that same endpoint without routing audio
   to any physical speaker:

   ```powershell
   dotnet native/windows-bridge/bin/Release/net10.0-windows/LouderMeAudioBridge.dll --list-devices
   dotnet native/windows-bridge/bin/Release/net10.0-windows/LouderMeAudioBridge.dll --probe-virtual --source-id "<LOUDEME_VIRTUAL_ENDPOINT_ID>" --confirm-experimental
   ```

   A passing measurement now requires **440 Hz tone identity** using both
   sine/cosine projections (unknown loopback phase) and minimum matched
   amplitude/coherence. It rejects 880 Hz, DC offsets, silence, short
   captures, nonfinite/misaligned float PCM and unrelated energy.
   Device-free `--check-loopback` regression tests run in Windows native
   bridge CI. This is stronger than a generic nonzero RMS, but still **not
   proof** that processed audio from another application reached speakers.

5. **New device-lab route instrument (2026-10-11):** first pass the
   virtual 440 Hz identity probe, then use `--probe-route` with a
   **different named physical endpoint** in a disposable Windows VM,
   low physical volume and no unrelated media. It emits a quiet virtual
   stimulus, runs the actual native C++ DSP, measures the independent
   physical WASAPI loopback and reports matched-440 amplitude/coherence.
   In-memory CI for the new stimulus is mandatory, but cannot substitute
   for an installed driver, physical sink or audible routing.
   ```powershell
   dotnet native/windows-bridge/bin/Release/net10.0-windows/LouderMeAudioBridge.dll --probe-route --source-id "<VIRTUAL_ID>" --output-id "<PHYSICAL_ID>" --boost 150 --confirm-experimental
   ```
   Confirm native gain ratios, real Windows-app-origin PCM, no echo/double
   playback and physical listening using separately controlled test
   evidence; the route probe alone does not prove all of these.
6. Test crash/unplug/reboot recovery, physical device switching,
   buffer underruns, playback latency, CPU, 44.1/48/96 kHz sample rates,
   and format conversion. Restore original defaults on uninstall.
7. Obtain appropriate Windows signing/distribution authorization and perform
   an isolated production installer validation. Explicit user consent is
   mandatory for any driver install/device switch.

## Safety

No driver installation, default-device modification, registry write, audio
capture or replay is performed by the preparation script or CI. Only the
separately launched experimental Windows WASAPI bridge can attempt audio
capture/replay, with explicit source/output IDs. Normal stable LouderME
continues using the documented Equalizer APO fallback.


### Reproducible disposable VM bring-up and removal helper (new)

The repository includes `native/virtual-driver/run_disposable_lab.ps1`. The
script is deliberately **not** invoked by hosted CI. It can install the
already prepared **locally trusted lab-signed** INF package via WDK
`devcon.exe`, wait for the one new root device, run both the virtual and
physical 440 Hz WAV/PCM probes, save console-only proof (no raw audio) and
remove all newly created LAB device instances in a `finally` block.

Hard preconditions: a snapshot-backed **disposable Windows VM** with audio
pass-through, elevated PowerShell 7, actual physical playback endpoint
visible to that VM, locally trusted test-signed `LouderMeVirtualRenderLab.cat`,
`TabletAudioSample.sys`, `LouderMeVirtualRenderLab.inf`, WDK
`devcon.exe`, the published `.NET 10` lab bridge DLL and
`louderme_audio_c.dll` placed beside it. The script does **not** generate,
sign or install an unsigned package, enable Windows test mode, disable
Secure Boot, switch default devices, remove other drivers or run on hardware
it cannot identify as a VM. Administrators must establish a trusted lab
signing/test policy themselves; production release will require its own
Microsoft trust/certification path.

Example **only inside that VM** after reviewing actual local paths:

```powershell
pwsh -NoProfile -File native/virtual-driver/run_disposable_lab.ps1 `
  -PackageDir "C:\lab\louderme-lab-package" `
  -DevconExe "C:\lab\devcon.exe" `
  -BridgeDll "<KIT_ROOT>/bridge/LouderMeAudioBridge.dll" `
  -IndependentToneDll "<KIT_ROOT>/source/LouderMeIndependentTone.dll" `
  -PhysicalEndpointId "<PHYSICAL_RENDER_ID_FROM_LIST_DEVICES>" `
  -UnsignedLabZip "<KIT_ROOT>/driver/LouderMe-VirtualRender-LAB-UNSIGNED.zip" `
  -UnsignedLabSha256 "<KIT_ROOT>/driver/LouderMe-VirtualRender-LAB-UNSIGNED.zip.sha256" `
  -KitZip "<APPROVED_KIT_ZIP>" -KitRoot "<KIT_ROOT>" `
  -KitSha256 "<APPROVED_64_HEX>" -KitSourceSha "<APPROVED_SOURCE_40_HEX>" -KitRunId "<APPROVED_RUN_ID>" `
  -SignToolExe "<SIGNTOOL_EXE>" -SignerThumbprint "<LAB_CERTIFICATE_THUMBPRINT>" `
  -LabConsent I_ACCEPT_DISPOSABLE_WINDOWS_VM_DRIVER_TEST
```

`-PhysicalEndpointId` comes from the bridge's `--list-devices` command
executed **inside the VM**. First run `--probe-virtual`, then
`--probe-route` automatically. A real installed LAB device is required;
there is no simulated audio-pass mode. After collection, verify that Windows
still uses the intended physical default device, then restore the **VM
snapshot**. If PnP cleanup reports an error, snapshot restore is mandatory.

For remote repeatability there is a **manual-only** workflow:
`.github/workflows/native-physical-lab-manual.yml`. It deliberately runs
**exclusively** on a self-hosted Windows runner with the
`louderme-isolated-audio-lab` label assigned to a genuinely disposable
snapshot-backed Windows VM. It requires explicit consent and absolute paths
to the VM's **pre-signed** LAB driver package, WDK devcon.exe, .NET bridge
and physical endpoint ID. Nothing executes on a GitHub-hosted Windows runner;
a missing lab runner leaves the manual workflow unstarted/queued, **not
passed**. Credentials or private code-signing keys are never workflow inputs;
test audio is not uploaded.

**Execution status: NOT RUN.** Neither a signed package installed on a real
lab VM nor actual physical playback evidence is currently available through
connected tools. PowerShell *syntax* is checked in CI without executing any
privileged installer step. A failed or missing physical test is never reported
as a working driver.

**Never report “native global audio works” until physical proof is recorded.**

## Independent Windows process input acceptance (Granada, 2026-10-21)

New **candidate** lab gate requires more than an internally generated probe tone: `native/independent-tone/LouderMeIndependentTone.csproj` builds a distinct Windows executable with no LouderMe DSP and no driver-management code. After the bridge emits `EXTERNAL_SOURCE_READY` from its active virtual capture and separate physical render monitor, the isolated lab runner plays exactly two seconds of low-volume PCM to the selected virtual device. The bridge itself synthesizes **no tone** in `--probe-app-route`, so a silent/incorrect SysVAD virtual render loopback or broken end-to-end signal transfer fails rather than producing a misleading PASS. Numeric output is checked by the physical WASAPI loopback; logs don't store raw audio.

Run only through `run_disposable_lab.ps1` in a trusted, snapshot-backed VM, supplying the additional `-IndependentToneDll` parameter alongside `-BridgeDll`, signed driver package and exact selected physical endpoint ID. The manual self-hosted VM workflow now requires `independent_tone_dll`; hosted CI cannot create a signer or install a driver. Source CI builds and validates the external executable's **hardware-free** PCM, checks the PowerShell lab scripts' syntax and runs fail-closed tests to ensure the external probe does not accidentally switch to bridge-generated tone. **This is NOT yet hardware passed, and not yet third-party generic app audio acceptance.**

**Stronger two-pass native gain acceptance:** The disposable VM now runs the independent source process at both **100%** and **150%** Boost against the exact same virtual/physical endpoint IDs. The bridge's real physical 440 Hz matched amplitude is independently recorded for each run as `independent-source-result-100.json` and `independent-source-result-150.json` (no PCM waveform retention). The lab requires their physical amplitude ratio to fall between **1.30 and 1.70**, otherwise it FAILS even if both tones were individually detected. That is a conservative controlled-route gain check, not a calibrated acoustic SPL measurement or universal application compatibility test. The lab still cannot run on hosted CI or without a locally trusted installed driver.

## Granada independent application physical gain evidence validator (2026-10-21)

`native/virtual-driver/IndependentGainCheck.ps1` is the **pure numeric proof gate** reused by the snapshot-backed VM run. It parses `independent-source-result-100.json` and `independent-source-result-150.json` from independent Windows app→virtual WASAPI→native DSP→physical loopback measurements and fails closed if one is missing, corrupt, falsely labeled, nonfinite, physically silent, low-coherence, incorrectly scoped or has a ratio outside 1.30–1.70. It never reads raw PCM or opens an endpoint. The corresponding `test_IndependentGainCheck.ps1` uses adversarial JSON fixtures in normal Windows native CI, **no signed driver or physical sound required**. The VM script writes `independent-app-boost-ratio.txt` only after the verifier approves the actual pair. Passing numeric CI fixtures does not establish installed-driver sound, calibrated loudness, arbitrary third-party apps, headphone limits, or production release.

An evidence-based **one-assistant, multi-lens** Perspective Decision Record lives at `docs/product-reviews/2026-10-21-native-windows-audio-evidence.md` with strongest counterarguments, user journey implications, owned APO versus SysVAD decision options, measurable test gates and explicit deferred AI features. This is a review, not autonomous agents, installed QA, or a shipping decision.

## Granada 2026-10-21 — no-stimulus controls bracket real independent-source PCM acceptance

A detected 440 Hz tone alone is **not causal evidence** that the separate Windows application produced it. Another stream, persistent buffer, or a compromised/stale lab trace could create a false-positive. The isolated, explicitly consented VM runner now executes the SAME `--probe-app-route` with **no source process launched** before and after the 100%/150% external app measurements. It requires the bridge to announce `EXTERNAL_SOURCE_READY` (actual virtual-capture and physical-monitor readiness), complete its real measurement window, output one fully parsed physical-loopback measurement with nonzero listener frames and no dropped samples, and return specifically its documented **missing tone** rejection. Background or residual 440 Hz matched amplitude over `0.003` forces the whole VM lab to FAIL.

Each successful negative control stores a small `no-source-control-before.json` or `no-source-control-after.json` declaration (no audio recording or endpoint IDs). A missing driver, disconnected device, an interrupted/aborted process, no monitor samples, nonfinite data, an unexpectedly successful route or pre-existing/stale control file **cannot count** as a negative-control PASS. The disposable VM's original device-instance-scoped cleanup still runs even when controls fail.

This is a **source-level and VM acceptance procedure**, not a measured success on hardware: hosted GitHub CI only parses the scripts and runs the 11 hardware-free adversarial fixtures in `test_NoSourceControlCheck.ps1`. A real signed virtual driver, VM with a reachable physical playback endpoint and owner-approved execution remain prerequisites. Silence-control tests do not certify acoustic SPL or processing from arbitrary apps.

## Granada 2026-10-21 — session-bound, cross-phase evidence acceptance

The isolated VM now generates a **fresh nonempty GUID** for each driver bring-up. The same `-SessionId` travels through the *before-silence*, external-app **100%**, external-app **150%** and *after-silence* probes. Every evidence JSON includes the session GUID and SHA-256 fingerprints of the virtual endpoint ID, physical endpoint ID, bridge DLL and independent-app DLL. **Endpoint IDs themselves are not written** to these evidence JSON files. Changes to devices, binaries or session between phases fail the final validation.

`Test-LouderMeIndependentGain -EvidenceDir <LAB_EVIDENCE_DIR> -ExpectedSessionId <LAB_SESSION_GUID>` now requires **all four distinct records** and validates both negative-control scope, matched 440 Hz silence (maximum 0.003), nonzero listener frames and the original 100%→150% physical-amplitude ratio (1.30–1.70). It cannot accept just two disconnected `PASS` result files. The GUID is recorded in `lab-metadata.txt`; it is a provenance cross-check, **not an unforgeable attestation**, and SHA-256 fingerprints do not independently certify that the driver is installed. Hardware-free CI fixtures test corrupted phases, mixed GUIDs, endpoint/binary changes, missing silence evidence and falsely inflated evidence claims.

Do **not** run `probe_independent_app_route.ps1` outside the disposable VM, use a reused evidence directory, infer human-audible SPL from PCM loopback, or publish a native driver from these tests. The actual signed-driver VM experiment and owner-approved physical acceptance remain **NOT RUN**.

## Granada 2026-10-21 — single-use VM evidence and endpoint redaction

The disposable VM runner now refuses **all existing evidence paths**, including empty directories, before any driver install. It claims a per-run GUID lock. The manual workflow uses a unique run-ID plus attempt folder. No lab evidence records are overwritten: per-phase JSON, logs, metadata and ratio use .NET FileMode.CreateNew. Each probe verifies the session lock before launching the bridge.

Runner logs replace raw WASAPI device identifiers with [REDACTED_ENDPOINT_ID], while the actual device enumeration remains available only in memory to the lab code. The hardware-free test_LabEvidenceDirectory.ps1 covers freshness, collisions, write-once immutability, existing evidence preservation and redaction. CI parses lab PowerShell and exercises these tests. This is **not** proof that a signed driver, physical audio, or arbitrary third-party playback works. No public release changes.

## Granada 2026-10-27 — actual WASAPI render-consumption evidence (source-only)

**Fixed an acceptance defect:** the prior `physicalEmitted` field was only `outputFrames` counted when PCM was **enqueued**, not when Windows' `WasapiOut` provider read it. `ReadFully` can provide zero-filled buffers; zeros read from an empty queue **must not** count as real rendered source PCM.

The experimental bridge now separately prints `virtualProcessed`, `physicalQueued`, `renderConsumed`, `starvedRenderReads`, and `dropped`. `renderConsumed` is a conservative lower bound of actual queued bytes handed to the Windows render callback and requires at least one second of physical-mix-format frames for a positive lab route. It does **not** prove acoustic SPL or even actual audio from a loudspeaker; the **independent physical WASAPI loopback** still must pass the 440 Hz identity check.

A before/after **no-stimulus** control is now invalid if *any* virtual PCM, physical enqueue or render consumption appears. The 100/150 ratio validator requires these fields in both positive phases and both negative controls. Old `physicalEmitted`-only JSON is intentionally rejected, even if the 440 Hz amplitude looks plausible. Do not migrate or reuse old positive LAB evidence folders; start a fresh unique VM session.

Full root-cause and no-hardware CI acceptance: [2026-10-27 render-consumption audit](../../docs/audits/GRANADA_2026-10-27_RENDER_CONSUMPTION_PROVENANCE.md). Physical driver bring-up, signing, audio hotplug/CPU/latency and user validation remain pending (#46/#48).


## Granada: Windows default-playback identity guard (2026-10-27)

Windows **may change the active default output without the lab script ever calling an audio-setting API**, when a new PnP render device appears. The disposable VM lab now reads a SHA-256 fingerprint of the three Windows default render endpoint roles (Console, Multimedia, Communications) using:

```powershell
dotnet native/windows-bridge/bin/Release/net10.0-windows/LouderMeAudioBridge.dll --default-render-fingerprint
```

The command is **read-only**; it prints only one SHA-256 and returns a failure when any render role is unavailable. Raw device IDs, names, audio samples, recordings and microphone capture are not printed. The lab records that fingerprint before privileged installation, verifies it immediately after install **before any tone**, after the source probes, and after uninstall in `finally`. It refuses to certify a run that switched/loses the original Windows default output. It never automatically chooses another playback device or silently changes Windows preferences; restore the VM snapshot if default identity differs. Multiple unexpected partial LAB devices likewise require snapshot reversion rather than a broad PnP cleanup sweep.

**Limit:** sampling default state at these checkpoints is not a continuous telemetry guarantee. This is device/configuration safety, **not** evidence of sound amplification, production driver signing or physical speaker SPL. The Windows CI runs a parser and 14 adversarial fixtures without installing drivers or reading local host endpoints. See [root-cause audit](../../docs/audits/GRANADA_2026-10-27_DEFAULT_RENDER_LAB_GUARD.md).

### Relay lifetime safety
Initialization and shutdown are PASSIVE_LEVEL lifecycle operations. PCM copies and buffer detachment share the spin lock; retired storage is wiped and freed outside the lock. Callers must still retain the miniport object through all callbacks and serialize lifecycle activation with teardown. A nonempty null input invalidates old FIFO content. Host fixtures race callbacks against shutdown and check zero output after shutdown/reinitialize. No driver installation or physical acceptance is implied.

Lab teardown now removes only a uniquely observed, confirmed instance after this session's install attempt. If Devcon fails before a specific instance is confirmed, the script does not guess based on the root-ID pattern; revert the required disposable VM snapshot. Final route PASS is emitted only after successful cleanup and default/input integrity checks. Default fingerprint subprocesses have bounded deadlines. No test-signing or installation is performed by source CI.

### Review the default-route evidence bundle offline (schema 2)

The optional manual-default mode now emits a final `default-route-session-proof.json`
only after the original measurement bytes survive manual restoration and owned
PnP cleanup, the exact 14-record digest manifest matches, and the numerical
100/150 + virtual/physical before/after silence gate is replayed. The receipt
is not an authenticated signature; an untrusted producer could fabricate
an entire consistent bundle. It detects missing, modified or mixed records
relative to a trusted intake and prior receipt, and does not prove acoustic
SPL, EQ, production signing or arbitrary applications.

Review from a trusted checkout, with independently recorded session UUID,
kit SHA-256, kit source SHA and Actions run ID (not values copied from the
receipt under review):

```powershell
. ./LabEvidenceDirectory.ps1
. ./DefaultRenderGuard.ps1
. ./IndependentGainCheck.ps1
$proof = Get-Content -LiteralPath (Join-Path $EvidenceDir 'default-route-session-proof.json') -Raw |
  ConvertFrom-Json -AsHashtable
Test-LouderMeDefaultRouteBundle -EvidenceDir $EvidenceDir -Receipt $proof `
  -ExpectedSessionId $ExpectedSessionId -ExpectedKitSha256 $ExpectedKitSha256 `
  -ExpectedKitSourceSha $ExpectedKitSourceSha -ExpectedKitRunId $ExpectedKitRunId
```

Schema-1 historical receipts remain historical, not equivalent to this gate.
Keep evidence local/redacted; no recording, upload, device access or new
VM operation is needed for this read-only review.


### Optional direct seven-band EQ experiment (not virtual-driver acceptance)

See [native EQ audit](../../docs/audits/GRANADA_2026-12-09_NATIVE_SEVEN_BAND_EQ_EVIDENCE.md). The bridge's new `--probe-direct-eq --output-id EXACT_PHYSICAL_ID --band-hz 1000 --confirm-experimental` is for an isolated, explicitly consented physical endpoint only. Choose one of 60/150/400/1000/2500/6000/12000 Hz. Keep device volume safe and all other audio stopped. It uses five quiet 2-second synthetic phases at 100% Boost, one -4 dB cut and a distant control; it does not install a driver or change defaults. Direct WASAPI loopback ratios are not acoustic or third-party application evidence. `--check-direct-eq` is device-free and verifies the actual managed/native PCM pipeline for all seven bands. No physical EQ run is claimed.
