namespace Kafadanat.Contracts;

public static class RoutingKeys
{
    public const string RaceDayImported      = "racedata.imported";
    public const string RaceResultsImported  = "racedata.results.imported";
    // Next-day race cards for Sicilimiz; under racedata.* so Prediction's existing binding catches it.
    public const string RaceCardSnapshot     = "racedata.card.snapshot";
    // A race closed without a result; under racedata.* so Prediction's existing binding catches it.
    public const string RaceNoContest        = "racedata.race.nocontest";
    public const string EngineRunRequested   = "prediction.run.requested";
    public const string EngineRunCompleted   = "prediction.run.completed";
    public const string RunSettled           = "wallet.run.settled";
    public const string RunRefunded          = "wallet.run.refunded";
    public const string EngineRunFailed      = "prediction.run.failed";
    public const string PredictionReady      = "prediction.ready";
    public const string UserDeleted          = "wallet.user.deleted";
    public const string UsernameChanged      = "auth.username.changed";
    // Under wallet.* so the binding Wallet already has catches it (it was prediction.game.reward, which no queue binds; nothing published it).
    public const string GameRewardEarned     = "wallet.game.reward";
    public const string LeaderboardRewardEarned = "wallet.leaderboard.reward";
    // Under wallet.* so the binding Wallet already has catches it; Auth publishes it, Wallet is the only consumer.
    public const string InviteRegistered     = "wallet.invite.registered";
}