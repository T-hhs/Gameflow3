using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;



public static class GetDoelEndpoint
{
    public static RouteHandlerBuilder MapGetDoelEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapGet("/get/{id:int}", GetDoelHandler.GetDoelHandle)
            .WithName("GetDoel");
    }
}
