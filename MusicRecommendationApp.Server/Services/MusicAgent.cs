using System.Text;
using Azure;
using Azure.AI.Extensions.OpenAI;
using Azure.AI.OpenAI;
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.Identity;
using Microsoft.Extensions.VectorData;
using OpenAI.Responses;

public class MusicAgent : IMusicAgent
{
    private readonly string _agentName;
    private readonly string _agentVersion;
    private readonly string _projectEndpoint;
    
    private readonly IAISearchService _aiSearchService;

    public MusicAgent(IConfiguration configuration, IAISearchService aiSearchService)
    {   
        _aiSearchService = aiSearchService;
        _projectEndpoint = configuration["FoundryAgent:ProjectEndpoint"]
            ?? throw new InvalidOperationException("FoundryAgent:ProjectEndpoint is not configured.");
        _agentName = configuration["FoundryAgent:AgentName"]
            ?? throw new InvalidOperationException("FoundryAgent:AgentName is not configured.");
        _agentVersion = configuration["FoundryAgent:AgentVersion"]
            ?? throw new InvalidOperationException("FoundryAgent:AgentVersion is not configured.");
    }

    public async Task<MusicAgentReply> Ask(string userQuery, string conversationId)
    {
        DefaultAzureCredentialOptions credentialOptions = new()
        {
            // Skip checking for Azure VM Managed Identity locally to avoid local timeout.
            ExcludeManagedIdentityCredential = true
        };
        
        AIProjectClient projectClient = new(
            endpoint: new Uri(_projectEndpoint),
            tokenProvider: new DefaultAzureCredential(credentialOptions));
        
        ProjectOpenAIClient openAiClient = projectClient.ProjectOpenAIClient;
        ProjectConversation conversation;

        if (string.IsNullOrEmpty(conversationId))
        {
            conversation = await openAiClient.GetProjectConversationsClient().CreateProjectConversationAsync();
        }
        else
        {
            conversation = await openAiClient.GetProjectConversationsClient().GetProjectConversationAsync(conversationId);
        }
        var data = await _aiSearchService.IngestData();
        StringBuilder stringBuilder = new StringBuilder("Here are the most relevant music releases found in the database:").AppendLine();
        await foreach (VectorSearchResult<ReleaseVectorStoreRecord> searchResult in data.SearchAsync(userQuery, 10,
                        new VectorSearchOptions<ReleaseVectorStoreRecord>
                        {
                            IncludeVectors = false
                        }))
        {
            ReleaseVectorStoreRecord record = searchResult.Record;
            stringBuilder.AppendLine($"Record:");
            stringBuilder.AppendLine(record.ReleaseDescription);
        }
        stringBuilder.AppendLine("User query:").AppendLine(userQuery);

        AgentReference agentReference = new(name: _agentName, version: _agentVersion);
        ProjectResponsesClient responseClient = projectClient
            .ProjectOpenAIClient
            .GetProjectResponsesClientForAgent(agentReference, conversation.Id);

#pragma warning disable OPENAI001
        //ResponseResult response = responseClient.CreateResponse(userQuery);
        ResponseResult response = responseClient.CreateResponse(stringBuilder.ToString());
#pragma warning restore OPENAI001

        return new MusicAgentReply(response.GetOutputText(), conversation.Id);
    }
}