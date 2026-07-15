using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI.Embeddings;

public class AISearchService : IAISearchService
{
    private readonly string _embeddingModelName;
    private readonly string _azureOpenAiEndpoint;
    private readonly string _azureOpenAiKey;

    public AISearchService(IOptions<FoundryAgentOptions> options)
    {
        FoundryAgentOptions settings = options.Value;
        _embeddingModelName = settings.EmbeddingModelName;
        _azureOpenAiEndpoint = settings.AzureOpenAiEndpoint;
        _azureOpenAiKey = settings.AzureOpenAiKey;
    }
    
    public async Task<InMemoryCollection<Guid, ReleaseVectorStoreRecord>> IngestData()
    {
        string jsonWithReleases = await File.ReadAllTextAsync("../db sample/music_db_sample.json");
        Release[] releaseDataForRag = JsonSerializer.Deserialize<Release[]>(jsonWithReleases)!;

        AzureOpenAIClient aiClient = new(
            new Uri(_azureOpenAiEndpoint),
            new AzureKeyCredential(_azureOpenAiKey));


        Microsoft.Extensions.AI.IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = aiClient
            .GetEmbeddingClient(_embeddingModelName)
            .AsIEmbeddingGenerator();

        Microsoft.SemanticKernel.Connectors.InMemory.InMemoryVectorStore vectorStore =
            new(new InMemoryVectorStoreOptions
            {
                EmbeddingGenerator = embeddingGenerator
            });

        InMemoryCollection<Guid, ReleaseVectorStoreRecord> collection = vectorStore.GetCollection<Guid, ReleaseVectorStoreRecord>("releases");
        await collection.EnsureCollectionExistsAsync();
        
        foreach (Release r in releaseDataForRag)
        {
        
            await collection.UpsertAsync(new ReleaseVectorStoreRecord
            {
                Id = Guid.NewGuid(),
                ArtistName = r.ArtistName,
                ReleaseName = r.ReleaseName,
                ReleaseDate = r.ReleaseDate,
                Description = r.Description,
                Reviews = r.Reviews,
                Tags = r.Tags
            });
        }
        return collection;
    }    
}
