using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;


public static class GetKpiSmEndpoint
{
    public static RouteHandlerBuilder MapGetKpiSmEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapGet("/getFromSm/{id:int}/{name:string}", GetKpiSmHandler.GetKpiSmHandle)
            .WithName("GetKPIFromSupermarkt");
    }
}
