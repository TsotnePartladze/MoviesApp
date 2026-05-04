using Microsoft.AspNetCore.Mvc;
using MoviesApp.DTOs;
using MoviesApp.Interfaces;
using MoviesApp.Models;

namespace STUDYjwt.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RatingsController : ControllerBase
    {
        private readonly IRatingRepository _ratings;
        public RatingsController(IRatingRepository ratings) => _ratings = ratings;


        [HttpGet("movie/{movieId}")]
        public async Task<IActionResult> GetByMovie(int movieId) =>
            Ok(await _ratings.GetByMovieIdAsync(movieId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRatingDto dto)
        {
            var rating = new Rating
            {
                UserId = dto.UserId,
                MovieId = dto.MovieId,
                Score = dto.Score,
                Comment = dto.Comment
            };
            await _ratings.AddAsync(rating);
            return CreatedAtAction(nameof(GetByMovie), new { movieId = rating.MovieId }, rating);
        }
    }
}