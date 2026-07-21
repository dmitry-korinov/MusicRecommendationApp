public interface IMusicDatabase
{
    Task EnsureSeededAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Release>> SearchByFullReleaseEmbeddingAsync(
        IReadOnlyList<float> queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Release>> SearchByReviewsEmbeddingAsync(
        IReadOnlyList<float> queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Release>> SearchByTagsEmbeddingAsync(
        IReadOnlyList<float> queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default);
}