using PhilippWebsite.Shared.Api;
using PhilippWebsite.Shared.SolutionState;

using System.Net.Http.Json;


namespace PhilippWebsite.Client.Clients.SolutionState
{
    public class SolutionStateClient : ISolutionStateClient
    {
        private const string GetStateUrl = ApiRoutes.SolutionState;

        private readonly ILogger<SolutionStateClient> _logger;

        private readonly HttpClient _httpClient;


        public SolutionStateClient(ILogger<SolutionStateClient> logger, HttpClient httpClient)
        {
            this._logger = logger;

            this._httpClient = httpClient;
        }


        public async Task<SolutionStateModel?> GetStateAsync()
        {
            string url = GetStateUrl;

            try
            {
                var response = await this._httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    this._logger.LogInformation("Success loading Solution State '{Url}'.", url);

                    return await response.Content.ReadFromJsonAsync<SolutionStateModel>();
                }

                this._logger.LogWarning("Error '{StatusCode}' loading Solution State '{Url}'.", response.StatusCode, url);
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error loading Solution State '{Url}'.", url);
            }

            return null;
        }
    }
}
