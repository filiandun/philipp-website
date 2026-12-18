using PhilippWebsite.Client.Features.Output.Logger;


namespace PhilippWebsite.Client.Features.Output
{
    public class OutputStateService : IDisposable
    {
        public event Action? OnLogAdded;

        private readonly OutputLogStore _logStore;

        public LogLevel[] AvailableLogLevels => Enum.GetValues<LogLevel>().Where(l => l < LogLevel.None).ToArray();

        public LogLevel CurrentLogLevel { get; private set; }
        public IReadOnlyList<LogEntry> Logs { get; private set; }


        public OutputStateService(OutputLogStore logStore)
        {
            this._logStore = logStore;
            this._logStore.OnLogAdded += this.HandleLogAdded;

            this.CurrentLogLevel = LogLevel.Information;
            this.Logs = [];

            this.RefreshLogs();
        }


        public void SetLogLevel(LogLevel level)
        {
            if (level == LogLevel.None) return;

            this.CurrentLogLevel = level;

            this.RefreshLogs();
        }


        private void HandleLogAdded(LogLevel logLevel)
        {
            if (logLevel < this.CurrentLogLevel) return;

            this.RefreshLogs();

            this.OnLogAdded?.Invoke();
        }

        private void RefreshLogs()
        {
            this.Logs = this._logStore.GetLogsFromLevel(this.CurrentLogLevel).Reverse().ToList();
        }


        public void Dispose()
        {
            this._logStore.OnLogAdded -= this.HandleLogAdded;
        }
    }
}
