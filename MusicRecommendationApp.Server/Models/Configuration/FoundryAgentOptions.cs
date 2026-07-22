public sealed class FoundryAgentOptions
{
    public const string SectionName = "FoundryAgent";

    public string ProjectEndpoint { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string AgentVersion { get; set; } = string.Empty;
    public string ChatModelName { get; set; } = string.Empty;
    public string EmbeddingModelName { get; set; } = string.Empty;
    public string AzureOpenAiEndpoint { get; set; } = string.Empty;
    public string AzureOpenAiKey { get; set; } = string.Empty;
}
