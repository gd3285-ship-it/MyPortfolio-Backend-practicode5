using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfolio.Services.Models
{
    public class RepositoryDto
    {
        public string? Name { get; set; } // עודכן ל-Nullable
        public string? Url { get; set; }  // עודכן ל-Nullable
        public List<string> Languages { get; set; } = new List<string>();
        public DateTimeOffset? LastCommit { get; set; }
        public int Stars { get; set; }
        public int PullRequestsCount { get; set; }
    }
}