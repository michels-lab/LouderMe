# LouderMe — Arquitectura de señal y plataforma

**Source 01/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

## Mapa de componentes

| Capa | Dueño del código (rutas observadas) | Contrato |
|---|---|---|
| Android UI | `app/src/main/java/com/michelslab/louderme/ui/LouderMeApp.kt`, `LouderMeTheme.kt`, `BrandComponents.kt` | estado visible, navegación y controles reales |
| Servicio | `audio/AudioBoostService.kt`, `AudioEngine.kt`, `AudioEngineUiState.kt` bajo el mismo package | servicio iniciado por usuario, estado observado, liberación de efectos |
| Ganancia | `BoostMath.kt`, `BoostLevelPolicy.kt`, `BoostQuickLevels.kt`, `AudioBoostStateStore.kt` | 100–300% objetivo, persistencia validada |
| Efectos | `SessionZeroAudioEngine.kt`, `SessionZeroEqualizer.kt`, `PeakProtectionPolicy.kt`, `MediaRouteContinuity.kt` | LoudnessEnhancer(0), fallback DynamicsProcessing(0), EQ Android y límites reales |
| Arranque | `startup/BootCompletedReceiver.kt`, `BootResumePolicy.kt`, `StartupPreferences.kt` | opt-in, restaurar solo si corresponde |
| Windows | `desktop/src/LouderMeDesktop/AudioDeviceController.cs`, `DarkOutputPicker.cs`, `DesktopAudioSettings.cs`, `BoostCommitPolicy.cs`, `BoostMath.cs` | endpoint, persistencia, volumen/mute y señal independiente |
| Actualización | `update/DirectUpdateController.kt`, `DirectUpdateManifest.kt`, `UpdateCoordinator.kt`, `PlayUpdateController.kt`, `DesktopUpdateService.cs` | autenticidad, integridad, versiones y canal correcto |
| DSP independiente | `native/audio-engine/` | C++17 PCM float, siete biquads, suavizado y limitación; no E/S autónoma |
| Driver/VM | `native/virtual-driver/` | piloto experimental WDK/VM, no ruta estable |

## Flujo y física de audio

Android usa AudioManager para volumen multimedia, separado de AudioEffect. El efecto session-0 puede ser rechazado o liberado por el sistema; reflejar capacidad, control y motivo de error, no inventar estado. Las frecuencias objetivo del EQ son 60, 150, 400, 1000, 2500, 6000 y 12000 Hz; mapear a bandas/rangos disponibles del dispositivo. Preservar preset y configuración sin asumir identidad exacta de filtros hardware.

En Windows estable, LouderMe modifica/configura Equalizer APO si está instalado y enlazado al dispositivo elegido. Diferenciar seguir predeterminado de selección manual; si desaparece un endpoint no sustituirlo silenciosamente ni perder preferencias. Control de volumen/mute en el endpoint correcto; el archivo APO correcto no demuestra que el reproductor use esa ruta. El DSP experimental recibe muestras, procesa y devuelve muestras; hace falta integración de plataforma, sincronización de reloj, formatos y salida exactamente una vez. WASAPI loopback por sí solo no modifica el audio original: captura+replay ingenuos causan audio doble, eco y latencia. Exclusive/offload/DRM pueden excluir efectos. La arquitectura histórica describe gain del núcleo hasta 250%; verificar rango en el código de DSP actual antes de prometer 300% para esa ruta.

## Persistencia y seguridad

Guardar localmente preferencias permitidas, sin capturar micrófono ni contenido reproducido. El manifiesto de privacidad es un contrato a reauditar si se modifica el flujo. No incluir grabación, captura de reproducción, telemetría ni elevación silenciosa. Mantener parámetros versionados y evitar bloqueo de callback, clicks, clipping y runaway feedback. Exigir bypass seguro y liberar recursos al parar; preservar estado de usuario al cambiar ruta o reiniciar.

## Referencias verificables

- [docs/ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/ARCHITECTURE.md) · [docs/ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/main/docs/ARCHITECTURE.md) (consulta viva)
- [docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md) · [docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/main/docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md) (consulta viva)
- [docs/PRIVACY_POLICY.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/PRIVACY_POLICY.md) · [docs/PRIVACY_POLICY.md](https://github.com/michels-lab/LouderMe/blob/main/docs/PRIVACY_POLICY.md) (consulta viva)
- [docs/SIDELOAD_UPDATE_CHANNEL.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/SIDELOAD_UPDATE_CHANNEL.md) · [docs/SIDELOAD_UPDATE_CHANNEL.md](https://github.com/michels-lab/LouderMe/blob/main/docs/SIDELOAD_UPDATE_CHANNEL.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
