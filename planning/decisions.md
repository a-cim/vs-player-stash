# Player Stash: design decisions (v1)

From the design interview on 2026-12-15. Terms are defined in [CONTEXT.md](../CONTEXT.md). Idea credited to Vykax.

## Identity
- Display name "Player Stash" (may change; lives only in the lang file). Modid `playerstash`, repo `a-cim/vs-player-stash`. Target VS 1.22.x.
- Vocabulary: CONTEXT.md is the source of truth; all player-facing text in the lang file; code names match the glossary; modid and block code never change.

## Core rules
- A Stash has no owner. Anyone can use any Stash and only ever sees their own Stash Inventory.
- The Stash Inventory exists independent of every Stash. It survives death, never expires, and is only cleared by an admin.
- Container Items (backpacks, baskets, mining bags, anything that holds items) can't go in.
- No hopper or chute automation.
- No placement limits.

## Shatter
- Normal block and claim rules decide who can break a Stash. Any kind of destruction is a Shatter.
- Drops nothing by default. With `ShatterDropsStash` on, it drops the Stash itself.
- Plays a pottery-break sound.
- Anyone who has that Stash open gets their window closed.

## Recipe
- Empty Linen sack + 1 log (any wood) + knife (any tier). The knife loses 1 durability and isn't consumed.
- To verify: whether VS already refuses a full sack in the grid. If it doesn't, the recipe enforces an empty one.

## Config (`ModConfig/playerstash.json`)
- `SlotCount` (default 6). When it's lowered, items in removed slots are hidden, not deleted.
- `ShatterDropsStash` (default false).

## Admin
- `/stash inspect <player>` (works on offline players too, and shows every slot, hidden ones included) and `/stash clear <player>`. Players get no commands.
- Only one viewer at a time. If the player has it open, the admin gets "in use".
- Both commands are logged to the server log with who ran them and when.

## Look
- v1 reskins a vanilla shape (a tied sack on a stump).

## Definition of done (v1)
- Builds and runs on 1.22.x. Tested in single player and on a local multiplayer server with 2 clients. A GitHub release zip goes to Vykax to try on the live server. The ModDB listing waits for Vykax's approval. The description credits Vykax.

## Deferred
- How and when the Stash Inventory is saved and synced to the client (technical spike).

## Future features
- Admin and player viewing the same Stash Inventory live (check feasibility; th3dilli may have a similar mod worth studying).
- After a SlotCount decrease, let players see the hidden slots so they can take items out, but not add to them.
- Placement limits as a config option.
- Custom model.
