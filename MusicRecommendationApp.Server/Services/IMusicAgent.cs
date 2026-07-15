public interface IMusicAgent
{
    Task<MusicAgentReply> Ask(string userQuery, string conversationId);
}

public record MusicAgentReply(string Response, string ConversationId);