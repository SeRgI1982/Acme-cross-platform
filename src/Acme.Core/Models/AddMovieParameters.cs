namespace Acme.Core.Models
{
    /// <summary>
    /// Carries the data collected from the Add Movie dialog back to the ViewModel.
    /// Because this is a reference class, dialog implementations mutate it in place
    /// and return true if OK was pressed with at least a title value; false for cancel.
    /// </summary>
    public class AddMovieParameters
    {
        public string Title { get; set; } = string.Empty;

        public string BulletText { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int DurationMinutes { get; set; }

        public string PosterUrl { get; set; } = string.Empty;

        /// <summary>True when Title contains a non-empty value (OK can be pressed).</summary>
        public bool IsValid => !string.IsNullOrWhiteSpace(Title);

        /// <summary>Reset all fields to defaults so the parameters object can be reused.</summary>
        public void Clear()
        {
            Title = string.Empty;
            BulletText = string.Empty;
            Description = string.Empty;
            DurationMinutes = 0;
            PosterUrl = string.Empty;
        }
    }
}
