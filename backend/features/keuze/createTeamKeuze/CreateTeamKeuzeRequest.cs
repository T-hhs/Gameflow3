namespace backend.features.keuze.createTeamKeuze;

public sealed record CreateTeamKeuzeRequest(
    int RondeId,
    int KeuzeId
);