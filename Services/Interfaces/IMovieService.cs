using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;

namespace quanlirapphim.Services.Interfaces
{
    public interface IMovieService
    {
        Task<ResultResponse<object>> CreateMovie(MovieRequest movie);
        Task<ResultResponse<List<MovieResponse>>> GetAllMovies(int limit, int page, string search);

        Task<ResultResponse<MovieResponse>> GetMovieDetails(string movieId);
        Task<ResultResponse<object>> UpdateMovie(string movieId, MovieRequest movie);

        Task<ResultResponse<object>> DeleteMovie(string movieId);
    }
}
