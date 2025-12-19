using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Options;
using Octokit;
using Portfolio.Services.Configuration;
using Portfolio.Services.Interfaces;
using Portfolio.Services.Models;

namespace Portfolio.Services.Implementation
{
    // המחלקה מממשת את החוזה (הממשק)
    public class PortfolioService : IPortfolioService
    {
        // אובייקט Octokit לביצוע קריאות לגיטהאב
        private readonly GitHubClient _client;
        private readonly GithubSettings _settings;

        // הזרקת ההגדרות (Token ושם משתמש) באמצעות Options Pattern
        public PortfolioService(IOptions<GithubSettings> options)
        {
            _settings = options.Value;

            // יצירת הקליינט של Octokit והגדרת ההרשאות (Token)
            _client = new GitHubClient(new ProductHeaderValue("MyPortfolioApp"));
            _client.Credentials = new Credentials(_settings.Token);
        }

        public async Task<IEnumerable<RepositoryDto>> GetPortfolioAsync()
        {
            // שליפת כל ה-Repositories של המשתמש שהוגדר
            var repos = await _client.Repository.GetAllForUser(_settings.UserName);
            var result = new List<RepositoryDto>();

            foreach (var repo in repos)
            {
                // קריאה נוספת לשליפת שפות הפיתוח (נדרשת קריאת API נפרדת)
                var languages = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);

                // שליפת Pull Requests כדי לקבל נתון על פעילות
                var prRequest = new PullRequestRequest { State = ItemStateFilter.All };
                var prs = await _client.PullRequest.GetAllForRepository(repo.Owner.Login, repo.Name, prRequest);

                result.Add(new RepositoryDto
                {
                    Name = repo.Name,
                    Url = repo.HtmlUrl,
                    Stars = repo.StargazersCount,
                    LastCommit = repo.PushedAt,
                    Languages = languages.Select(l => l.Name).ToList(),
                    PullRequestsCount = prs.Count
                });
            }

            return result;
        }

        public async Task<IEnumerable<RepositoryDto>> SearchRepositoriesAsync(string repoName, string language, string user)
        {
            // בניית בקשת חיפוש מורכבת
            var request = new SearchRepositoriesRequest(repoName)
            {
                User = user,
                // המרת מחרוזת השפה ל-Enum של Octokit (אם קיימת)
                Language = !string.IsNullOrEmpty(language) ? (Language?)Enum.Parse(typeof(Language), language, true) : null
            };

            var searchResult = await _client.Search.SearchRepo(request);

            return searchResult.Items.Select(repo => new RepositoryDto
            {
                Name = repo.Name,
                Url = repo.HtmlUrl,
                Stars = repo.StargazersCount,
                LastCommit = repo.PushedAt,
                // לחיפוש, נסתפק בשפה הראשית כדי לחסוך קריאות API נוספות
                Languages = new List<string> { repo.Language }
            });
        }
    }
}