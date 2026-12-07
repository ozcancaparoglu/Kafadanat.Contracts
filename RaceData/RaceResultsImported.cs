namespace Kafadanat.Contracts;

// Published once per race when finishing order is confirmed.
// Results contains only horses that finished (not scratched, not did-not-finish).
// ScratchedHorseNos lists the horses withdrawn from the race (non-runners). A horse that is in neither list
// ran without finishing. Null means the publisher predates this field (Contracts < 2.8.0): the reason is unknown.
public sealed record RaceResultsImported(
    Guid RaceId,
    DateTimeOffset FinishedAtUtc,
    IReadOnlyList<HorseResult> Results,
    IReadOnlyList<int>? ScratchedHorseNos = null);

public sealed record HorseResult(int HorseNo, int FinishPosition);
