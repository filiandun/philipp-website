using Microsoft.EntityFrameworkCore;

using PhilippWebsite.Server.Common.Options;

using PhilippWebsite.Server.Features.EditorContent;
using PhilippWebsite.Server.Features.EditorContent.Content;
using PhilippWebsite.Server.Features.EditorContent.Content.Source;
using PhilippWebsite.Server.Features.EditorContent.Syntax;

using PhilippWebsite.Server.Features.GitHubWebhooks;

using PhilippWebsite.Server.Features.Profile;

using PhilippWebsite.Server.Features.RepositorySync;
using PhilippWebsite.Server.Features.RepositorySync.Content;
using PhilippWebsite.Server.Features.RepositorySync.Tree;
using PhilippWebsite.Server.Features.RepositorySync.Worker;

using PhilippWebsite.Server.Features.SolutionState;
using PhilippWebsite.Server.Features.SolutionState.Tree;
using PhilippWebsite.Server.Features.SolutionState.Tree.Providers;

using PhilippWebsite.Server.Infrastructure;
using PhilippWebsite.Server.Infrastructure.Caching;
using PhilippWebsite.Server.Infrastructure.GitHub;
using PhilippWebsite.Server.Infrastructure.Storage;
using PhilippWebsite.Server.Infrastructure.SyncQueue;


namespace PhilippWebsite.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            builder.Services.AddMemoryCache();


            // CORS

            var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowLocalFront", policy =>
                {
                    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
                });
            });


            // Database

            builder.Services.AddDbContext<RepositoryDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DatabaseConnection") ?? throw new InvalidOperationException("Connection string 'DatabaseConnection' not found")));

            builder.Services.AddScoped<RepositoryStorage>();

            builder.Services.AddScoped<IRepositoryReader>(provider => provider.GetRequiredService<RepositoryStorage>());
            builder.Services.AddScoped<IRepositoryWriter>(provider => provider.GetRequiredService<RepositoryStorage>());


            // Options

            builder.Services.AddOptions<GitHubSyncOptions>().Bind(builder.Configuration.GetSection("GitHubSync")).ValidateDataAnnotations().ValidateOnStart();

            builder.Services.AddOptions<LocalContentOptions>().Bind(builder.Configuration.GetSection("LocalContent")).ValidateDataAnnotations().ValidateOnStart();
            builder.Services.AddOptions<RepositoryContentOptions>().Bind(builder.Configuration.GetSection("RepositoryContent")).ValidateDataAnnotations().ValidateOnStart();

            builder.Services.AddOptions<SolutionStateOptions>().Bind(builder.Configuration.GetSection("SolutionState")).ValidateDataAnnotations().ValidateOnStart();

            builder.Services.AddOptions<PublicProfileOptions>().Bind(builder.Configuration.GetSection("PublicProfile")).ValidateDataAnnotations().ValidateOnStart();


            // Services

            // state

            builder.Services.AddScoped<ISolutionStateService, SolutionStateService>();

            // sync

            builder.Services.AddHttpClient<IGitHubTreeProvider, GitHubTreeProvider>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(GitHubSyncRoutes.BaseUrl);
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PhilippWebsite");
            });

            builder.Services.AddHttpClient<IGitHubContentProvider, GitHubContentProvider>(httpClient =>
            {
                httpClient.BaseAddress = new Uri(GitHubContentRules.BaseUrl);
                httpClient.DefaultRequestHeaders.Add("User-Agent", "PhilippWebsite");
            });

            builder.Services.AddScoped<IGitHubSyncService, GitHubSyncService>();

            builder.Services.AddSingleton<RepositorySyncCoordinator>();

            builder.Services.AddSingleton<IRepositorySyncReader>(provider => provider.GetRequiredService<RepositorySyncCoordinator>());
            builder.Services.AddSingleton<IRepositorySyncWriter>(provider => provider.GetRequiredService<RepositorySyncCoordinator>());

            builder.Services.AddHostedService<RepositorySyncWorker>();
            builder.Services.AddHostedService<StartupRepositorySyncWorker>();

            builder.Services.AddScoped<IContentCacheService, ContentCacheService>();

            builder.Services.AddScoped<IGitHubWebhookService, GitHubWebhookService>();

            // tree

            builder.Services.AddScoped<ITreeProvider, LocalTreeProvider>();
            builder.Services.AddScoped<ITreeProvider, RepositoryTreeProvider>();

            builder.Services.AddScoped<ISolutionTreeService, SolutionTreeService>();

            // file content

            builder.Services.AddScoped<IFileSource, LocalFileSource>();
            builder.Services.AddScoped<IFileSource, RepositoryFileSource>();

            builder.Services.AddScoped<IFileContentService, FileContentService>();

            builder.Services.AddSingleton<ISyntaxHighlighterService, SyntaxHighlighterService>();

            builder.Services.AddScoped<IEditorContentService, EditorContentService>();

            // public profile

            builder.Services.AddScoped<IProfileService, ProfileService>();

            // exceptions
            
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();


            var app = builder.Build();

            // Db auto migration

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<RepositoryDbContext>();

                context.Database.Migrate();
            }


            // Configure the HTTP request pipeline.

            // CORS

            app.UseCors("AllowLocalFront");

            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseHttpsRedirection();
            }

            app.MapControllers();

            app.Run();
        }
    }
}
