
namespace PhilippWebsite.Client.Features.Output.Logger
{
    public class OutputLogger : ILogger
    {
        private readonly string _name;

        private readonly OutputLogStore _outputLogStore;


        public OutputLogger(OutputLogStore outputLogStore, string name)
        {
            this._outputLogStore = outputLogStore;

            this._name = name;
        }


        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;


        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            if (!this.IsEnabled(logLevel)) return;

            string message = formatter(state, exception);

            this._outputLogStore.AddLog(logLevel, this._name, message);
        }
    }
}
