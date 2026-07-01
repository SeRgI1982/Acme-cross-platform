namespace Acme.Infrastructure.Dtos
{
    internal class AddMovieRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string BulletText { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
    }
}
