public interface IScopedEmbeddingCache
{
    Task<float[]> GetOrCreateEmbeddingAsync(string text, CancellationToken cancellationToken = default);
}