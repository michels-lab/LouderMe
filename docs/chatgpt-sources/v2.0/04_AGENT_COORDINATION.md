# LouderMe — Coordinación de agentes y laboratorio

**Source 04/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

Mantener fronteras: Android servicio/estado, Android UI/actualizador, Windows endpoint/APO, Windows UI/instalador, DSP puro, bridge/driver y distribución. Cambios simultáneos sobre `BoostLevelPolicy`, almacenamiento o update requieren un solo propietario de contrato; revisar no solo archivos sino identidad/formatos/versiones. El agente de distribución consume binarios verificados; no copia implementación. `PROJECT_LOG.md` es bitácora local; decisiones comunes se elevan al maestro con enlaces, nunca secretos.

## Matriz de roles

| Rol | Puede demostrar | No puede declarar por su cuenta |
|---|---|---|
| Maintainer | código y test reproducible de ruta | ganancia audible universal |
| QA | fixture PCM, native/CI, navegación instalada | aceptación física sin dispositivo |
| Release manager | tags, assets, hashes, certificado y feeds | firma/Store/Play si no se verificaron |
| Operador autorizado | medición local y observación real de dispositivo | compatibilidad de otros dispositivos a partir de uno |

No hay twin separado. Preservar documentación histórica de diagnóstico pero no activar APK/EXE ni gates Developer. Usar auditoría segura en producto normal o herramientas offline. Un agente no debe pedir credenciales ni datos de audio real. Coordinar scripts de lab con recurso exclusivo, identidad de VM y supervisor humano; no matar procesos ajenos. Ante colisión de PR usar diff/CLAIM y handoff; no forzar takeover. Registrar base, head, files, evidencia, pendiente y condición de reentrada. Evitar nueva rama si un PR ya es dueño de la corrección.

## Driver

Un catálogo WDK sin firma no es instalable en PC normal. `prepare_signed_vm_lab.ps1` exige artefacto original y sidecar, cert de laboratorio ya autorizado, SignTool y salida nueva en VM; `run_disposable_lab.ps1` requiere pruebas de procedencia y pertenencia INF/SYS al catálogo. No generar/instalar certificados o cambiar política del host sin permiso. No sacar audio de contenido privado. Mantener tareas destructivas detrás de gate específico, no de una orden genérica.

## Referencias verificables

- [docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) · [docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md](https://github.com/michels-lab/LouderMe/blob/main/docs/STORE_DISTRIBUTION_NATIVE_ROUTE_2026-11-12.md) (consulta viva)
- [docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md) · [docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/main/docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md) (consulta viva)
- [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/PROJECT_LOG.md) · [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/main/PROJECT_LOG.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
