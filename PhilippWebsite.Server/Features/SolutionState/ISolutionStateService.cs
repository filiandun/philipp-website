using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Features.SolutionState
{
    public interface ISolutionStateService
    {
        public Task<SolutionStateModel> GetStateAsync();
    }
}