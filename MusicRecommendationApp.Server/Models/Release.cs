using System.Text.Json.Serialization;

internal class Release
{
    [JsonPropertyName("artist_name")]
    public string ArtistName { get; set; } = string.Empty;
    [JsonPropertyName("release_name")]
    public string ReleaseName { get; set; } = string.Empty;
    [JsonPropertyName("release_date")]
    public DateTime ReleaseDate { get; set; } = DateTime.MinValue;
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
    [JsonPropertyName("reviews")]
    public List<string> Reviews { get; set; } = new List<string>();
    [JsonPropertyName("tags")]
    public List<string> Tags { get; set; } = new List<string>();
}