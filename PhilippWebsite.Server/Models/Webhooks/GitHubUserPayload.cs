using System.Text.Json.Serialization;


namespace PhilippWebsite.Server.Models.Webhooks
{
    public sealed class GitHubUserPayload
    {
        [JsonPropertyName("login")]
        public string? Login { get; init; }
    }
}