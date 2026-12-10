namespace backend.features.ronde.createRonde;

public sealed record CreateRondeRequest(
    int GameId,
    int RondeNummer,
    string Seizoen,
    int Tijdsduur
);