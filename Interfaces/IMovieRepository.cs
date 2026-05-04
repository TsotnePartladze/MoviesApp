using MoviesApp.Models;
using System.Collections.Generic;

namespace MoviesApp.Interfaces
{
        public interface IMovieRepository
        {
            Task<IEnumerable<Movie>> GetAllAsync();
            Task AddAsync(Movie movie);
            Task<Movie?> GetByIdAsync(int id);
        }
}
