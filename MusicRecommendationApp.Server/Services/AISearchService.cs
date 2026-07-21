using System.ComponentModel;

public class AISearchService : IAISearchService
{
    private readonly IMusicDatabase _musicDatabase;
    private readonly IScopedEmbeddingCache _embeddingCache;

    public AISearchService(IMusicDatabase musicDatabase, IScopedEmbeddingCache embeddingCache)
    {
        _musicDatabase = musicDatabase;
        _embeddingCache = embeddingCache;
    }
    
    [Description("Searches the database based on the semantic meaning of the full release data, including description, reviews and tags.")]
    public async Task<IReadOnlyList<Release>> SearchByFullDescriptionAsync(
        [Description("The search term or phrase to query with.")] string query, 
        [Description("The maximum number of matches to retrieve. " +
                 "Default is 5. Minimum is 1, Maximum is 15. " +
                 "Only request more than 5 if the user explicitly asks for a larger list.")] int limit, 
        CancellationToken cancellationToken = default)
    {
        return await SearchByEmbeddingAsync(
            query,
            limit,
            _musicDatabase.SearchByFullReleaseEmbeddingAsync,
            cancellationToken);
    }

    [Description("Searches the database by focusing on review semantics.")]
    public async Task<IReadOnlyList<Release>> SearchByReviewsAsync(
        [Description("The search term or phrase that might appear in reviews.")] string query,
        [Description("The maximum number of matches to retrieve. " +
                 "Default is 5. Minimum is 1, Maximum is 15. " +
                 "Only request more than 5 if the user explicitly asks for a larger list.")] int limit,
        CancellationToken cancellationToken = default)
    {
        return await SearchByEmbeddingAsync(
            query,
            limit,
            _musicDatabase.SearchByReviewsEmbeddingAsync,
            cancellationToken);
    }

    [Description("Searches the database by focusing on tag-related semantics such as genres, moods, themes, and descriptors.")]
    public async Task<IReadOnlyList<Release>> SearchByTagsAsync(
        [Description("The search term or phrase (e.g. genre, mood, theme) that may appear in tags.")] string query,
        [Description("The maximum number of matches to retrieve. " +
                 "Default is 5. Minimum is 1, Maximum is 15. " +
                 "Only request more than 5 if the user explicitly asks for a larger list.")] int limit,
        CancellationToken cancellationToken = default)
    {
        return await SearchByEmbeddingAsync(
            query,
            limit,
            _musicDatabase.SearchByTagsEmbeddingAsync,
            cancellationToken);
    }

    private async Task<IReadOnlyList<Release>> SearchByEmbeddingAsync(
        string query,
        int limit,
        Func<IReadOnlyList<float>, int, CancellationToken, Task<IReadOnlyList<Release>>> searchMethod,
        CancellationToken cancellationToken)
    {
        int safeLimit = Math.Clamp(limit, 1, 15);
        float[] queryEmbedding = await _embeddingCache.GetOrCreateEmbeddingAsync(query, cancellationToken);

        return await searchMethod(queryEmbedding.ToList(), safeLimit, cancellationToken);
    }
}
