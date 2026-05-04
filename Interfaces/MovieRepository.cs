using Microsoft.EntityFrameworkCore;
using MoviesApp.Data;
using MoviesApp.Models;
using System.Collections.Generic;

namespace MoviesApp.Interfaces
{
    public class MovieRepository : IMovieRepository
    {
        private readonly AppDbContext _db;
        public MovieRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Movie>> GetAllAsync() =>
            await _db.Movies.ToListAsync();

        public async Task<Movie?> GetByIdAsync(int id) =>
            await _db.Movies.FindAsync(id);

        public async Task AddAsync(Movie movie)
        {
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
        }
    }
}
