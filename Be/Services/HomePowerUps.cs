using Be.Contracts;
using Be.Data;
using Be.Domain;

namespace Be.Services;

/// <summary>Effects run once on the locked player, inside the home respawn transaction.</summary>
public sealed record HomePowerUp(PowerUpInfo Info, Action<Player, DateTime> Apply);

public static class HomePowerUps
{
    public const string RandomMarker = "random";

    private static readonly HomePowerUp[] Definitions =
    [
        new(new("shield", "Shield (5 seconds)"), (player, now) =>
        {
            var until = now.AddSeconds(5);
            player.Status = PlayerStatus.Protected;
            if (player.ProtectedUntil is null || player.ProtectedUntil < until)
                player.ProtectedUntil = until;
        }),
        new(new("barrier", "Barrier (+3 seconds of protection)"), (player, now) =>
        {
            var start = player.ProtectedUntil is { } end && end > now ? end : now;
            player.Status = PlayerStatus.Protected;
            player.ProtectedUntil = start.AddSeconds(3);
        }),
    ];

    public static HomePowerUp[] Available(GameSession session) => Definitions
        .Where(p => session.EnabledPowerUps == null || session.EnabledPowerUps.Contains(p.Info.Id)).ToArray();

    public static readonly IReadOnlyDictionary<string, HomePowerUp> ById =
        Definitions.ToDictionary(effect => effect.Info.Id);
    public static readonly IReadOnlyList<PowerUpInfo> Menu = Definitions.Select(effect => effect.Info).ToArray();
}
