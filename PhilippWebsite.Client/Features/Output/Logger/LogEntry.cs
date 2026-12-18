
namespace PhilippWebsite.Client.Features.Output.Logger
{
    public record class LogEntry
    {
        public required DateTime Timestamp { get; init; }

        public required LogLevel Level { get; init; }

        public required string Name { get; init; }
        public required string Message { get; init; }


        public override string ToString() => $"[{this.Timestamp:yyyy-MM-dd HH:mm:ss}] [{this.Level}] [{this.Name}]: {this.Message}";
    }
}
