namespace PortfolioBackend.Features.Blogs.GetBlog;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;



public static class GetKpiEndpoint
{
    public static RouteHandlerBuilder MapGetKpiEndpoint(this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapGet("/get/{id:int}", GetKpiHandler.GetKpiHandle)
            .WithName("GetKPI");
    }
}
