

namespace PhilippWebsite.Server.Infrastructure.GitHub
{
    public static class GitHubContentRules
    {
        public const string BaseUrl = "https://api.github.com/";

        private static readonly HashSet<string> _allowedFileExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            // C#, .NET, WPF
            ".cs",
            ".razor",
            ".xaml",
            ".csproj",
            ".sln",
            ".slnx",
            ".props",
            ".targets",
            ".resx",
            ".config",

            // VS Code Extension
            ".ts",
            ".tsx",
            ".js",
            ".mjs",
            ".cjs",
            ".json",
            ".jsonc",
            ".vscodeignore",

            // Web (Blazor)
            ".html",
            ".htm",
            ".css",
            ".scss",
            ".less",
            ".svg",

            // Docs
            ".md",
            ".txt",
            ".yml",
            ".yaml",
            ".xml",
            ".editorconfig",
            ".gitattributes",
            ".gitignore",
            ".dockerignore",
            ".http"
        };

        private static readonly HashSet<string> _allowedFileNames = new(StringComparer.OrdinalIgnoreCase)
        {
            "dockerfile",
            "license",
            "cname"
        };


        public static bool IsAllowedFile(string path)
        {
            string fileName = Path.GetFileName(path);
            if (_allowedFileNames.Contains(fileName)) return true;

            string extension = Path.GetExtension(path);
            return _allowedFileExtensions.Contains(extension);
        }

        public static string GetZipUrl(string username, string repo, string sha) => $"repos/{username}/{repo}/zipball/{sha}";
    }
}
