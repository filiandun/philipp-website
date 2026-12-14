namespace PhilippWebsite.Server.Services.EditorContent
{
    public interface IEditorContentService
    {
        public Task<string[]> GetContentAsync(string filePath, CancellationToken cancellationToken);
    }
}