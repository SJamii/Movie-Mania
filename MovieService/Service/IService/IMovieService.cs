using MovieService.Model;

namespace MovieService.Service.IService
{
    public interface IMovieService
    {
        Task<IEnumerable<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<Movie> CreateMovieAsync(Movie movie);
        Task<Movie?> UpdateMovieAsync(int id, Movie movie);
        Task<bool> DeleteMovieAsync(int id);
        Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm);
        IList<IList<int>> solveLeetcode(int numRows);
    }
}
