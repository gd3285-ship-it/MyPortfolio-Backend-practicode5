using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit; // חובה עבור ה-GitHubClient
using Portfolio.Services.Configuration;
using Portfolio.Services.Decorators;
using Portfolio.Services.Implementation;
using Portfolio.Services.Interfaces;
var builder = WebApplication.CreateBuilder(args);

// --- 1. רישום שירותים (Dependency Injection) ---

// 1.1 קונפיגורציה: קורא את ה-Token וה-UserName מתוך secrets.json
builder.Services.Configure<GithubSettings>(builder.Configuration.GetSection("GithubSettings"));

// 1.2 שירותי Cache: מוסיף את שירות ה-In-Memory Caching של .NET
builder.Services.AddMemoryCache();

// 1.3 רישום ה-GitHubClient של Octokit כ-Singleton (יחיד):
builder.Services.AddSingleton<IGitHubClient>(provider =>
{
    var settings = provider.GetRequiredService<IOptions<GithubSettings>>().Value;

    // שינוי קריטי: כעת, ProductHeaderValue מתייחס אוטומטית לגרסה של Octokit
    var client = new GitHubClient(new ProductHeaderValue(settings.UserName))
    {
        Credentials = new Credentials(settings.Token)
    };
    return client;
});
// 1.4 רישום ה-Decorator Pattern 

// א. רושמים את המימוש האמיתי (ה-Inner Service)
builder.Services.AddScoped<PortfolioService>();

// ב. רושמים את הממשק IPortfolioService ומספקים לו את ה-Decorator
// זהו ה-Smart Caching Decorator:
builder.Services.AddScoped<IPortfolioService>(provider =>
    new CachedPortfolioService(
        // מזריק את ה-PortfolioService האמיתי
        provider.GetRequiredService<PortfolioService>(),
        // מזריק את ה-IMemoryCache
        provider.GetRequiredService<IMemoryCache>(),
        // מזריק את ה-Options (להגדרות)
        provider.GetRequiredService<IOptions<GithubSettings>>(),
        // מזריק את ה-GitHubClient
        provider.GetRequiredService<IGitHubClient>()
    ));


// --- 2. שירותי בקרים ו-Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// --- 3. בניית היישום והגדרת Middleware ---
var app = builder.Build();

// 3.1 הגדרת Swagger UI (פעיל רק בסביבת פיתוח)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Portfolio API V1");

        // התיקון ל-404: מאפשר גישה לדף הבית של Swagger בנתיב הבסיס
        c.RoutePrefix = string.Empty;
    });
}

// 3.2 הפעלת HTTPS Redirection, Authorization ו-Routing
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// --- 4. הרצת היישום ---
app.Run();