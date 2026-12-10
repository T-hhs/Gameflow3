
public static class UpdateKpiEndpoint
{
    public static RouteHandlerBuilder MapUpdateKpiEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapPost("/update", UpdateKpiHandler.UpdateKpiHandle)
            .WithName("UpdateKPI");
    }
}
