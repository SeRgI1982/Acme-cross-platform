using Microsoft.EntityFrameworkCore;

namespace Acme.Api.Data
{
    internal class VideoDbContext : DbContext
    {
        public VideoDbContext(DbContextOptions<VideoDbContext> options)
            : base(options)
        {
        }

        public DbSet<VideoEntity> Videos => Set<VideoEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var entity = modelBuilder.Entity<VideoEntity>();
            entity.ToTable("Videos");
            entity.HasKey(video => video.Id);
            entity.Property(video => video.Id).HasMaxLength(64);
            entity.Property(video => video.Title).IsRequired();
            entity.Property(video => video.BulletText).IsRequired();
            entity.Property(video => video.Description).IsRequired();
            entity.Property(video => video.ArtUrl).IsRequired();
        }
    }
}
