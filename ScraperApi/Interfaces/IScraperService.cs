using ScraperApi.Models;

namespace ScraperApi.Interfaces;

public interface IScraperService
{
    Task<List<GameListing>> ScrapePageAsync(int page);
}
