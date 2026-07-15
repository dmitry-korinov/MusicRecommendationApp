using Microsoft.Extensions.Options;

public sealed class FoundryAgentOptionsValidator : IValidateOptions<FoundryAgentOptions>
{
    public ValidateOptionsResult Validate(string? name, FoundryAgentOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("FoundryAgent configuration is missing.");
        }

        List<string> failures = [];

        RequireNotEmpty(options.ProjectEndpoint, "FoundryAgent:ProjectEndpoint", failures);
        RequireNotEmpty(options.AgentName, "FoundryAgent:AgentName", failures);
        RequireNotEmpty(options.AgentVersion, "FoundryAgent:AgentVersion", failures);
        RequireNotEmpty(options.EmbeddingModelName, "FoundryAgent:EmbeddingModelName", failures);
        RequireNotEmpty(options.AzureOpenAiEndpoint, "FoundryAgent:AzureOpenAiEndpoint", failures);
        RequireNotEmpty(options.AzureOpenAiKey, "FoundryAgent:AzureOpenAiKey", failures);

        if (!string.IsNullOrWhiteSpace(options.ProjectEndpoint) && !Uri.TryCreate(options.ProjectEndpoint, UriKind.Absolute, out _))
        {
            failures.Add("FoundryAgent:ProjectEndpoint must be a valid absolute URI.");
        }

        if (!string.IsNullOrWhiteSpace(options.AzureOpenAiEndpoint) && !Uri.TryCreate(options.AzureOpenAiEndpoint, UriKind.Absolute, out _))
        {
            failures.Add("FoundryAgent:AzureOpenAiEndpoint must be a valid absolute URI.");
        }

        return failures.Count > 0 ? ValidateOptionsResult.Fail(failures) : ValidateOptionsResult.Success;
    }

    private static void RequireNotEmpty(string value, string key, List<string> failures)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            failures.Add($"{key} is not configured.");
        }
    }
}
