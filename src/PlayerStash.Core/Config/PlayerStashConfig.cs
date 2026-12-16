namespace PlayerStash.Core.Config;

/// <summary>
/// Server settings, stored as <c>ModConfig/playerstash.json</c>. See <c>planning/decisions.md</c> § Config.
/// </summary>
public sealed class PlayerStashConfig
{
    /// <summary>How many slots every Stash Inventory has. Lowering it hides items in the removed slots; it never deletes them.</summary>
    public int SlotCount { get; set; } = 6;

    /// <summary>When on, a Shatter drops the Stash itself. Off by default: a Shatter drops nothing.</summary>
    public bool ShatterDropsStash { get; set; }
}
