using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MoviesApp.Interfaces;
using MoviesApp.Models;
using MoviesApp.DTOs;

namespace MoviesApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieRepository _movies;
        public MoviesController(IMovieRepository movies) => _movies = movies;


        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _movies.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var movie = await _movies.GetByIdAsync(id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateMovieDto dto)
        {
            var movie = new Movie { Title = dto.Title, Genre = dto.Genre, ReleaseYear = dto.ReleaseYear };
            await _movies.AddAsync(movie);
            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
        }
    }
}