using System.Text;
using System.Text.RegularExpressions;
using System.Web;

using TextMateSharp.Grammars;
using TextMateSharp.Internal.Themes.Reader;
using TextMateSharp.Registry;
using TextMateSharp.Themes;


namespace PhilippWebsite.Server.Features.EditorContent.Syntax
{
    public class SyntaxHighlighterService : ISyntaxHighlighterService
    {
        private readonly ILogger<SyntaxHighlighterService> _logger;

        private readonly IWebHostEnvironment _environment;

        private readonly RegistryOptions _registryOptions;
        private readonly Registry _registry;

        private readonly Theme _theme;

        private readonly Lock _lock = new();

        private static readonly Regex LinkRegex = new(SyntaxHighlighterConstants.LinkPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private static readonly Regex MailtoRegex = new(SyntaxHighlighterConstants.MailtoPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);


        public SyntaxHighlighterService(ILogger<SyntaxHighlighterService> logger, IWebHostEnvironment environment)
        {
            this._logger = logger;

            this._environment = environment;

            this._registryOptions = new RegistryOptions(ThemeName.VisualStudioDark);
            this._registry = new Registry(this._registryOptions);

            this._theme = this.LoadTheme();
        }


        public string[] GetHighlightedHtml(string fileContent, string filePath, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(fileContent))
            {
                this._logger.LogDebug("Content from '{FilePath}' is empty.", filePath);

                return [];
            }

            string fileExtension = Path.GetExtension(filePath)?.ToLowerInvariant() ?? string.Empty;

            IGrammar grammar;
            lock (this._lock) 
            {
                grammar = this._registry.LoadGrammar(this._registryOptions.GetScopeByExtension(fileExtension));
            }

            if (grammar == null)
            {
                this._logger.LogInformation("File '{FilePath}' has unknown extension '{FileExtension}', return raw lines.", filePath, fileExtension);

                return fileContent.Split('\n');
            }

            string[] highlightedLines = this.HighlightFileContent(fileContent, fileExtension, grammar, cancellationToken);

            this._logger.LogInformation("File Content by '{FilePath}' was highlighted as '{Language}', lines count {LinesCount}.", filePath, grammar.GetScopeName(), highlightedLines.Length);

            return highlightedLines;
        }


        private string[] HighlightFileContent(string fileContent, string fileExtension, IGrammar grammar, CancellationToken cancellationToken)
        {
            List<string> highlightedLines = new List<string>();

            IStateStack? ruleStack = null;

            using StringReader reader = new StringReader(fileContent);

            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                cancellationToken.ThrowIfCancellationRequested();

                ITokenizeLineResult result = grammar.TokenizeLine(line, ruleStack, TimeSpan.MaxValue);
                ruleStack = result.RuleStack;

                StringBuilder stringBuilder = new StringBuilder();

                foreach (var token in result.Tokens)
                {
                    int foregroundId = -1;

                    foreach (var themeRule in this._theme.Match(token.Scopes))
                    {
                        if (foregroundId == -1 && themeRule.foreground > 0)
                        {
                            foregroundId = themeRule.foreground;
                        }
                    }

                    string colorHex = foregroundId != -1 ? this._theme.GetColor(foregroundId) : SyntaxHighlighterConstants.DefaultColor;

                    int length = Math.Min(token.EndIndex, line.Length) - token.StartIndex;
                    string textSegment = line.Substring(token.StartIndex, length);

                    string escapedText = HttpUtility.HtmlEncode(textSegment);

                    string highlightedEscapedText = this.HighlightEscapedText(fileExtension, escapedText, colorHex);

                    stringBuilder.Append(highlightedEscapedText);
                }

                highlightedLines.Add(stringBuilder.ToString());
            }

            return highlightedLines.ToArray();
        }

        private string HighlightEscapedText(string fileExtension, string escapedText, string colorHex)
        {
            string processedText = escapedText;

            if (fileExtension == ".md" || fileExtension == ".markdown")
            {
                processedText = LinkRegex.Replace(processedText, match => string.Format(SyntaxHighlighterConstants.LinkTag, match.Value, SyntaxHighlighterConstants.LinkColor, match.Value));

                processedText = MailtoRegex.Replace(processedText, match => string.Format(SyntaxHighlighterConstants.MailtoTag, match.Value, SyntaxHighlighterConstants.LinkColor, match.Value));

                if (processedText != escapedText)
                {
                    this._logger.LogTrace("Highlighted link inside segment '{TextSegment}'.", escapedText);
                }
            }

            return string.Format(SyntaxHighlighterConstants.SpanTag, colorHex, processedText);
        }


        private Theme LoadTheme()
        {
            string themeFile = SyntaxHighlighterConstants.ThemeFileName;
            string themePath = Path.Combine(this._environment.ContentRootPath, "LocalData", "Resources", themeFile);

            if (File.Exists(themePath))
            {
                using FileStream stream = File.OpenRead(themePath);
                using StreamReader reader = new StreamReader(stream);

                IRawTheme customTheme = ThemeReader.ReadThemeSync(reader);

                this._registry.SetTheme(customTheme);

                this._logger.LogDebug("Load custom theme '{ThemeName}'.", customTheme.GetName());
            }
            else
            {
                this._logger.LogWarning("Custom theme '{ThemePath}' not found. Set default.", themePath);
            }

            return this._registry.GetTheme();
        }
    }
}
