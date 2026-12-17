
namespace PhilippWebsite.Server.Features.EditorContent.Syntax
{
    public interface ISyntaxHighlighterService
    {
        public string[] GetHighlightedHtml(string fileContent, string filePath, CancellationToken cancellationToken);
    }
}