using System.Text.Json.Serialization;


namespace PhilippWebsite.Server.Features.GitHubWebhooks.Payloads
{
    public sealed class GitHubRepositoryPayload
    {
        [JsonPropertyName("name")]
        public string? Name { get; init; }

        [JsonPropertyName("full_name")]
        public string? FullName { get; init; }


        [JsonPropertyName("owner")]
        public GitHubUserPayload? Owner { get; init; }

        [JsonPropertyName("default_branch")]
        public string? DefaultBranch { get; init; }
    }
}