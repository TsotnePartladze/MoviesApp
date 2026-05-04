using MoviesApp.Models;
using System.Collections.Generic;

namespace MoviesApp.Interfaces
{
    public interface IRatingRepository
    {
        Task<IEnumerable<Rating>> GetByMovieIdAsync(int movieId);
        Task AddAsync(Rating rating);
    }
}
