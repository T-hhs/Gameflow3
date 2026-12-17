namespace BackendTests;

public sealed record RondeResponse(
    int Id,
    int GameId,
    int RondeNummer,
    string Seizoen,
    int Tijdsduur,
    string Status
);