using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Connectors.InMemory;
using OpenAI.Embeddings;

public class AISearchService : IAISearchService
{
    private readonly string _embeddingModelName;
    private readonly string _azureOpenAiEndpoint;
    private readonly string _azureOpenAiKey;

    public AISearchService(IConfiguration configuration)
    {
        _embeddingModelName = configuration["FoundryAgent:EmbeddingModelName"]
            ?? throw new InvalidOperationException("FoundryAgent:EmbeddingModelName is not configured.");
        _azureOpenAiEndpoint = configuration["FoundryAgent:AzureOpenAiEndpoint"]
            ?? throw new InvalidOperationException("FoundryAgent:AzureOpenAiEndpoint is not configured.");
        _azureOpenAiKey = configuration["FoundryAgent:AzureOpenAiKey"]
            ?? throw new InvalidOperationException("FoundryAgent:AzureOpenAiKey is not configured.");
    }
    
    public async Task<InMemoryCollection<Guid, ReleaseVectorStoreRecord>> IngestData()
    {
        //return null;
        string jsonWithReleases = await File.ReadAllTextAsync("../db sample/music_db_sample.json");
        Release[] releaseDataForRag = JsonSerializer.Deserialize<Release[]>(jsonWithReleases)!;

        
        //ChatMessage question = new(ChatRole.User, "What is the 3 highest rated adventure movies (list their titles, plots and ratings)");

        //Secrets secrets = SecretsManager.GetSecrets();
        //AzureOpenAIClient client = new(new Uri(secrets.AzureOpenAiEndpoint), new ApiKeyCredential(secrets.AzureOpenAiKey));

        //ChatClientAgent agent = client
        //    .GetChatClient("gpt-4.1")
        //    .AsAIAgent(instructions: "You are an expert a set of made up movies given to you (aka don't consider movies from your world-knowledge)");

        //#region Let's give the model all data upfront

        //Utils.Green("Sample 1 - Preload all data");
        //List<ChatMessage> preloadEverythingChatMessages =
        //[
        //    new(ChatRole.Assistant, "Here are all the movies")
        //];
        //foreach (Movie movie in movieDataForRag)
        //{
        //    preloadEverythingChatMessages.Add(new ChatMessage(ChatRole.Assistant, movie.GetTitleAndDetails()));
        //}

        //preloadEverythingChatMessages.Add(question);

        //AgentResponse response1 = await agent.RunAsync(preloadEverythingChatMessages);
        //Console.WriteLine(response1);
        //response1.Usage.OutputAsInformation();

        //#endregion

        //Console.Clear();

        //#region That is too expensive!... Let's use RAG

        //Utils.Green("Sample 2 - Preload RAG Data");

        AzureOpenAIClient aiClient = new(
            new Uri(_azureOpenAiEndpoint),
            new AzureKeyCredential(_azureOpenAiKey));


        Microsoft.Extensions.AI.IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = aiClient
            .GetEmbeddingClient(_embeddingModelName)
            .AsIEmbeddingGenerator();
//        var embeddingClient = aiClient.GetEmbeddingClient(_embeddingModelName);
//        Microsoft.Extensions.AI.IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = new OpenAIEmbeddingGenerator(embeddingClient, null);

        Microsoft.SemanticKernel.Connectors.InMemory.InMemoryVectorStore vectorStore =
            new(new InMemoryVectorStoreOptions
            {
                EmbeddingGenerator = embeddingGenerator
            });

        //Microsoft.SemanticKernel.Connectors.AzureAISearch.AzureAISearchVectorStore vectorStoreFromAzureAiSearch = new AzureAISearchVectorStore(
        //    new SearchIndexClient(new Uri("azureAiSearchEndpoint"),
        //        new AzureKeyCredential("azureAiSearchKey")
        //    ));

        //Microsoft.SemanticKernel.Connectors.SqlServer.SqlServerVectorStore vectorStoreFromSqlServer2025 = new SqlServerVectorStore(
        //    "connectionString");

        //Microsoft.SemanticKernel.Connectors.CosmosNoSql.CosmosNoSqlVectorStore vectorStoreFromCosmosDb = new CosmosNoSqlVectorStore(
        //    "connectionString",
        //    "databaseName",
        //    new CosmosClientOptions
        //    {
        //        UseSystemTextJsonSerializerWithOptions = JsonSerializerOptions.Default,
        //    });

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
