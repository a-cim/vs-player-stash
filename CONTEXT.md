# Player Stash

A placeable block that gives every player access to their own small, private inventory from any copy of the block in the world, whoever placed it.

## Language

**Stash**:
A placed block that opens the Stash Inventory of whichever player uses it. It belongs to no one and shows each player only their own contents.
_Avoid_: Stash chest, ender chest, storage block

**Stash Inventory**:
The one private set of slots that belongs to a single player and is the same at every Stash. It exists apart from any Stash.
_Avoid_: Stash (for the contents), cloud storage, personal storage, bank

**Shatter**:
What happens when a Stash is broken by any means: the block is destroyed and the Stash Inventory is untouched.
_Avoid_: Break, pick up, destroy

**Container Item**:
Any item that holds other items (backpacks, baskets, mining bags and the like). Container Items can never go into a Stash Inventory.
_Avoid_: Bag (too narrow)

## Renaming

The words above are the source of truth. Player-facing names live only in the mod's language file, so changing what players see is a one-file edit. Code uses the same words as this glossary. The modid (`playerstash`) and block code never change, because existing worlds depend on them.
