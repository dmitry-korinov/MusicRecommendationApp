using Azure.AI.Projects;
using Microsoft.SemanticKernel.Connectors.InMemory;

public interface IAISearchService
{
    Task<InMemoryCollection<Guid, ReleaseVectorStoreRecord>> IngestData();
}