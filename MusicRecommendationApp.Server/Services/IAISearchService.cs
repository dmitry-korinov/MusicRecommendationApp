public interface IAISearchService
{
    Task<IReadOnlyList<Release>> SearchByFullDescriptionAsync(string query, int limit, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Release>> SearchByReviewsAsync(string query, int limit, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Release>> SearchByTagsAsync(string query, int limit, CancellationToken cancellationToken = default);
}