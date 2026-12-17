

using PortfolioBackend.Features.Blogs.GetBlog;

public static class KpiEndpoints
{
    public static RouteGroupBuilder MapAllKpiEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder kpiGroup = endpoints.MapGroup("/kpi").WithTags("KPI");

        kpiGroup.MapGetKpiEndpoint();
        kpiGroup.MapCreateKpiEndpoint();
        kpiGroup.MapGetKpiSmEndpoint();

        return kpiGroup;
    }
}