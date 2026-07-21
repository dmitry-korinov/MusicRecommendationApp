using System.Text.Json;
using Azure;
using Azure.AI.OpenAI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Data.SqlTypes;
using OpenAI.Embeddings;

internal sealed class SeedRelease
{
    public string artist_name { get; set; } = string.Empty;
    public string release_name { get; set; } = string.Empty;
    public DateTime release_date { get; set; }
    public string description { get; set; } = string.Empty;
    public List<string> reviews { get; set; } = new();
    public List<string> tags { get; set; } = new();
}

public sealed class AzureSqlMusicDatabase : IMusicDatabase
{
    private const string EmptyContentEmbeddingPlaceholder = "[NO_CONTENT]";

    private readonly MusicDbContext _dbContext;
    private readonly string _seedFilePath;
    private readonly EmbeddingClient _embeddingClient;
    private readonly SemaphoreSlim _emptyEmbeddingLock = new(1, 1);

    private List<float>? _emptyContentEmbedding;

    public AzureSqlMusicDatabase(
        MusicDbContext dbContext,
        IWebHostEnvironment environment,
        IOptions<FoundryAgentOptions> options)
    {
        _dbContext = dbContext;
        _seedFilePath = Path.Combine(environment.ContentRootPath, "..", "db sample", "music_db_sample.json");

        FoundryAgentOptions settings = options.Value;
        AzureOpenAIClient aiClient = new(
            new Uri(settings.AzureOpenAiEndpoint),
            new AzureKeyCredential(settings.AzureOpenAiKey));

        _embeddingClient = aiClient.GetEmbeddingClient(settings.EmbeddingModelName);
    }

    public async Task EnsureSeededAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken);

        bool hasRows = await _dbContext.Releases.AnyAsync(cancellationToken);
        if (hasRows)
        {
            return;
        }

        if (!File.Exists(_seedFilePath))
        {
            throw new FileNotFoundException("Seed file was not found.", _seedFilePath);
        }

        string jsonWithReleases = await File.ReadAllTextAsync(_seedFilePath, cancellationToken);
        SeedRelease[] seedData = JsonSerializer.Deserialize<SeedRelease[]>(jsonWithReleases)
            ?? throw new InvalidOperationException("Seed data deserialization returned null.");

        List<Release> releases = new();

        foreach (SeedRelease seedRelease in seedData)
        {
            Guid releaseId = Guid.NewGuid();
            string reviewsText = string.Join(Environment.NewLine, seedRelease.reviews);
            string tagsText = string.Join(Environment.NewLine, seedRelease.tags);
            string fullReleaseText =
                $"Artist: {seedRelease.artist_name} - Release: {seedRelease.release_name} - Date: {seedRelease.release_date} - Description: {seedRelease.description}" +
                Environment.NewLine + "Reviews:" + Environment.NewLine +
                reviewsText +
                Environment.NewLine + "Tags:" + Environment.NewLine +
                tagsText;

            List<float> releaseDescriptionEmbedding = await GenerateEmbeddingAsync(seedRelease.description, cancellationToken);
            List<float> reviewsEmbedding = await GenerateEmbeddingAsync(reviewsText, cancellationToken);
            List<float> tagsEmbedding = await GenerateEmbeddingAsync(tagsText, cancellationToken);
            List<float> fullReleaseEmbedding = await GenerateEmbeddingAsync(fullReleaseText, cancellationToken);

            Release release = new()
            {
                Id = releaseId,
                FullReleaseEmbedding = new SqlVector<float>(fullReleaseEmbedding.ToArray()),
                ReleaseDescriptionEmbedding = new SqlVector<float>(releaseDescriptionEmbedding.ToArray()),
                ReviewsEmbedding = new SqlVector<float>(reviewsEmbedding.ToArray()),
                TagsEmbedding = new SqlVector<float>(tagsEmbedding.ToArray()),
                ArtistName = seedRelease.artist_name,
                ReleaseName = seedRelease.release_name,
                ReleaseDate = seedRelease.release_date,
                Description = seedRelease.description,
                Reviews = seedRelease.reviews.Select(reviewText => new ReleaseReview
                {
                    Id = Guid.NewGuid(),
                    ReleaseId = releaseId,
                    Text = reviewText
                }).ToList(),
                Tags = seedRelease.tags.Select(tagValue => new ReleaseTag
                {
                    Id = Guid.NewGuid(),
                    ReleaseId = releaseId,
                    Value = tagValue
                }).ToList()
            };

            releases.Add(release);
        }

        await _dbContext.Releases.AddRangeAsync(releases, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Release>> SearchByFullReleaseEmbeddingAsync(
        IReadOnlyList<float> queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default)
    {
        SqlVector<float> queryVector = new(queryEmbedding.ToArray());

        List<Release> releases = await BuildReleaseSearchQuery()
            .OrderBy(r => EF.Functions.VectorDistance("cosine", r.FullReleaseEmbedding, queryVector))
            .Take(topK)
            .ToListAsync(cancellationToken);

        return releases;
    }

    public async Task<IReadOnlyList<Release>> SearchByReviewsEmbeddingAsync(
        IReadOnlyList<float> queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default)
    {
        SqlVector<float> queryVector = new(queryEmbedding.ToArray());

        List<Release> releases = await BuildReleaseSearchQuery()
            .OrderBy(r => EF.Functions.VectorDistance("cosine", r.ReviewsEmbedding, queryVector))
            .Take(topK)
            .ToListAsync(cancellationToken);

        return releases;
    }

    public async Task<IReadOnlyList<Release>> SearchByTagsEmbeddingAsync(
        IReadOnlyList<float> queryEmbedding,
        int topK,
        CancellationToken cancellationToken = default)
    {
        SqlVector<float> queryVector = new(queryEmbedding.ToArray());

        List<Release> releases = await BuildReleaseSearchQuery()
            .OrderBy(r => EF.Functions.VectorDistance("cosine", r.TagsEmbedding, queryVector))
            .Take(topK)
            .ToListAsync(cancellationToken);

        return releases;
    }

    private IQueryable<Release> BuildReleaseSearchQuery()
    {
        return _dbContext.Releases
            .AsNoTracking()
            .AsSplitQuery()
            .Include(r => r.Reviews)
            .Include(r => r.Tags);
    }

    private async Task<List<float>> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return await GetEmptyContentEmbeddingAsync(cancellationToken);
        }

        OpenAIEmbedding embedding = await _embeddingClient.GenerateEmbeddingAsync(text, cancellationToken: cancellationToken);
        return embedding.ToFloats().ToArray().ToList();
    }

    private async Task<List<float>> GetEmptyContentEmbeddingAsync(CancellationToken cancellationToken)
    {
        if (_emptyContentEmbedding is not null)
        {
            return _emptyContentEmbedding.ToList();
        }

        await _emptyEmbeddingLock.WaitAsync(cancellationToken);
        try
        {
            if (_emptyContentEmbedding is null)
            {
                OpenAIEmbedding emptyEmbedding = await _embeddingClient.GenerateEmbeddingAsync(
                    EmptyContentEmbeddingPlaceholder,
                    cancellationToken: cancellationToken);

                _emptyContentEmbedding = emptyEmbedding.ToFloats().ToArray().ToList();
            }

            return _emptyContentEmbedding.ToList();
        }
        finally
        {
            _emptyEmbeddingLock.Release();
        }
    }

}