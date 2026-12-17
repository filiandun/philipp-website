
namespace PhilippWebsite.Server.Features.EditorContent
{
    public interface IEditorContentService
    {
        public Task<string[]> GetContentAsync(string filePath, CancellationToken cancellationToken);
    }
}