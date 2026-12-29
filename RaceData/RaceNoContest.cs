namespace Kafadanat.Contracts;

// Published once when a race is closed without a result (Contracts v2.10.0): TJK published no finishing order for it
// (cancelled, or a sheet that names every horse the winner), and an admin declared it a no contest. It replaces
// RaceResultsImported for that race, which is then never sent. Consumers settle everything about the race as void:
// nobody won or lost, and it counts in no rate.
public sealed record RaceNoContest(
    Guid RaceId,
    DateTimeOffset DeclaredAtUtc,
    string Reason);
