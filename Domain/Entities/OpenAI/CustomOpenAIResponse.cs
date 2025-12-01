using System.Text.Json.Serialization;

namespace Domain.Entities.OpenAI
{
    public sealed class CustomOpenAIResponse
    {
        [JsonPropertyName("choices")]
        public List<CustomChoice> Choices { get; set; } = null!;

        [JsonPropertyName("usage")]
        public Usage Usage { get; set; } = null!;
    }

    public sealed class CustomChoice
    {
        [JsonPropertyName("message")]
        public CustomMessage Message { get; set; } = null!;
    }

    public sealed class PromptTokenDetails
    {
        [JsonPropertyName("cached_tokens")]
        public int? CachedTokens { get; set; }
    }

    public sealed class Usage
    {
        [JsonPropertyName("prompt_tokens")]
        public int PromptTokens { get; set; }

        [JsonPropertyName("completion_tokens")]
        public int CompletionTokens { get; set; }

        [JsonPropertyName("total_tokens")]
        public int TotalTokens { get; set; }

        [JsonPropertyName("prompt_token_details")]
        public PromptTokenDetails? PromptTokenDetails { get; set; }
    }
}
