namespace Web.Services;

public interface IStoryTeller
{
    Task<string> GenerateAsync(string idea, CancellationToken cancellationToken);
}
