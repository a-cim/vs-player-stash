# Coding standards

Rules for Player Stash code. Formatting (LF, 4 spaces, file-scoped namespaces) is in `.editorconfig`.

## Boundaries

- **`PlayerStash.Core` references no Vintage Story assemblies.** Rules that can be tested without a game (config, slot counts, what may go into a Stash Inventory) live there, with unit tests. *(ADR 0001)*
- **No Harmony.** Use the public API and vanilla classes. If something truly can't be done without it, write an ADR first. *(ADR 0001)*
- **No code copied from GPL mods.** Read them for ideas only.

## Server authority

- **The server owns every Stash Inventory.** The client only shows what the server sends and asks to move items; it never decides what a Stash Inventory holds.
- **A Stash Inventory is keyed by player UID**, never by player name and never by Stash position.

## Threads

- **Game API calls from other threads go through `sapi.Event.EnqueueMainThreadTask`.** Never block the server thread.
- **Event handlers are subscribed once and unsubscribed in `Dispose`.**

## Naming

- **Code names follow `CONTEXT.md`.** For example `StashInventory`, not `PlayerStorage` or `EnderChest`.
- **Player-facing text only in the lang file.** No display strings in code.

## Packaging

- **Vintage Story DLLs are referenced with `Private=false` and never end up in the mod zip.** That includes `VintagestoryAPI.dll`, `Newtonsoft.Json.dll`, `0Harmony.dll` and `protobuf-net.dll`. `build/Package.targets` fails the build if one does.
