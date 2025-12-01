using System.Text.Json.Serialization;

namespace Domain.Entities.OpenAI
{
    public sealed class CustomOpenAIRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = null!;

        [JsonPropertyName("messages")]
        public List<CustomMessage> Messages { get; set; } = null!;
    }
}
