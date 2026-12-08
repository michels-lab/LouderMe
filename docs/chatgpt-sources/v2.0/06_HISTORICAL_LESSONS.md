# LouderMe — Lecciones históricas y prevención

**Source 06/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

| Evidencia histórica | Error de interpretación o implementación | Prevención concreta |
|---|---|---|
| Windows 0.1.12 sliders respondían pero sonido no cambiaba; owner confirmó 0.1.13 | UI ≠ procesamiento | probar ruta APO, salida real, external app y control positivo/negativo; no afirmar universalidad |
| Android persistencia 275/300 bajaba a 250 | clamps duplicados | política única de nivel en store/Activity/servicio/boot; test 275 y 300 y OFF/ERROR |
| ComboBox blanco y nombre repetido (0.1.20) | look genérico y redundancia | DarkOutputPicker, default separado, contraste, DPI/teclado y endpoint desconectado |
| About tap no navegaba en CI | hit target de Text no era clickable parent | resolver árbol real, máximo tres taps, confirmar Back/About antes de captura |
| Pixel Launcher ANR en emulador | sistema bloqueado no es evidencia de About | recuperación específica en emulador desechable, fail closed si otro ANR |
| CAT firmado no probaba INF/SYS | firma aislada sin binding | verify /pa y /pa /c para cada archivo exacto de ZIP WDK con sidecar; nunca host normal |
| Loopback/replay | confundir captura con efecto global | ruta única y bypass, medir latencia/feedback |
| README 0.1.14/0.1.19 desactualizado | asumir latest por texto | comparar latest/tag/assets y log, corregir cabecera preservando historia |
| Developer docs antiguas | política cancelada | regla 21 12-nov; QA normal sin twin |

Cada incidente futuro: caso mínimo, capa dueña, reproducción negativa, parche, nueva prueba positiva, alcance de exact CI y aceptación física que falta. No convertir la tabla en bugs activos: verificar versión y commit. No ampliar permisos de captura o volumen para reparar una prueba. Si un usuario dice que funciona, registrar como aceptación del dispositivo y versión reportados, no como certificado de medición.

## Referencias verificables

- [docs/WINDOWS_OWNER_AUDIO_VALIDATION_2026-10-12.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/WINDOWS_OWNER_AUDIO_VALIDATION_2026-10-12.md) · [docs/WINDOWS_OWNER_AUDIO_VALIDATION_2026-10-12.md](https://github.com/michels-lab/LouderMe/blob/main/docs/WINDOWS_OWNER_AUDIO_VALIDATION_2026-10-12.md) (consulta viva)
- [docs/RELEASE_NOTES_v0.1.15.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/RELEASE_NOTES_v0.1.15.md) · [docs/RELEASE_NOTES_v0.1.15.md](https://github.com/michels-lab/LouderMe/blob/main/docs/RELEASE_NOTES_v0.1.15.md) (consulta viva)
- [docs/ANDROID_VISUAL_NAVIGATION_QA.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/ANDROID_VISUAL_NAVIGATION_QA.md) · [docs/ANDROID_VISUAL_NAVIGATION_QA.md](https://github.com/michels-lab/LouderMe/blob/main/docs/ANDROID_VISUAL_NAVIGATION_QA.md) (consulta viva)
- [docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) · [docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md](https://github.com/michels-lab/LouderMe/blob/main/docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) (consulta viva)
- [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/PROJECT_LOG.md) · [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/main/PROJECT_LOG.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
