using OpenAI.Chat;
using ShayariSuite.Models;

namespace ShayariSuite.Services
{
    public interface IPoetryService
    {
        Task<PoemResponse> GeneratePoemAsync(PoemRequest request);
    }

    public class OpenAIPoetryService : IPoetryService
    {
        private readonly string _apiKey = "";

        public OpenAIPoetryService(IConfiguration configuration)
        {
            _apiKey = configuration["OpenAI:ApiKey"];
        }

        public async Task<PoemResponse> GeneratePoemAsync(PoemRequest request)
        {
            var client = new ChatClient("gpt-4o-mini", _apiKey);

            var systemPrompt = @"You are an elite, poetic AI assistant for 'Shayari Suite'. 
                                 Write exclusively in 'Priya's Style': Emotional, deeply authentic, 
                                 with subtle Urdu/Hindi-influenced English vocabulary (e.g., using words like 'ruhani', 'fitoor', but in English contexts). 
                                 Keep it concise, formatting it beautifully with line breaks. No markdown formatting, just the raw poetry.";

            var userPrompt = $"Write a poem about '{request.Topic}' with a '{request.Mood}' mood.";

            ChatCompletion completion = await client.CompleteChatAsync(
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
             );

            var aiGeneratedText = completion.Content[0].Text;

            return new PoemResponse
            {
                Title = $"A {request.Mood} Poem on {request.Topic}",
                Content = aiGeneratedText,
                GeneratedAt = DateTime.UtcNow
            };
        }
    }
}