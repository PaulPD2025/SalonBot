using SalonBot.AIModule.Interfaces;

public class HuggingFaceClient : IAIClient
{
    public Task<string> GenerateAsync(string prompt) =>
        Task.FromResult("[stub AI response]");
}

public class PromptBuilder : IPromptBuilder
{
    public string BuildPrompt(object userData) => "[stub prompt]";
}

public class StyleRecommendationService : IStyleRecommendationService
{
    public Task<string> GetRecommendationsAsync(object userData) =>
        Task.FromResult("[stub recommendations]");
}

public class AIResponseParser : IAIResponseParser
{
    public object Parse(string response) => new { Result = "stub" };
}