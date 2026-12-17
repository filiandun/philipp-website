using System.Text.Json.Serialization;


namespace PhilippWebsite.Server.Features.GitHubWebhooks.Payloads
{
    public sealed class GitHubPushEvent
    {
        [JsonPropertyName("ref")]
        public string? Ref { get; init; }


        [JsonPropertyName("before")]
        public string? Before { get; init; }

        [JsonPropertyName("after")]
        public string? After { get; init; }


        [JsonPropertyName("repository")]
        public GitHubRepositoryPayload? Repository { get; init; }

        [JsonPropertyName("sender")]
        public GitHubUserPayload? Sender { get; init; }
    }
}