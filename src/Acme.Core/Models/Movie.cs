using System;

namespace Acme.Core.Models
{
    /// <summary>
    /// Persistence model for the Movie entity (database layer).
    /// </summary>
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Synopsis { get; set; } = string.Empty;
        public string Tags { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public string PosterUrl { get; set; } = string.Empty;
        public DateTime DateAdded { get; set; }
    }
}
