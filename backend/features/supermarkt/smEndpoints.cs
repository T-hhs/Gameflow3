

using PortfolioBackend.Features.Blogs.GetBlog;

public static class SmEndpoints
{
    public static RouteGroupBuilder MapAllSmEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder smGroup = endpoints.MapGroup("/supermarkt").WithTags("Supermarkten");

        smGroup.MapGetSmEndpoint()
            .RequireAuthorization("TeamPolicy");
        smGroup.MapCreateSmEndpoint()
            .RequireAuthorization("SpelleiderPolicy");

        return smGroup;
    }
}