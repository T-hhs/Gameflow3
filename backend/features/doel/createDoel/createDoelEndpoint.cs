
public static class CreateDoelEndpoint
{
    public static RouteHandlerBuilder MapCreateDoelEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapPost("/create", CreateDoelHandler.CreateDoelHandle)
            .WithName("CreateDoel");
    }
}
