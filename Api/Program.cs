using Api;
using Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddMemoryCache();

builder.Services.AddOptions<GitHubOptions>()
    .Bind(builder.Configuration.GetSection("GitHub"))
    .Validate(options => !string.IsNullOrWhiteSpace(options.Username)
                         && !string.IsNullOrWhiteSpace(options.Token),
        "Set GitHub:Username and GitHub:Token in the API project's configuration.")
    .ValidateOnStart();

builder.Services.AddSingleton<IGitHubService, GitHubService>();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.MapControllers();
app.Run();
