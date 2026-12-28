namespace Kafadanat.Contracts;

// Published in the evening for each race of the next day (Sicilimiz, Contracts v2.9.0): the horses still running and
// every fact RaceData holds for them, as they stand at TakenAtUtc. Prediction locks Kafadanat's official picks from it,
// so it needs no user token to read RaceData. A race can be sent again (a later evening run); a consumer that already
// made its pick for the race keeps it.
public sealed record RaceCardSnapshot(
    Guid RaceId,
    Guid CityId,
    string CityName,
    DateOnly RaceDate,
    int RaceNo,
    DateTimeOffset? PostTime,
    DateTimeOffset TakenAtUtc,
    IReadOnlyList<RaceCardHorse> Horses);

// Facts are keyed like horse_facts.criterion_key ("horse.form_score", "horse.handicap"); a fact the horse lacks is absent.
public sealed record RaceCardHorse(
    Guid HorseId,
    int HorseNo,
    string Name,
    IReadOnlyDictionary<string, decimal> Facts);
