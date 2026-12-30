using PhilippWebsite.Client.Features.Output.Logger;


namespace PhilippWebsite.Client.Features.Output
{
    public class OutputStateService : IDisposable
    {
        public event Action? OnStateChanged;

        private readonly OutputLogStore _logStore;

        public static readonly LogLevel[] _availableLogLevels = Enum.GetValues<LogLevel>().Where(l => l < LogLevel.None).ToArray();
        public IReadOnlyList<LogLevel> AvailableLogLevels => _availableLogLevels;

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

        public void ClearLogs()
        {
            this._logStore.ClearLogs();

            this.RefreshLogs();
        }


        private void HandleLogAdded(LogLevel logLevel)
        {
            if (logLevel < this.CurrentLogLevel) return;

            this.RefreshLogs();
        }

        private void RefreshLogs()
        {
            this.Logs = this._logStore.GetLogsFromLevel(this.CurrentLogLevel).Reverse().ToList();

            this.OnStateChanged?.Invoke();
        }


        public void Dispose()
        {
            this._logStore.OnLogAdded -= this.HandleLogAdded;
        }
    }
}
