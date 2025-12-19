using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Portfolio.Services.Models;

namespace Portfolio.Services.Interfaces
{
    public interface IPortfolioService
    {
        // מחזיר את רשימת הפרויקטים האישיים
        Task<IEnumerable<RepositoryDto>> GetPortfolioAsync();

        // מחזיר תוצאות חיפוש לפי פרמטרים שונים
        Task<IEnumerable<RepositoryDto>> SearchRepositoriesAsync(string repoName, string language, string user);
    }
}
