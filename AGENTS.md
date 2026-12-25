# PESTILENTIA | Development instructions

Start with [project context](Documentation/PROJECT_CONTEXT.md). Check the active phase and its acceptance criteria in the [roadmap](Documentation/ROADMAP.md). Consult the [game design](Documentation/GDD.md), [visual direction](Documentation/VISUAL_DIRECTION.md) and [technical architecture](Documentation/TECHNICAL_ARCHITECTURE.md) before changing their respective areas.

## Scope and continuity

- Inspect the working tree, installed versions and affected assets first. Preserve unrelated work, asset GUIDs and previous functionality. Move Unity assets with their metadata. Keep generated caches and IDE files out of source changes.
- Work within the requested phase. An example, proposed implementation or later roadmap entry does not authorize implementation. Record approved decisions in the relevant document and update context when scope changes.
- Target Windows PC, Unity URP and C#. Keep the first-person retro combat readable, the ecosystem autonomous and progression bounded. Preserve noncombat options and the viability of both narrative paths. Leave the opening cinematic deferred until explicitly scheduled.
- Prioritize one polished playable slice. Justify new dependencies, version changes and project-wide settings changes against the current phase. Keep experiments isolated.

## Engineering conventions

- Use PascalCase for types, methods and properties, camelCase for parameters and locals, and _camelCase for private fields. Match component file and class names. Prefer private serialized fields and small public APIs. Express units in names where ambiguous.
- Organize by responsibility. Keep simulation rules independently testable, use Unity components for engine integration and ScriptableObjects for shared definitions. Keep mutable state per instance. Avoid global managers and hidden singleton dependencies.
- Make ownership and event lifetimes explicit. Tune gameplay through data. Profile representative scenes before optimizing. Never hand-edit generated project files to fix Unity compilation.

## Phase handoff

Run the current acceptance checks and relevant earlier regression checks. Report files changed, behavior delivered, checks run and results, skipped checks with reasons, risks, pending decisions and readiness for the next phase. Update documentation to reflect actual progress. Leave failed gates visible.
