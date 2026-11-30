# Systems

One document per system that, if it were wrong, would stop the packages working. Each one says what
the system owns, how it works, what must stay true, and the traps already found. File references
point at `master`.

| System | Package | Owns |
|---|---|---|
| [Game events](game-events.md) | Core, runtime | Signals as assets, listeners, the clean start of each Play session |
| [Game variables](game-variables.md) | Core, runtime | Shared values, change notices, text conversion |
| [Asset change hub](asset-change-hub.md) | Core, editor | The one feed of asset imports, deletes and moves |
| [Asset buckets](asset-buckets.md) | Core, both | Named asset lists that fill themselves from folders |
| [Singletons and app lifecycle](singletons-and-lifecycle.md) | Core, runtime | One instance per manager; knowing when the app is quitting |
| [Wait helpers](wait-helpers.md) | Core, runtime | Cancellable waits on Unity 6 `Awaitable` |
| [Toolbox settings](toolbox-settings.md) | Core, editor | Shared and per-machine settings, and the Project Settings page |

## Considered and left out

- **The utility and extension libraries** (`Runtime/Utils`): many small helpers, none of which the
  packages stop without. A broken helper breaks its callers, and their tests catch it.
- **The UI bindings, lifecycle components and animator helpers**: components that sit on top of
  game events and variables. They own no shared state of their own.
- **AutoFill, the searchable popup, the progress bars and the inspector attributes**: editor
  conveniences. If one breaks, only that piece of the Inspector stops working.
- **Every window in the Tools package** (Asset Dragnet, Bookmarks, Screenshot, Resaver and others):
  each one is self-contained, and none is used by another.
