using Microsoft.AspNetCore.Http.HttpResults;
using Web.Services;

namespace Web.Stories;

public static class StoriesEndpoints
{
    public static IEndpointRouteBuilder MapStories(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapPost("/api/stories", async Task<Ok<StoryResponse>> (
            CreateStoryRequest request,
            IStoryTeller storyTeller,
            CancellationToken cancellationToken) =>
        {
            var story = await storyTeller.GenerateAsync(request.Idea, cancellationToken);
            return TypedResults.Ok(new StoryResponse(story));
        })
            .WithName("GenerateStory")
            .WithSummary("Generate a short story from an idea")
            .WithDescription("Uses the configured Microsoft Foundry deployment to write a short story in Spanish.")
            .Produces<StoryResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem();

        return endpoints;
    }
}
