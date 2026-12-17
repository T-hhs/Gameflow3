

using PortfolioBackend.Features.Blogs.GetBlog;

public static class DoelEndpoints
{
    public static RouteGroupBuilder MapAllDoelEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder doelGroup = endpoints.MapGroup("/doel").WithTags("Doel");

        doelGroup.MapGetDoelEndpoint();
        doelGroup.MapCreateDoelEndpoint();
        doelGroup.MapGetDoelenEndpoint();

        return doelGroup;
    }
}