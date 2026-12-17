using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Features.SolutionState.Tree
{
    public interface ISolutionTreeService
    {
        public Task<SolutionTreeItem> GetTreeAsync();
    }
}
