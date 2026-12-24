using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


public static class GetRanglijstEndpoint
{
    public static RouteHandlerBuilder MapGetRanglijstEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapGet("/ranglijst", GetRanglijstHandler.GetRanglijstHandle)
            .WithName("GetRanglijst");
    }
}
