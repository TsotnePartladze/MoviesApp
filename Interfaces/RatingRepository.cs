using MoviesApp.Data;
using MoviesApp.Models;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace MoviesApp.Interfaces
{
    public class RatingRepository : IRatingRepository
    {
        private readonly AppDbContext _db;
        public RatingRepository(AppDbContext db) => _db = db;

        public async Task<IEnumerable<Rating>> GetByMovieIdAsync(int movieId) =>
            await _db.Ratings.Where(r => r.MovieId == movieId).ToListAsync();

        public async Task AddAsync(Rating rating)
        {
            _db.Ratings.Add(rating);
            await _db.SaveChangesAsync();
        }
    }
}
