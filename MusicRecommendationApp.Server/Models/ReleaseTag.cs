public class ReleaseTag
{
    public Guid Id { get; set; }

    public Guid ReleaseId { get; set; }

    public string Value { get; set; } = string.Empty;

    public Release Release { get; set; } = null!;
}
