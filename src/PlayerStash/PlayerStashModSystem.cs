using PlayerStash.Core.Config;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace PlayerStash;

/// <summary>
/// Entry point. Runs on both sides: the server owns every Stash Inventory, and the client needs the Stash block
/// and its window. For now it only loads the config; the Stash block and Stash Inventory come in later issues.
/// </summary>
public sealed class PlayerStashModSystem : ModSystem
{
    private const string ConfigFileName = "playerstash.json";

    public PlayerStashConfig Config { get; private set; } = new();

    public override void StartServerSide(ICoreServerAPI api)
    {
        Config = LoadConfig(api);
        api.Logger.Notification($"[playerstash] Loaded: SlotCount={Config.SlotCount}, ShatterDropsStash={Config.ShatterDropsStash}");
    }

    private static PlayerStashConfig LoadConfig(ICoreServerAPI api)
    {
        PlayerStashConfig? config = null;
        try
        {
            config = api.LoadModConfig<PlayerStashConfig>(ConfigFileName);
        }
        catch (System.Exception e)
        {
            api.Logger.Error($"[playerstash] Could not read ModConfig/{ConfigFileName}, using defaults: {e.Message}");
            return new PlayerStashConfig();
        }

        // Writing it back adds any setting missing from the file, at its default, and keeps the owner's values.
        config ??= new PlayerStashConfig();
        api.StoreModConfig(config, ConfigFileName);
        return config;
    }
}
