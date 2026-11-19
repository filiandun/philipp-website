
namespace PhilippWebsite.Server.Services.RepositorySync.Queue
{
    public record class RepositorySyncRequest
    {
        public string CommitSha { get; init; }

        public string Username { get; init; }
        public string Repository { get; init; }
        public string Branch { get; init; }


        public RepositorySyncRequest(string commitSha, string username, string repository, string branch)
        {
            CommitSha = commitSha;

            Username = username;
            Repository = repository;
            Branch = branch;
        }
    }
}