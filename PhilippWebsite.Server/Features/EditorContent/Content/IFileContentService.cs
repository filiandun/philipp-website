
namespace PhilippWebsite.Server.Features.EditorContent.Content
{
    public interface IFileContentService
    {
        public Task<string> GetContentAsync(string path, CancellationToken cancellationToken);
    }
}
