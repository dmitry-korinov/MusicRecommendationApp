public class ReleaseReview
{
    public Guid Id { get; set; }

    public Guid ReleaseId { get; set; }

    public string Text { get; set; } = string.Empty;

    public Release Release { get; set; } = null!;
}
