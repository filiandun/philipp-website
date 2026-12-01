
namespace PhilippWebsite.Client.Services.SolutionState
{
    public interface ISolutionStateService
    {
        public Task InitializeAsync();

        public Task OpenHomeAsync();
        public Task ResetStateAsync();
    }
}