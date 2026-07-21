using System.Text;
using Azure;
using Azure.AI.Extensions.OpenAI;
using Azure.AI.OpenAI;
using Azure.AI.Projects;
using Azure.AI.Projects.Agents;
using Azure.Identity;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.AI;
using OpenAI.Responses;

public class MusicAgent : IMusicAgent
{
    private readonly string _agentName;
    private readonly string _agentVersion;
    private readonly string _projectEndpoint;
    
    private readonly IAISearchService _aiSearchService;

    public MusicAgent(IOptions<FoundryAgentOptions> options, IAISearchService aiSearchService)
    {   
        FoundryAgentOptions settings = options.Value;
        _aiSearchService = aiSearchService;
        _projectEndpoint = settings.ProjectEndpoint;
        _agentName = settings.AgentName;
        _agentVersion = settings.AgentVersion;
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
        //IReadOnlyList<Release> searchResults = await _aiSearchService.SearchByFullDescriptionAsync(userQuery, 10);
        //string prompt = BuildPromptFromSearchResults(searchResults, userQuery);

        AgentReference agentReference = new(name: _agentName, version: _agentVersion);
        
        
        ProjectResponsesClient responseClient = projectClient
            .ProjectOpenAIClient
            .GetProjectResponsesClientForAgent(agentReference, conversation.Id);

#pragma warning disable OPENAI001
        ResponseResult response = responseClient.CreateResponse(userQuery);
#pragma warning restore OPENAI001

        return new MusicAgentReply(response.GetOutputText(), conversation.Id);
    }

    private static string BuildPromptFromSearchResults(IReadOnlyList<Release> searchResults, string userQuery)
    {
        StringBuilder stringBuilder = new StringBuilder("Here are the most relevant music releases found in the database:").AppendLine();
        foreach (Release record in searchResults)
        {
            stringBuilder.AppendLine("Record:");
            stringBuilder.AppendLine(
                $"Artist: {record.ArtistName} - Release: {record.ReleaseName} - Date: {record.ReleaseDate} - Description: {record.Description}");
            stringBuilder.AppendLine("Reviews:");
            stringBuilder.AppendLine(string.Join(Environment.NewLine, record.Reviews.Select(review => review.Text)));
            stringBuilder.AppendLine("Tags:");
            stringBuilder.AppendLine(string.Join(Environment.NewLine, record.Tags.Select(tag => tag.Value)));
        }

        stringBuilder.AppendLine("User query:").AppendLine(userQuery);
        return stringBuilder.ToString();
    }
}