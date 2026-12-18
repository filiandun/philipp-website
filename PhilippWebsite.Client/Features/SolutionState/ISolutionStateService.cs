
namespace PhilippWebsite.Client.Features.SolutionState
{
    public interface ISolutionStateService
    {
        public Task InitializeAsync();

        public Task OpenHomeAsync();
        public Task ResetStateAsync();
    }
}