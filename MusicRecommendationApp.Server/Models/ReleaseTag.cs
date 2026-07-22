using System.Text.Json.Serialization;

public class ReleaseTag
{
    public Guid Id { get; set; }

    public Guid ReleaseId { get; set; }

    public string Value { get; set; } = string.Empty;

    [JsonIgnore]
    public Release Release { get; set; } = null!;
}
