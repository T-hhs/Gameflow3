using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;



public static class GetDoelenEndpoint
{
    public static RouteHandlerBuilder MapGetDoelenEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapGet("/get/{supermarkt:int}", GetDoelenHandler.GetDoelenHandle)
            .WithName("GetDoelen");
    }
}
