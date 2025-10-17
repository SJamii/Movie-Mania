using Microsoft.EntityFrameworkCore;
using MovieService.Data;
using MovieService.Model;
using MovieService.Service.IService;
using System.Numerics;
using System.Text;

namespace MovieService.Service
{
    public class MovieServiceImpl : IMovieService
    {
        private readonly AppDbContext _context;

        public MovieServiceImpl(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Movie>> GetAllMoviesAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public IList<IList<int>> solveLeetcode(int n)
        {
            var resultt = new int[n];
            for (int i=1;i < n; i++)
            {
                resultt[i - 1] = i;
            }
            resultt[n - 1] = (((n - 1) * ((n - 1) + 1)) / 2) * -1;
            var result = new List<IList<int>>();
            return result;
        }

        public bool checkZero(int n)
        {
            string s = n.ToString();
            return s.Contains('0');
        }
        public string RemovePair(string pair, int score, string s,ref int result)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in s.ToCharArray())
            {
                if (c == pair[1] && stack.Count > 0 && stack.Peek() == pair[0])
                {
                    stack.Pop();
                    result += score;
                }
                else
                {
                    stack.Push(c);
                }
            }
            return new string(stack.ToArray());
        }
        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _context.Movies.FindAsync(id);
        }

        public async Task<Movie> CreateMovieAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task<Movie?> UpdateMovieAsync(int id, Movie movie)
        {
            var existingMovie = await _context.Movies.FindAsync(id);
            if (existingMovie == null) return null;

            existingMovie.Title = movie.Title;
            existingMovie.Genre = movie.Genre;
            existingMovie.Year = movie.Year;
            existingMovie.Director = movie.Director;
            existingMovie.Description = movie.Description;

            await _context.SaveChangesAsync();
            return existingMovie;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null) return false;

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Movie>> SearchMoviesAsync(string searchTerm)
        {
            return await _context.Movies
                .Where(m => m.Title.Contains(searchTerm) ||
                           m.Genre.Contains(searchTerm) ||
                           m.Director.Contains(searchTerm))
                .ToListAsync();
        }
    }
}
