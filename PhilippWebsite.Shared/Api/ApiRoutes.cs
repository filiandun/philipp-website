
namespace PhilippWebsite.Shared.Api
{
    public static class ApiRoutes
    {
        public const string GitHubWebhooks = "webhooks/github";
        
        public static class EditorContent
        {
            public const string Base = "editor-content";

            public static string GetUrl(string fileName) => $"{Base}?path={fileName}";
        }

        public const string RepositorySync = "repository-sync";

        public const string SolutionState = "solution-state";

        public static class Profile
        {
            public const string Base = "profile";

            public const string Resume = "Philipp-resume.pdf";
            public const string GitHub = "github";

            public const string ResumeUrl = Base + "/" + Resume;
            public const string GitHubUrl = Base + "/" + GitHub;
        }
    }
}
