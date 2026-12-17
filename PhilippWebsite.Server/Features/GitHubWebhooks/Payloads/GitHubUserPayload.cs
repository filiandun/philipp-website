using System.Text.Json.Serialization;


namespace PhilippWebsite.Server.Features.GitHubWebhooks.Payloads
{
    public sealed class GitHubUserPayload
    {
        [JsonPropertyName("login")]
        public string? Login { get; init; }
    }
}