namespace Acme.Api.Contracts
{
    public class CreateVideoRequestDto
    {
        public string Title { get; set; } = string.Empty;

        public string BulletText { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        public string PosterUrl { get; set; } = string.Empty;
    }
}
