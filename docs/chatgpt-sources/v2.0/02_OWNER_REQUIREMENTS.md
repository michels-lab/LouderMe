# LouderMe — Requisitos de producto y experiencia

**Source 02/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

## Funcionalidad deseada frente a evidencia

- Control de volumen multimedia/dispositivo 0–100% separado de Boost 100–300%. Accesos 150/200/250/275/300 cuando previstos por diseño. El porcentaje digital g implica 20 log10(g/100) dB de amplitud ideal; 300% ≈ +9.54 dB, no triple sonoridad perceptiva. Advertir subida gradual, evitar saturación; no desactivar protección para aparentar mayor volumen.
- Siete bandas EQ, presets y Smart Boost como objetivos cuando estén en el backlog vigente; distinguir efecto real de UI. Probar cambios en la ruta realmente activa, con salida silenciosa o moderada al inicio. Mantener controles AV/DV/volumen conforme al diseño existente, consultar significado en código y requisito antes de modificar.
- Selector Windows oscuro aprobado: predeterminado separado de lista física, etiquetas DEFAULT/MANUAL/OFFLINE, iconos de tipo, elipsis, teclado, alto DPI, cambio/hotplug y mute del endpoint elegido. No volver a ComboBox blanco ni duplicar el nombre de salida. Android experiencia nativa, notificación del servicio y autoarranque opt-in; un estado OFF/ERROR no debe encender Boost.
- Persistencia 275/300 después de servicio/Activity/reinicio sin truncar a 250. Conservar presets, temas, estado y ruta elegida en actualización. No tocar preferencias de la otra plataforma para corregir un defecto local.

## Identidad

Logo y proporciones aprobados, lenguaje oscuro/cian coherente con identidad del producto. About en orden producto/version real, Michel Duarte (retrato canónico), Michel’s Lab, redes con icono y nombre visibles. Enlace oficial del perfil en maestro. No sustituir identidad por un dashboard genérico. QA automatizada de UI real; revisión personal después de estable según reglas vigentes, sin saltar gates físicos que sean indispensables para la promesa de audio.

## Restricciones no negociables

No Developer Edition para ninguna app (decisión global 12-nov). No grabar audio de usuario ni obtener permisos de captura sin autorización específica. No instalar driver, modificar dispositivo predeterminado, cambiar arranque de Windows o activar test-signing fuera de laboratorio desechable autorizado. No gastar en certificados, Store, infraestructura o proveedores sin autorización. No decir «funciona en todas las apps» ni «motor nativo global activo» si solo hay pruebas DSP aisladas.

## Referencias verificables

- [AGENTS.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/AGENTS.md) · [AGENTS.md](https://github.com/michels-lab/LouderMe/blob/main/AGENTS.md) (consulta viva)
- [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/PROJECT_LOG.md) · [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/main/PROJECT_LOG.md) (consulta viva)
- [docs/RELEASE_NOTES_v0.1.15.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/RELEASE_NOTES_v0.1.15.md) · [docs/RELEASE_NOTES_v0.1.15.md](https://github.com/michels-lab/LouderMe/blob/main/docs/RELEASE_NOTES_v0.1.15.md) (consulta viva)
- [docs/ABOUT.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/ABOUT.md) · [docs/ABOUT.md](https://github.com/michels-lab/LouderMe/blob/main/docs/ABOUT.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
