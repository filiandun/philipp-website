using System.Net.Http.Json;

using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Client.Clients.EditorContent
{
    public class EditorContentClient : IEditorContentClient
    {
        private readonly ILogger<EditorContentClient> _logger;

        private readonly HttpClient _httpClient;


        public EditorContentClient(ILogger<EditorContentClient> logger, HttpClient httpClient)
        {
            this._logger = logger;

            this._httpClient = httpClient;
        }


        public async Task<string[]?> GetContentAsync(string path, CancellationToken cancellationToken)
        {
            string url = ApiRoutes.EditorContent.GetUrl(path);

            try
            {
                var response = await this._httpClient.GetAsync(url, cancellationToken);

                if (response.IsSuccessStatusCode)
                {
                    this._logger.LogInformation("Success loading editor content '{Url}'.", url);

                    return await response.Content.ReadFromJsonAsync<string[]>(cancellationToken);
                }

                this._logger.LogWarning("Error '{StatusCode}' loading editor content '{Url}'.", response.StatusCode, url);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error loading editor content '{Url}'.", url);
            }

            return null;
        }
    }
}
