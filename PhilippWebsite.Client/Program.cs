using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

using PhilippWebsite.Client.Clients.EditorContent;
using PhilippWebsite.Client.Clients.Profile;
using PhilippWebsite.Client.Clients.SolutionState;

using PhilippWebsite.Client.Models.BarSections;

using PhilippWebsite.Client.Services;
using PhilippWebsite.Client.Services.EditorContent;
using PhilippWebsite.Client.Services.OutputLogger;
using PhilippWebsite.Client.Services.SolutionExplorer;
using PhilippWebsite.Client.Services.SolutionState;
using PhilippWebsite.Client.Services.TabsBarState;
using PhilippWebsite.Client.Services.WorkbenchState;


namespace PhilippWebsite.Client
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);

            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");


            // logging 

            builder.Services.AddSingleton<OutputLogStore>();

            builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

            builder.Logging.AddOutpurLogger();


            // api clients

            string apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? throw new InvalidOperationException("Missing configuration: 'ApiBaseUrl' is not set in appsettings.json.");

            builder.Services.AddHttpClient<ISolutionStateClient, SolutionStateClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

            builder.Services.AddHttpClient<IEditorContentClient, EditorContentClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

            builder.Services.AddHttpClient<IProfileClient, ProfileClient>(client => client.BaseAddress = new Uri(apiBaseUrl));


            // services

            builder.Services.AddScoped<ISolutionStateService, SolutionStateService>();

            builder.Services.AddScoped<IBarStateService<ActivityBarSection>>(sp => new BarStateService<ActivityBarSection>(sp.GetRequiredService<ILogger<BarStateService<ActivityBarSection>>>(), ActivityBarSection.SolutionExplorer, true));
            builder.Services.AddScoped<IBarStateService<BottomBarSection>>(sp => new BarStateService<BottomBarSection>(sp.GetRequiredService<ILogger<BarStateService<BottomBarSection>>>()));

            builder.Services.AddScoped<WorkbenchStateService>();

            builder.Services.AddScoped<TitleBarMenuService>();
            builder.Services.AddScoped<ToolBarService>();

            builder.Services.AddScoped<ISolutionExplorerService, SolutionExplorerService>();

            builder.Services.AddScoped<TabsBarStateService>();

            builder.Services.AddScoped<OutputStateService>();

            builder.Services.AddScoped<IEditorContentService, EditorContentService>();


            // init

            var host = builder.Build();

            await host.RunAsync();
        }
    }
}
