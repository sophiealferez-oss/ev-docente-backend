using System.Text.Json.Serialization;

namespace Domain.Entities.OpenAI
{
    public sealed class CustomMessage
    {
        [JsonPropertyName("role")]
        public string Role { get; set; } = null!;

        [JsonPropertyName("content")]
        public string Content { get; set; } = null!;
    }
}
