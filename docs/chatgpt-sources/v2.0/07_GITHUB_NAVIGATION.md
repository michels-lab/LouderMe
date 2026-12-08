# LouderMe — Navegación y mantenimiento

**Source 07/07 · v2.0 · 8 de diciembre de 2026.**  
**Repositorio dueño:** [michels-lab/LouderMe](https://github.com/michels-lab/LouderMe).  
**Corte de referencia main:** `94943681238db61523aa8530e2ec9d70752a39fc`.  
**Autoridad transversal:** [michels-lab/Michel-Software-Standards](https://github.com/michels-lab/Michel-Software-Standards), `5b2dc9edf63f615755dd190965491a6342a2f515`.  
**Uso:** guía durable; verificar autoridad y HEAD vivos. Las entradas históricas no son órdenes ni evidencia nueva.

## Rutas de búsqueda

Inicio: README, AGENTS, `.michelslab/project.yml`, PROJECT_LOG, CHANGELOG. Arquitectura: `docs/ARCHITECTURE.md`, `docs/NATIVE_AUDIO_ENGINE_ARCHITECTURE.md`, `docs/INFRASTRUCTURE_AUDIT.md`. Android: `app/src/main/java/com/michelslab/louderme/`, `app/src/test/`, Gradle en raíz; Windows: `desktop/src/LouderMeDesktop/`, `desktop/installer/`, `desktop/releases/`; nativo: `native/audio-engine/`, `native/virtual-driver/`; scripts: `tools/`; pipelines: `.github/workflows/`.

[Distribución oficial](https://github.com/michels-lab/LouderME-Releases/releases/latest). [Histórico de referencia 0.1.15/0.1.21](https://github.com/michels-lab/LouderME-Releases/releases/tag/louderme-android-v0.1.15-desktop-v0.1.21). [PR vivos](https://github.com/michels-lab/LouderMe/pulls) y [Actions](https://github.com/michels-lab/LouderMe/actions). No usar documentación antigua de sideload para asumir host/versión actual: verificar feed oficial y configuración del código. No importar fuentes de repos ajenos.

## Mantenimiento Sources

Ocho módulos, versión documental separada de software. Crear revisión nueva cuando cambia una decisión durable, conservar antiguas como historia, verificar manifiesto y links, nunca incluir datos locales/sesiones/certificados. `docs/chatgpt-sources/vX.Y/` es archivo propuesto; verificar existencia real antes de enlazar. Archivar solo material seguro para la visibilidad real del repo; si es público, no transferir contexto privado. Los Sources no sustituyen logs, claims ni release gates. Las discrepancias se corrigen en la fuente de verdad y se documentan aquí; no inventar release para resolver README. El repositorio se consultó por árbol y documentos seleccionados, no mediante auditoría línea por línea ni ejecución física.

## Referencias verificables

- [README.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/README.md) · [README.md](https://github.com/michels-lab/LouderMe/blob/main/README.md) (consulta viva)
- [AGENTS.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/AGENTS.md) · [AGENTS.md](https://github.com/michels-lab/LouderMe/blob/main/AGENTS.md) (consulta viva)
- [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/PROJECT_LOG.md) · [PROJECT_LOG.md](https://github.com/michels-lab/LouderMe/blob/main/PROJECT_LOG.md) (consulta viva)
- [docs/ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/ARCHITECTURE.md) · [docs/ARCHITECTURE.md](https://github.com/michels-lab/LouderMe/blob/main/docs/ARCHITECTURE.md) (consulta viva)
- [docs/PRIVACY_POLICY.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/PRIVACY_POLICY.md) · [docs/PRIVACY_POLICY.md](https://github.com/michels-lab/LouderMe/blob/main/docs/PRIVACY_POLICY.md) (consulta viva)
- [docs/SIDELOAD_UPDATE_CHANNEL.md](https://github.com/michels-lab/LouderMe/blob/94943681238db61523aa8530e2ec9d70752a39fc/docs/SIDELOAD_UPDATE_CHANNEL.md) · [docs/SIDELOAD_UPDATE_CHANNEL.md](https://github.com/michels-lab/LouderMe/blob/main/docs/SIDELOAD_UPDATE_CHANNEL.md) (consulta viva)

- [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/GLOBAL_RULES.md) · [GLOBAL_RULES.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/GLOBAL_RULES.md) (consulta viva)
- [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) · [standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/GRANADA_CONTINUOUS_BLOCK_PROTOCOL.md) (consulta viva)
- [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/PROJECT_PROGRESS_STANDARD.md) · [standards/PROJECT_PROGRESS_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/PROJECT_PROGRESS_STANDARD.md) (consulta viva)
- [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/5b2dc9edf63f615755dd190965491a6342a2f515/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) · [standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md](https://github.com/michels-lab/Michel-Software-Standards/blob/main/standards/AGENT_RECURRENCE_PREVENTION_STANDARD.md) (consulta viva)
