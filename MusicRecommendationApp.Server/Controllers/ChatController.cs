using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IMusicAgent _musicAgent;

    public ChatController(IMusicAgent musicAgent)
    {
        _musicAgent = musicAgent ?? throw new ArgumentNullException(nameof(musicAgent));
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask([FromBody] ChatRequest request)
    {
        string azureConversationId = HttpContext.Session.GetString("AzureConversationId") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { error = "Message cannot be empty." });
        }

        MusicAgentReply reply = await _musicAgent.Ask(request.Message, azureConversationId);
        HttpContext.Session.SetString("AzureConversationId", reply.ConversationId);

        return Ok(new { response = reply.Response });
        
    }

}
public record ChatRequest(string Message);