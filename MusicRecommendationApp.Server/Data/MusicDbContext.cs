using Microsoft.EntityFrameworkCore;

public sealed class MusicDbContext : DbContext
{
    public MusicDbContext(DbContextOptions<MusicDbContext> options)
        : base(options)
    {
    }

    public DbSet<Release> Releases => Set<Release>();
    public DbSet<ReleaseReview> ReleaseReviews => Set<ReleaseReview>();
    public DbSet<ReleaseTag> ReleaseTags => Set<ReleaseTag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Release>(entity =>
        {
            entity.ToTable("Releases");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.FullReleaseEmbedding)
                .HasColumnType("vector(1536)")
                .IsRequired();

            entity.Property(r => r.ReleaseDescriptionEmbedding)
                .HasColumnType("vector(1536)")
                .IsRequired();

            entity.Property(r => r.ReviewsEmbedding)
                .HasColumnType("vector(1536)")
                .IsRequired();

            entity.Property(r => r.TagsEmbedding)
                .HasColumnType("vector(1536)")
                .IsRequired();

            entity.Property(r => r.ArtistName)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(r => r.ReleaseName)
                .HasMaxLength(256)
                .IsRequired();

            entity.Property(r => r.ReleaseDate)
                .IsRequired();

            entity.Property(r => r.Description)
                .IsRequired();

            entity.HasMany(r => r.Reviews)
                .WithOne(r => r.Release)
                .HasForeignKey(r => r.ReleaseId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(r => r.Tags)
                .WithOne(t => t.Release)
                .HasForeignKey(t => t.ReleaseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReleaseReview>(entity =>
        {
            entity.ToTable("ReleaseReviews");
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Text)
                .IsRequired();

            entity.HasIndex(r => r.ReleaseId);
        });

        modelBuilder.Entity<ReleaseTag>(entity =>
        {
            entity.ToTable("ReleaseTags");
            entity.HasKey(t => t.Id);

            entity.Property(t => t.Value)
                .HasMaxLength(128)
                .IsRequired();

            entity.HasIndex(t => t.ReleaseId);
        });
    }
}
