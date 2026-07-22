using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.Data.SqlTypes;

public class Release
{
    public Guid Id { get; set; }

    [JsonIgnore]
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> FullReleaseEmbedding { get; set; } = default!;

    [JsonIgnore]
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> ReleaseDescriptionEmbedding { get; set; } = default!;

    [JsonIgnore]
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> ReviewsEmbedding { get; set; } = default!;

    [JsonIgnore]
    [Column(TypeName = "vector(1536)")]
    public SqlVector<float> TagsEmbedding { get; set; } = default!;

    public string ArtistName { get; set; } = string.Empty;

    public string ReleaseName { get; set; } = string.Empty;

    public DateTime ReleaseDate { get; set; } = DateTime.MinValue;

    public string Description { get; set; } = string.Empty;

    public List<ReleaseReview> Reviews { get; set; } = new();

    public List<ReleaseTag> Tags { get; set; } = new();
}