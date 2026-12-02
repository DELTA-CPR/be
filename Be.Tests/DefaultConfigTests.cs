using Be.Data;
using Be.Domain;

namespace Be.Tests;

public sealed class DefaultConfigTests
{
    [Fact]
    public void New_sessions_respawn_automatically_after_ten_seconds()
    {
        var config = new SessionConfig();

        Assert.Equal(10, config.RespawnSeconds);
        Assert.Equal(RespawnMode.Timer, config.RespawnMode);
    }
}
