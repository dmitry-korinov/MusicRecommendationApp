using System.Text.Json.Serialization;

public class ReleaseReview
{
    public Guid Id { get; set; }

    public Guid ReleaseId { get; set; }

    public string Text { get; set; } = string.Empty;

    [JsonIgnore]
    public Release Release { get; set; } = null!;
}
