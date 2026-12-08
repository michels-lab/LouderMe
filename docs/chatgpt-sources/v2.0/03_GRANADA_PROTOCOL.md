# LouderMe — Granada: campañas de audio

**Source 03/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

## Paquetes funcionales elegibles (solo si el dueño habilita LouderMe)

| Paquete | Resultado concreto | Regresiones y gates |
|---|---|---|
| A — Estado y persistencia | nivel 100–300, efecto/estado real, restore servicio y UI | 275/300, OFF/ERROR, datos malformados, reinicio |
| B — Ruta Windows | selección/default/hotplug, volumen/mute, conexión APO observable | endpoint ausente, desconexión, cambio rápido, persistencia; PC real aparte |
| C — EQ/DSP | respuesta medida de siete bandas y ganancia/bypass reproducibles | tonos sintéticos, peaks, silencio, clipping, latencia y continuidad |
| D — Instalación/update | flujo Setup + Portable y Direct sin perder estado | checksum exacto, identidad APK, firma, downgrade, cancelar y rollback |
| E — Native lab | WDK/PCM y bridge aislados, evidencia independiente | VM autorizada y snapshot; no driver host normal ni publicación automática |

Escoger bloque compatible con autorización y recursos; no iniciar lab E por falta de trabajo si no hay VM/equipo/consentimiento. Usar fixture sintético no audio personal. No confundir mejora de DSP de laboratorio con implementación estable. No repetir una prueba sonora que requiere propietario, conservar el gate abierto y avanzar un paquete de software independiente. Si falla el efecto, comprobar capa exacta (persistencia, APO link, endpoint, captura/entrega, renderer) antes de retocar UI. Mantener el release vigente intacto mientras se investiga.

Granada Engine y LouderMe están excluidos de ciertas propuestas automáticas del supervisor Granada; consultar decisión viva antes de asignar este producto a un runtime. Operación Granada del usuario no equivale a activar ese motor.## Contrato común de ejecución (no sustituye al repositorio dueño)

1. Abrir `AGENTS.md` si existe, README, decisiones del dueño, instrucciones de subdirectorios, bitácora y progreso local. Consultar el Main Repo: `GLOBAL_RULES.md`, `APP_REGISTRY.md`, `AUDIT_STATUS.md`, `reports/ACTION_QUEUE.md`, `docs/GOVERNANCE_AND_REPORTING.md`, `docs/AGENT_OPERATING_PROTOCOL.md` y los estándares pertinentes. No importar archivos de implementación de otra app.
2. Fijar SHA de main y del objetivo, inspeccionar PR, diferencias, claims/handoffs y trabajos vivos; distinguir una rama candidata, un tag estable, un informe histórico y una ejecución real. Si cambió HEAD, volver a revisar solo las dependencias afectadas.
3. Seleccionar un flujo completo de alto impacto o normalmente 3–6 entregables sustanciales. Establecer superficies, contratos, criterios de aceptación, riesgos, pruebas, recursos y dueño de cada paquete. Priorizar P0 y convergencia. Si hay >12 PR abiertos, >8 de implementación o >3 líneas funcionales independientes, congelar nuevas ramas no críticas y converger según el protocolo maestro.
4. Implementar sobre ramas/worktrees independientes, usar herramientas existentes y comprobar la regresión que reproduce el fallo original. No reducir requisitos ni borrar datos para lograr verde. Evitar gastos, servicios y operaciones reales no autorizadas. Durante CI pendiente trabajar en otro paquete elegible que no choque con archivos ni recursos ocupados. Tras dos intentos equivalentes sin avance, cambiar estrategia y registrar causa.
5. Validar SHA exacto, pruebas negativas, integración y evidencias aplicables; registrar por separado estado fuente, CI, ejecución real, integración, distribución y aceptación física. No confundir un informe o commit con avance funcional. No afirmar agentes lanzados si solo se usaron roles de revisión mental o pruebas deterministas.
6. Cerrar con bitácora, evidencia, próximo punto de entrada, bloqueos y ruta global X/Y (cuando existe métrica válida). Para proyectos de investigación usar hitos por línea, no porcentaje inventado de tesis. Sincronizar reporte maestro si aplica, preservando cambios de otros agentes; si no se confirma main central, declarar MASTER_SYNC_BLOCKED y SHA/reentrada. La operación termina cuando se agota trabajo útil seguro o existe un límite real, no por un cronómetro ni una microentrega. No prometer ejecución de fondo no verificada.

## Referencias verificables

- [.michelslab/GRANADA.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/.michelslab/GRANADA.md) · [.michelslab/GRANADA.md](https://github.com/michels-lab/LouderMe/blob/main/.michelslab/GRANADA.md) (consulta viva)
- [docs/PROJECT_PROTOCOL.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/PROJECT_PROTOCOL.md) · [docs/PROJECT_PROTOCOL.md](https://github.com/michels-lab/LouderMe/blob/main/docs/PROJECT_PROTOCOL.md) (consulta viva)
- [docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) · [docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md](https://github.com/michels-lab/LouderMe/blob/main/docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
