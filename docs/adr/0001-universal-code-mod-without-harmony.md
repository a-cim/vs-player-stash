# One universal code mod, without Harmony

The Stash needs a block, a recipe and a window on the client, and a per-player Stash Inventory that only the server may change. So Player Stash is a single `Universal` code mod (`requiredOnClient` and `requiredOnServer`): players download it automatically when they join. Everything it needs (a block class, an inventory, a GUI dialog, world save data, chat commands, a network channel) is in the public modding API, so it uses no Harmony patches, which tend to break between game versions. Rules that don't need the game live in the VS-free `PlayerStash.Core` library so they can be unit-tested in CI.

## Consequences

- Every client on the server must have the mod; it can't be server-only.
- If a later feature seems to need Harmony, that is a new ADR, not a quiet exception.
