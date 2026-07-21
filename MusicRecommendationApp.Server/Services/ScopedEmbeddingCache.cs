using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Options;
using OpenAI.Embeddings;

public class ScopedEmbeddingCache : IScopedEmbeddingCache
{
    private readonly EmbeddingClient _embeddingClient;
    // Thread-safe dictionary to store generated vectors for the current request lifetime
    private readonly ConcurrentDictionary<string, float[]> _cache = new();

    public ScopedEmbeddingCache(IOptions<FoundryAgentOptions> options)
    {
        FoundryAgentOptions settings = options.Value;
        AzureOpenAIClient aiClient = new(
            new Uri(settings.AzureOpenAiEndpoint),
            new AzureKeyCredential(settings.AzureOpenAiKey));

        _embeddingClient = aiClient.GetEmbeddingClient(settings.EmbeddingModelName);
    }

    public async Task<float[]> GetOrCreateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        // If we already vectorized this specific text during this request, return it immediately
        if (_cache.TryGetValue(text, out var cachedVector))
        {
            return cachedVector;
        }

        // Otherwise, make the network call to Azure OpenAI
        OpenAIEmbedding embedding = await _embeddingClient.GenerateEmbeddingAsync(text, cancellationToken: cancellationToken);
        float[] vector = embedding.ToFloats().ToArray();

        // Save to cache
        _cache[text] = vector;
        return vector;
    }
}