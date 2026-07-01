using Acme.Core.Models;
using Acme.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;

[ApiController]
[Route("api/movies")]
public class MovieController : ControllerBase
{
    private readonly IMovieService _movieService;

    public MovieController(IMovieService movieService)
    {
        _movieService = movieService;
    }

    // Existing GET endpoint logic here...

    /// <summary>
    /// Creates and persists a new movie entry.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddMovie([FromBody] MovieDto movieDto)
    {
        if (!ModelState.IsValid)
        {
            // Return validation errors from the DTO attributes
            return BadRequest(ModelState); 
        }

        try
        {
            var newMovie = await _movieService.AddMovieToStore(movieDto);
            // Standard practice: return CreatedAtAction to confirm resource creation
            return CreatedAtAction(nameof(GetMovies), new { id = newMovie.Title }, newMovie);
        }
        catch (ValidationException ex)
        {
            // Handle custom business validation errors specifically
            return BadRequest(new { error = "Validation Failed", message = ex.Message });
        }
        catch (System.Exception ex)
        {
            // Catch database or unexpected system failures
            // Assuming logger is available via dependency injection in real life
            // _logger.LogError(ex, "Error adding movie."); 
            return StatusCode(StatusCodes.Status500InternalServerError, new { error = "Internal Server Error", message = "Could not save the movie data." });
        }
    }
    
    // Assuming GetMovies method exists:
    [HttpGet]
    public async Task<IActionResult> GetMovies()
    {
        var movies = await _movieService.GetMoviesAsync();
        return Ok(movies);
    }
}
