namespace Acme.Api.Data
{
    public class AddMovieRequestDto
    {
        [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Title is required")]
        [System.ComponentModel.DataAnnotations.StringLength(512)]
        public string Title { get; set; } = string.Empty;

        public string BulletText { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        [System.ComponentModel.DataAnnotations.Url]
        public string PosterUrl { get; set; } = string.Empty;
    }
}
