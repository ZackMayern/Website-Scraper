using ScraperApi.Models;

namespace ScraperApi.Interfaces;

public interface IGameRepository
{
    Task EnsureIndexesAsync(CancellationToken cancellationToken = default);
    Task UpsertAsync(GameListing listing);
    Task<(IReadOnlyList<GameListing> Items, long Total)> GetPagedAsync(
        int page,
        int pageSize,
        string? genre,
        decimal? maxPrice);
    Task<GameListing?> GetBySourceIdAsync(int sourceId);
}
