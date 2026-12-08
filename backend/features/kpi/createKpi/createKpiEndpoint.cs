
public static class CreateKpiEndpoint
{
    public static RouteHandlerBuilder MapCreateKpiEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapPost("/create", CreateKpiHandler.CreateKpiHandle)
            .WithName("CreateKPI");
    }
}
