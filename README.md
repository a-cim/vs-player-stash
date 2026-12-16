# Player Stash

A craftable Stash block for **Vintage Story**. Every Stash opens your own small, private Stash Inventory: the same items at every Stash in the world, whoever placed it. Anyone can use any Stash and only ever sees their own items. Breaking a Stash Shatters it, and your items stay safe in your Stash Inventory.

The idea comes from **Vykax**.

> **Status: in development, not playable yet.** The design is in [`planning/decisions.md`](planning/decisions.md) and the vocabulary in [`CONTEXT.md`](CONTEXT.md). Work is tracked in [GitHub Issues](https://github.com/a-cim/vs-player-stash/issues).

## Target

- Vintage Story **1.22.x** (.NET 10)
- Universal mod: install it on the server; players download it automatically when they join.

## Planned features (v1)

- **Recipe:** an empty Linen sack, 1 log (any wood) and a knife (any tier, loses 1 durability).
- **6 slots** per player by default. Backpacks, baskets and other Container Items can't go in. No hopper or chute automation.
- **Shatter:** breaking a Stash (subject to normal block and land-claim rules) destroys it and drops nothing, unless the server turns on `ShatterDropsStash`. The Stash Inventory survives death and never expires.
- **Admin commands:** `/stash inspect <player>` and `/stash clear <player>`, for online and offline players. Both are logged.

## Settings

`ModConfig/playerstash.json`, created on first start. Changes take effect after a restart.

| Setting | Default | What it does |
| --- | --- | --- |
| `SlotCount` | `6` | Slots in every Stash Inventory. Lowering it hides items in the removed slots; it never deletes them. |
| `ShatterDropsStash` | `false` | When on, a Shattered Stash drops itself. |

## Building

You need the .NET 10 SDK and a Vintage Story 1.22.x install. The game's DLLs can't be redistributed, so point the `VINTAGE_STORY` environment variable at the install folder (the one containing `VintagestoryAPI.dll`):

```sh
# Windows (new terminals pick it up):  setx VINTAGE_STORY "C:\path\to\Vintagestory"
export VINTAGE_STORY=/path/to/vintagestory

dotnet build PlayerStash.slnx
dotnet test tests/PlayerStash.Core.Tests                     # needs no Vintage Story install
dotnet publish src/PlayerStash/PlayerStash.csproj -c Release  # writes dist/playerstash_<version>.zip
```

The version comes from `src/PlayerStash/modinfo.json`.

CI (`.github/workflows/ci.yml`) builds and tests `PlayerStash.Core` only, on every push to `main` and every pull request. It doesn't build the mod project, so build that locally before opening a PR.

### Releasing

Releases are built on GitHub by `.github/workflows/release.yml`. It downloads the official Vintage Story server for the build only (cached between runs); no game files end up in the repo or the zip.

1. Bump `"version"` in `src/PlayerStash/modinfo.json` in a PR, and merge it.
2. Tag the merge on `main` with the same version and push the tag (`git tag v0.1.0 && git push origin v0.1.0`).
3. The workflow tests, builds `playerstash_<version>.zip` and creates the **Player Stash <version>** release. If the tag doesn't match `modinfo.json`, it stops without releasing.

To try the build without releasing, run the workflow by hand (**Actions → Release → Run workflow**); the zip is attached to the run. When the server moves to a new game version, update `VS_VERSION` at the top of the workflow.

## Credits

- **Vykax**, for the idea.

## License

[MIT](LICENSE).
