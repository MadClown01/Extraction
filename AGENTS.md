# Extraction

Unity 6 project. Start at `GameSceneBootstrapper.Awake()` in `Assets/Scripts/`.

- Keep gameplay state and rules in models, Unity interactions in views, and coordination in presenters.
- Grid Y increases downward. World Y increases upward.
- Preserve Unity `.meta` files, serialized references, and prefab links.
- After gameplay changes, check compilation and test affected behavior in Play Mode.
- Regularly suggest improvements to existing documentation as you work.
- Follow [DOCS.md](DOCS.md).
- Keep [GAME_DESIGN.md](GAME_DESIGN.md) current with design decisions and [BACKLOG.md](BACKLOG.md) current with planned and completed work.

## Working practices

- Prioritise Codex usage efficiency over execution speed.
- Work autonomously until the requested task is complete.
- Avoid subagents unless explicitly requested.
- Read only relevant files and avoid redundant investigation.
- Keep responses concise.
- Verify changes using the most targeted checks available.
