using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

using PhilippWebsite.Client.Clients.EditorContent;
using PhilippWebsite.Client.Clients.Profile;
using PhilippWebsite.Client.Clients.SolutionState;

using PhilippWebsite.Client.Features.Bars;
using PhilippWebsite.Client.Features.Bars.ActivityBar;
using PhilippWebsite.Client.Features.Bars.BottomBar;

using PhilippWebsite.Client.Features.EditorContent;

using PhilippWebsite.Client.Features.Output;
using PhilippWebsite.Client.Features.Output.Logger;

using PhilippWebsite.Client.Features.SolutionExplorer.Service;

using PhilippWebsite.Client.Features.SolutionState;

using PhilippWebsite.Client.Features.TabsBar;
using PhilippWebsite.Client.Features.TitleBar.Menu;
using PhilippWebsite.Client.Features.ToolBar;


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

            builder.Logging.AddOutputLogger();


            // api clients

            string apiBaseUrl = builder.Configuration["ApiBaseUrl"] ?? throw new InvalidOperationException("Missing configuration: 'ApiBaseUrl' is not set in appsettings.json.");

            builder.Services.AddHttpClient<ISolutionStateClient, SolutionStateClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

            builder.Services.AddHttpClient<IEditorContentClient, EditorContentClient>(client => client.BaseAddress = new Uri(apiBaseUrl));

            builder.Services.AddHttpClient<IProfileClient, ProfileClient>(client => client.BaseAddress = new Uri(apiBaseUrl));


            // services

            builder.Services.AddScoped<ISolutionStateService, SolutionStateService>();

            builder.Services.AddScoped<IBarStateService<ActivityBarSection>>(sp => new BarStateService<ActivityBarSection>(sp.GetRequiredService<ILogger<BarStateService<ActivityBarSection>>>(), ActivityBarSection.SolutionExplorer, true));
            builder.Services.AddScoped<IBarStateService<BottomBarSection>>(sp => new BarStateService<BottomBarSection>(sp.GetRequiredService<ILogger<BarStateService<BottomBarSection>>>()));

            builder.Services.AddScoped<BarCoordinatorService>();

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
