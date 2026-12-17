



public static class TeamEndpoints
{
    public static RouteGroupBuilder MapAllTeamEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder teamGroup = endpoints.MapGroup("/team").WithTags("Teams");

        teamGroup.MapTeamLoginEndpoint();
        teamGroup.MapCreateTeamEndpoint()
            .RequireAuthorization("SpelleiderPolicy");

        return teamGroup;
    }
}