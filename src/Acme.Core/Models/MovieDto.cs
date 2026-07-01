using System;
using System.ComponentModel.DataAnnotations;

namespace Acme.Core.Models
{
    /// <summary>
    /// Data Transfer Object for a Movie entity, used across client and server boundaries.
    /// </summary>
    public class MovieDto
    {
        [Required(ErrorMessage = "Movie Title is mandatory.")]
        public string Title { get; set; }

        // Allows multiple tags/keywords separated by commas or simple text entry.
        public string BulletText { get; set; } 

        // Detailed summary description of the movie.
        public string Description { get; set; }

        [Required(ErrorMessage = "Movie Duration is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "Duration must be a positive number.")]
        public int DurationMinutes { get; set; }

        // URL pointing to the movie poster image asset.
        public string PosterUrl { get; set; } 
    }
