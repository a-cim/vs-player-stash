using Newtonsoft.Json;
using PlayerStash.Core.Config;
using Xunit;

namespace PlayerStash.Core.Tests;

public sealed class PlayerStashConfigTests
{
    [Fact]
    public void Defaults_match_the_design()
    {
        var config = new PlayerStashConfig();

        Assert.Equal(6, config.SlotCount);
        Assert.False(config.ShatterDropsStash);
    }

    [Fact]
    public void Missing_settings_keep_their_defaults_when_read()
    {
        // The game reads mod configs with Newtonsoft.Json; an older or hand-written file may leave settings out.
        var config = JsonConvert.DeserializeObject<PlayerStashConfig>("{ \"ShatterDropsStash\": true }")!;

        Assert.Equal(6, config.SlotCount);
        Assert.True(config.ShatterDropsStash);
    }
}
