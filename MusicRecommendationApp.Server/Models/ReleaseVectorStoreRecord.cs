using Microsoft.Extensions.VectorData;


public class ReleaseVectorStoreRecord
{
    [VectorStoreKey]
    public required Guid Id { get; set; }

    [VectorStoreData]
    public required string ArtistName { get; set; }

    [VectorStoreData]
    public required string ReleaseName { get; set; }

    [VectorStoreData]
    public required DateTime ReleaseDate { get; set; }

    [VectorStoreData]
    public required string Description { get; set; }

    [VectorStoreData]
    public required List<string> Reviews { get; set; }


    [VectorStoreData]
    public required List<string> Tags { get; set; }

    public string ReleaseDescription
    {
        get
        {
            return  $"Artist: {ArtistName} - Release: {ReleaseName} - Date: {ReleaseDate} - Description: {Description}" +
                Environment.NewLine + "Reviews: " + Environment.NewLine +
                $"{string.Join(Environment.NewLine, Reviews)}" +
                Environment.NewLine + "Tags: " + Environment.NewLine +
                $"{string.Join(Environment.NewLine, Tags)}";
        }
    }

    [VectorStoreVector(1536, DistanceFunction = DistanceFunction.CosineSimilarity, IndexKind = IndexKind.Hnsw)]
    public string? Embedding => ReleaseDescription;

    
}