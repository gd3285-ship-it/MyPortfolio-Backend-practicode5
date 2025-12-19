using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory; // ודאי שיש רק אחד כזה
using Microsoft.Extensions.Options;
using Octokit;
using Portfolio.Services.Configuration;
using Portfolio.Services.Interfaces;
using Portfolio.Services.Models;
namespace Portfolio.Services.Decorators
{
    // המחלקה הזו מממשת את IPortfolioService ועוטפת את השירות האמיתי
    public class CachedPortfolioService : IPortfolioService
    {
        private readonly IPortfolioService _innerService;
        private readonly IMemoryCache _cache;
        // שינוי 1: שימוש בממשק IGitHubClient (שהוגדר ב-Program.cs)
        private readonly IGitHubClient _client;
        private readonly GithubSettings _settings;

        private const string PortfolioCacheKey = "PortfolioData";
        private const string LastEventIdCacheKey = "LastGithubEventId";

        // שינוי 2: הוספת IGitHubClient לבנאי
        public CachedPortfolioService(
            IPortfolioService innerService,
            IMemoryCache cache,
            IOptions<GithubSettings> options,
            IGitHubClient client) // <--- הוספת התלות מ-DI
        {
            _innerService = innerService;
            _cache = cache;
            _settings = options.Value;

            // שינוי 3: שמירת הקליינט שהוזרק (במקום ליצור אחד חדש)
            _client = client;
        }

        public async Task<IEnumerable<RepositoryDto>> GetPortfolioAsync()
        {
            // 1. בדיקת פעילות אחרונה מול GitHub (קריאה קלה)
            // נשתמש ב-_client שהוזרק
            var activities = await _client.Activity.Events.GetAllUserPerformed(_settings.UserName);
            string currentLatestEventId = activities.FirstOrDefault()?.Id ?? "0";

            // 2. שליפת ה-Event ID השמור מה-Cache
            _cache.TryGetValue(LastEventIdCacheKey, out string cachedEventId);

            // 3. לוגיקה חכמה: אם יש Cache וה-Event ID לא השתנה -> נחזיר מה-Cache
            if (_cache.TryGetValue(PortfolioCacheKey, out IEnumerable<RepositoryDto> cachedPortfolio) &&
                cachedEventId == currentLatestEventId)
            {
                return cachedPortfolio;
            }

            // 4. אם הגענו לכאן: Cache לא קיים, או שיש פעילות חדשה. 
            // נבצע קריאה לשירות הפנימי (הכבד) כדי לקבל מידע טרי
            var freshPortfolio = await _innerService.GetPortfolioAsync();

            // 5. שמירת המידע החדש ועדכון ה-Event ID ב-Cache
            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // זמן תפוגה מקסימלי

            _cache.Set(PortfolioCacheKey, freshPortfolio, cacheOptions);
            _cache.Set(LastEventIdCacheKey, currentLatestEventId, cacheOptions);

            return freshPortfolio;
        }

        // חיפוש לא נשמר ב-Cache באותה צורה, לכן נעביר ישר לשירות המקורי
        public Task<IEnumerable<RepositoryDto>> SearchRepositoriesAsync(string repoName, string language, string user)
        {
            return _innerService.SearchRepositoriesAsync(repoName, language, user);
        }
    }

     
}