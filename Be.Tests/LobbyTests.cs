
using System.Net;
using System.Net.Http.Json;
using Be.Contracts;
using Be.Domain;
using Be.Infrastructure;
using Microsoft.AspNetCore.SignalR;

namespace Be.Tests;

public sealed class LobbyTests(GameFactory factory)
{
    // EC-BE-001
    [Fact]
    public async Task Joining_with_unknown_session_code_is_rejected()
    {
        using var http = factory.CreateClient();

        var response = await http.PostAsJsonAsync(
            "/api/sessions/join",
            new JoinSessionRequest("INVALID"),
            GameJson.Options);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains(
            ErrorCodes.SessionNotFound,
            await response.Content.ReadAsStringAsync());
    }

    // EC-BE-002
    [Fact]
    public async Task Device_link_without_token_is_rejected()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        using var http = factory.CreateClient();

        var response = await http.PostAsJsonAsync(
            $"/api/sessions/{m.SessionId}/device-link",
            new DeviceLinkRequest(1),
            GameJson.Options);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // EC-BE-003
    [Fact]
    public async Task Device_link_with_invalid_token_is_rejected()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        using var http = factory.CreateClient();
        http.DefaultRequestHeaders.Authorization =
            new("Bearer", "invalid-token");

        var response = await http.PostAsJsonAsync(
            $"/api/sessions/{m.SessionId}/device-link",
            new DeviceLinkRequest(1),
            GameJson.Options);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // EC-BE-004
    [Fact]
    public async Task Game_cannot_start_with_only_one_occupied_team()
    {
        await using var m = await TestMatch.StartAsync(
            factory,
            players:
            [
                new("Anna", "blue", 1),
                new("Bob", "blue", 2),
            ],
            start: false);

        await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("StartGame"));

        Assert.Equal(
            SessionStatus.Lobby,
            (await m.State(m.Admin)).Status);
    }

    // EC-BE-005
    [Fact]
    public async Task Game_cannot_start_without_players()
    {
        await using var m = await TestMatch.StartAsync(
            factory,
            players: [],
            start: false);

        await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("StartGame"));

        Assert.Equal(
            SessionStatus.Lobby,
            (await m.State(m.Admin)).Status);
    }

    // EC-BE-006
    [Fact]
    public async Task Game_config_cannot_be_changed_during_running_match()
    {
        await using var m = await TestMatch.StartAsync(factory);

        var original = (await m.State(m.Admin)).Config;

        var changed = original with
        {
            RespawnSeconds = 60
        };

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("UpdateGameConfig", changed));

        Assert.Contains(ErrorCodes.WrongPhase, error.Message);

        var current = (await m.State(m.Admin)).Config;

        Assert.Equal(original, current);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3601)]
    public async Task Invalid_respawn_seconds_are_rejected(int seconds)
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var config = TestMatch.DefaultConfig with
        {
            RespawnSeconds = seconds
        };

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("UpdateGameConfig", config));

        Assert.Contains(ErrorCodes.InvalidArgument, error.Message);

        Assert.Equal(
            TestMatch.DefaultConfig.RespawnSeconds,
            (await m.State(m.Admin)).Config.RespawnSeconds);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(3599)]
    [InlineData(3600)]
    public async Task Valid_respawn_boundary_values_are_accepted(int seconds)
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var config = TestMatch.DefaultConfig with
        {
            RespawnSeconds = seconds
        };

        await m.Admin.Invoke("UpdateGameConfig", config);

        Assert.Equal(
            seconds,
            (await m.State(m.Admin)).Config.RespawnSeconds);
    }
    [Theory]
    [InlineData(9)]
    [InlineData(5001)]
    public async Task Invalid_fire_window_is_rejected(int milliseconds)
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var config = TestMatch.DefaultConfig with
        {
            FireWindowMs = milliseconds
        };

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("UpdateGameConfig", config));

        Assert.Contains(ErrorCodes.InvalidArgument, error.Message);
    }
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("123456789012345678901234567890123")]
    public async Task Invalid_player_nickname_is_rejected(string nickname)
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke<PlayerRegistration>(
                "RegisterPlayer",
                new RegisterPlayerRequest(nickname, "blue", 20)));

        Assert.Contains(ErrorCodes.InvalidArgument, error.Message);
    }

    // EC-BE-039
    [Fact]
    public async Task Player_nickname_and_team_can_be_updated_in_lobby()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var before = await m.Admin.Invoke<MappingTable>(
            "GetMappingTable");

        await m.Admin.Invoke("UpdatePlayer",
            new UpdatePlayerRequest(
                m.Id("Anna"), "Alice", "red",
                ReleaseDevice: false));

        var after = await m.Admin.Invoke<MappingTable>(
            "GetMappingTable");

        var player = after.Markers.Single(
            p => p.PlayerId == m.Id("Anna"));

        Assert.Equal("Alice", player.Nickname);
        Assert.Equal("red", player.TeamId);
        Assert.Equal(before.Version + 1, after.Version);
    }

    // EC-BE-040
    [Fact]
    public async Task Player_cannot_change_team_during_running_match()
    {
        await using var m = await TestMatch.StartAsync(factory);

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("UpdatePlayer",
                new UpdatePlayerRequest(
                    m.Id("Anna"), null, "red",
                    ReleaseDevice: false)));

        Assert.Contains(ErrorCodes.WrongPhase, error.Message);

        var table = await m.Admin.Invoke<MappingTable>(
            "GetMappingTable");

        Assert.Equal("blue", table.Markers.Single(
            p => p.PlayerId == m.Id("Anna")).TeamId);
    }

    // EC-BE-041
    [Fact]
    public async Task Removed_player_disappears_from_mapping_table()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        await m.Admin.Invoke("RemovePlayer", m.Id("Anna"));

        var table = await m.Admin.Invoke<MappingTable>(
            "GetMappingTable");

        Assert.DoesNotContain(table.Markers,
            p => p.PlayerId == m.Id("Anna"));

        await m["Anna"].WaitFor<string>("Kicked");
    }

    // EC-BE-042
    [Fact]
    public async Task Removing_unknown_player_is_rejected()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("RemovePlayer", "unknown_player"));

        Assert.Contains(ErrorCodes.PlayerNotFound, error.Message);
    }

    // EC-BE-043
    [Fact]
    public async Task Registering_player_in_unknown_team_is_rejected()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke<PlayerRegistration>(
                "RegisterPlayer",
                new RegisterPlayerRequest("Eve", "unknown", 20)));

        Assert.Contains(ErrorCodes.TeamNotFound, error.Message);
    }

    // EC-BE-044
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Spawn_point_with_empty_name_is_rejected(string name)
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke<SpawnPointInfo>(
                "RegisterSpawnPoint",
                new RegisterSpawnPointRequest(42, name, "blue")));

        Assert.Contains(ErrorCodes.InvalidArgument, error.Message);
    }

    // EC-BE-045
    [Fact]
    public async Task Removed_spawn_point_disappears_from_mapping_table()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var spawn = await m.Admin.Invoke<SpawnPointInfo>(
            "RegisterSpawnPoint",
            new RegisterSpawnPointRequest(42, "Neutral base", null));

        await m.Admin.Invoke("RemoveSpawnPoint", spawn.SpawnPointId);

        var table = await m.Admin.Invoke<MappingTable>(
            "GetMappingTable");

        Assert.DoesNotContain(table.Markers,
            p => p.MarkerId == 42);
    }

    // EC-BE-046
    [Fact]
    public async Task Removing_unknown_spawn_point_is_rejected()
    {
        await using var m = await TestMatch.StartAsync(
            factory, start: false);

        var error = await Assert.ThrowsAsync<HubException>(() =>
            m.Admin.Invoke("RemoveSpawnPoint", "unknown_spawn"));

        Assert.Contains(ErrorCodes.SpawnPointNotFound, error.Message);
    }
}
