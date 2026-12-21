
namespace PhilippWebsite.Server.Features.EditorContent.Syntax
{
    internal class SyntaxHighlighterConstants
    {
        public const string ThemeFileName = "theme_dark_vs.json";

        public const string LinkPattern = @"https?://[^\s<>""')]+";
        public const string MailtoPattern = @"mailto:[^\s<>""')]+";

        public const string LinkColor = "#4A9AD6";
        public const string DefaultColor = "#D4D4D4";

        public const string SpanTag = "<span style=\"color: {0}\">{1}</span>";
        public const string LinkTag = "<a class=\"vs-code-link\" href=\"{0}\" target=\"_blank\" rel=\"noopener noreferrer\" style=\"color: {1}\">{2}</a>";
        public const string MailtoTag = "<a class=\"vs-code-mailto\" href=\"{0}\" style=\"color: {1}\">{2}</a>";
    }
}
