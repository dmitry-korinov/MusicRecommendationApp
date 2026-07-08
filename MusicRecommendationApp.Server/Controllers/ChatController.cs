using Azure.Identity;
using Microsoft.AspNetCore.Mvc;
using OpenAI;
using OpenAI.Responses;
using System.ClientModel.Primitives;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly string _endpoint;
    private readonly string _deploymentName;

    public ChatController(IConfiguration configuration)
    {
        _endpoint = configuration["AzureOpenAI:Endpoint"]
            ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is not configured.");
        _deploymentName = configuration["AzureOpenAI:DeploymentName"] ?? "gpt-5-mini";
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] ChatRequest request)
    {
#pragma warning disable OPENAI001

        BearerTokenPolicy tokenPolicy = new(
            new DefaultAzureCredential(),
            "https://ai.azure.com/.default");

        ResponsesClient client = new(
            model: _deploymentName,
            authenticationPolicy: tokenPolicy,
            options: new OpenAIClientOptions()
            {
                Endpoint = new Uri(_endpoint),
            });
        CreateResponseOptions options = new()
        {
            InputItems =
            {
                ResponseItem.CreateUserMessageItem(request.Message),
            },
        };

        ResponseResult response = client.CreateResponse(options);

        return Ok(new { response = response.GetOutputText() ?? "No response." });
    }
}

public record ChatRequest(string Message);