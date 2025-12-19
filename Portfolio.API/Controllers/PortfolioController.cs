using Microsoft.AspNetCore.Mvc;
using Portfolio.Services.Interfaces;

namespace Portfolio.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // ה-Route יהיה /api/portfolio
    public class PortfolioController : ControllerBase
    {
        // ה-Controller מבקש רק את החוזה (IPortfolioService)
        private readonly IPortfolioService _portfolioService;

        // הזרקת התלות: ה-DI Container יספק לנו את ה-CachedPortfolioService!
        public PortfolioController(IPortfolioService portfolioService)
        {
            _portfolioService = portfolioService;
        }

        // GET /api/portfolio
        [HttpGet]
        public async Task<IActionResult> GetPortfolio()
        {
            var result = await _portfolioService.GetPortfolioAsync();
            return Ok(result);
        }

        // GET /api/portfolio/search?name=...&language=...&user=...
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name, [FromQuery] string language, [FromQuery] string user)
        {
            var result = await _portfolioService.SearchRepositoriesAsync(name, language, user);
            return Ok(result);
        }
    }
}