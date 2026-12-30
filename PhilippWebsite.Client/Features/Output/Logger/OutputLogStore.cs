
namespace PhilippWebsite.Client.Features.Output.Logger
{
    public class OutputLogStore
    {
        private const int LOGS_LIMIT = 50;

        public event Action<LogLevel>? OnLogAdded;

        private readonly Dictionary<LogLevel, Queue<LogEntry>> _logEntries;


        public OutputLogStore()
        {
            this._logEntries = new Dictionary<LogLevel, Queue<LogEntry>>()
            {
                { LogLevel.Trace, [] },
                { LogLevel.Debug, [] },
                { LogLevel.Information, [] },
                { LogLevel.Warning, [] },
                { LogLevel.Error, [] },
                { LogLevel.Critical, [] }
            };
        }


        public IReadOnlyList<LogEntry> GetAllLogs() => this.GetLogsFromLevel(LogLevel.Trace);
        public IReadOnlyList<LogEntry> GetLogsByLevel(LogLevel level)
        {
            if (level == LogLevel.None) return [];

            if (this._logEntries.TryGetValue(level, out Queue<LogEntry>? logEntries))
            {
                return logEntries.ToList();
            }

            return [];
        }

        public IReadOnlyList<LogEntry> GetLogsFromLevel(LogLevel level)
        {
            if (level == LogLevel.None) return [];

            return this._logEntries.Where(l => l.Key >= level).SelectMany(l => l.Value).OrderBy(l => l.Timestamp).TakeLast(LOGS_LIMIT).ToList();
        }


        public void AddLog(LogLevel level, string name, string message)
        {
            if (level == LogLevel.None) return;

            if (this._logEntries.TryGetValue(level, out Queue<LogEntry>? logEntries))
            {
                LogEntry logEntry = new LogEntry()
                {
                    Timestamp = DateTime.UtcNow,

                    Level = level,

                    Name = name,
                    Message = message
                };

                logEntries.Enqueue(logEntry);

                while (this._logEntries.Count > LOGS_LIMIT)
                {
                    logEntries.Dequeue();
                }

                this.OnLogAdded?.Invoke(level);
            }
        }


        public void ClearLogs()
        {
            foreach (KeyValuePair<LogLevel, Queue<LogEntry>> entry in this._logEntries)
            {
                entry.Value.Clear();
            }
        }
    }
}