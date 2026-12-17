using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Features.SolutionState.Tree.Providers
{
    public interface ITreeProvider
    {
        public Task<SolutionTreeItem> GetTreeAsync();
    }
}
