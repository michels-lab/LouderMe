# LouderMe — QA, medición y releases

**Source 05/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

## Matriz de aceptación

| Superficie | Prueba automatizada relevante | Puerta real separada |
|---|---|---|
| Android nivel | `BoostLevelPolicyTest`, `BoostMathTest`, `BoostQuickLevelsTest`, `BootResumePolicyTest` | Galaxy, reinicio, servicio, apps externas |
| EQ | `EqualizerPresetsTest`, `EqualizerStorageResilienceTest`, `PeakProtectionPolicyTest` | ganancia real, distorsión, salida segura |
| Ruta | `MediaRouteContinuityTest`, `SessionZeroAttachmentPolicyTest`, `AudioRouteLabelTest` | Bluetooth/cable/USB y desconexión física |
| UI | Android installed Home/About y Windows render instalado | no tomar launcher/ANR como pantalla de producto; owner feedback posterior |
| Update | `DirectUpdateManifestTest`, Desktop update integrity | actualización in-place con firmante idéntico, datos conservados |
| Native | native-audio-engine-ci, native-virtual-device-ci, WDK trust/testkit | bridge en VM, ruta única, salida física autorizada |

Prueba PCM: usar señal sintética moderada, amplitud/ventana conocidas, medir ganancia relativa sobre el mismo intervalo y frecuencia; declarar clipping, limitador, RMS/peak, latencia y underruns. Un retorno «success» del DSP no prueba salida WASAPI. Una medición digital no prueba presión sonora. No probar ganancia extrema en auriculares a volumen alto. Gate acústico humano nunca se inventa; si no se dispone de dispositivo, bloquear solo la afirmación dependiente.

## Publicación

GitHub Actions exact-head: `android-ci-release.yml`, `build-louderme-desktop.yml`, `release-louderme-desktop.yml`, `android-visual-navigation-contract.yml`, `android-signing-artifact-hygiene.yml`, `native-audio-engine-ci.yml`; consultar triggers. Preflight Play AAB/MSIX no es publicación. Solo estable, sin RC ni beta; autorización vigente y gates obligatorios. Android Direct package `com.michelslab.louderme`, APK más nuevo, checksum SHA-256, certificado coincidente, PackageInstaller y consentimiento Android. Play usa su mecanismo propio sin sideload permission. Windows Setup y Portable con versión real y sidecars. No modificar assets/tag existentes. Canal oficial `michels-lab/LouderME-Releases`, `louderme/latest.json` y `louderme-desktop/latest.json`; cotejar ambos feeds con release y hashes. Reutilizar APK/EXE intacto de plataforma no modificada con procedencia separada. Fuente, build, firma y distribución son etapas distintas. No publicar clave, cert privado, tokens ni Developer Edition. Documentar resultado en `PROJECT_LOG.md` y README con metadatos reales, sin convertir la revisión visual posterior en permiso de saltar gate técnico.

## Referencias verificables

- [docs/PROJECT_PROTOCOL.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/PROJECT_PROTOCOL.md) · [docs/PROJECT_PROTOCOL.md](https://github.com/michels-lab/LouderMe/blob/main/docs/PROJECT_PROTOCOL.md) (consulta viva)
- [docs/SIDELOAD_UPDATE_CHANNEL.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/SIDELOAD_UPDATE_CHANNEL.md) · [docs/SIDELOAD_UPDATE_CHANNEL.md](https://github.com/michels-lab/LouderMe/blob/main/docs/SIDELOAD_UPDATE_CHANNEL.md) (consulta viva)
- [docs/ANDROID_VISUAL_NAVIGATION_QA.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/ANDROID_VISUAL_NAVIGATION_QA.md) · [docs/ANDROID_VISUAL_NAVIGATION_QA.md](https://github.com/michels-lab/LouderMe/blob/main/docs/ANDROID_VISUAL_NAVIGATION_QA.md) (consulta viva)
- [docs/RELEASE_NOTES_v0.1.15.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/RELEASE_NOTES_v0.1.15.md) · [docs/RELEASE_NOTES_v0.1.15.md](https://github.com/michels-lab/LouderMe/blob/main/docs/RELEASE_NOTES_v0.1.15.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
