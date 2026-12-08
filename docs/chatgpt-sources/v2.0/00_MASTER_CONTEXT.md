# LouderMe — Contexto maestro y alcance

**Source 00/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

LouderMe es el amplificador/ecualizador de audio de Michel’s Lab para Windows y Android. El éxito se mide por un cambio de señal realmente entregado en una ruta legítima, con volumen de dispositivo y Boost independientes, control de saturación y restauración segura. No basta un slider que se mueve ni el estado «Attached». Mantener la identidad visual y la independencia del producto; no convertirlo en reproductor obligatorio ni en app de captura.

## Jerarquía y alcance

El repositorio de fuente es el dueño de código y pruebas; `michels-lab/LouderME-Releases` es distribución y feeds, no implementación. El Main Repo rige reglas transversales, especialmente privacidad, versiones, releases y QA. Leer la decisión más reciente antes de aplicar textos antiguos. Desde 12-nov-2026 se cancelaron **todas las Developer Editions**: conservar historia, no desarrollar, construir, probar o publicar un twin separado. Diagnóstico normal de la app sí está permitido. No eliminar código o datos por esa decisión.

## Corte verificable (8-dic, no estado permanente)

El endpoint latest del canal público devuelve `louderme-android-v0.1.15-desktop-v0.1.21` publicado 17-nov-2026, seis assets: APK Direct, Setup y Portable Windows más tres SHA-256. `PROJECT_LOG.md` concuerda: Android 0.1.15/versionCode 16; Windows 0.1.21. README aún anuncia 0.1.14/0.1.19: discrepancia documental, no publicar de nuevo para corregirla. Fuente Windows `636cabe68b4840ff88836decb3fa01fedf5f8075` según log; Android distinto (`56d9340b` abreviado según log). La aceptación física de selector/hotplug en 0.1.21 y persistencia 275/300 en Galaxy no se deduce de la release. El reporte maestro marca baseline_pending: no inventar porcentaje.

El motor C++ nativo y su ruta de laboratorio no son sustituto instalado de Equalizer APO. Android session-0 depende de fabricante, dispositivo y app. No afirmar funcionamiento universal, firma Windows, Store ni Play publicado sin evidencia. El repo registra una meta futura de motor propio sin APO; no reabrir desarrollo si la prioridad actual del dueño lo excluye.

## Referencias verificables

- [README.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/README.md) · [README.md](https://github.com/michels-lab/LouderMe/blob/main/README.md) (consulta viva)
- [AGENTS.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/AGENTS.md) · [AGENTS.md](https://github.com/michels-lab/LouderMe/blob/main/AGENTS.md) (consulta viva)
- [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/PROJECT_LOG.md) · [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/main/PROJECT_LOG.md) (consulta viva)
- [docs/PROJECT_PROTOCOL.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/PROJECT_PROTOCOL.md) · [docs/PROJECT_PROTOCOL.md](https://github.com/michels-lab/LouderMe/blob/main/docs/PROJECT_PROTOCOL.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
