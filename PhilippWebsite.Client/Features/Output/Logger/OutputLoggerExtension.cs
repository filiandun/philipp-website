using Microsoft.Extensions.DependencyInjection.Extensions;


namespace PhilippWebsite.Client.Features.Output.Logger
{
    public static class OutputLoggerExtension
    {
        public static ILoggingBuilder AddOutputLogger(this ILoggingBuilder builder)
        {
            builder.Services.TryAddEnumerable(ServiceDescriptor.Singleton<ILoggerProvider, OutputLoggerProvider>());

            return builder;
        }
    }
}
