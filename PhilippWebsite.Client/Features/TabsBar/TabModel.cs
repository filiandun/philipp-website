
namespace PhilippWebsite.Client.Features.TabsBar
{
    public class TabModel : IEquatable<TabModel>
    {
        private static readonly StringComparer _stringComparer = StringComparer.OrdinalIgnoreCase;

        public required string Name { get; init; }
        public required string Path { get; init; }

        public static bool operator ==(TabModel? left, TabModel? right) => EqualityComparer<TabModel>.Default.Equals(left, right);
        public static bool operator !=(TabModel? left, TabModel? right) => !(left == right);

        public bool Equals(TabModel? tabModel)
        {
            if (ReferenceEquals(this, tabModel)) return true;

            return tabModel is not null && _stringComparer.Equals(this.Path, tabModel.Path);
        }

        public override bool Equals(object? obj) => obj is TabModel tabModel && this.Equals(tabModel);

        public override int GetHashCode() => _stringComparer.GetHashCode(this.Path);

        public override string ToString() => this.Name;
    }
}