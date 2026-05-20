using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using quanlirapphim.DTOs.Request;
using quanlirapphim.DTOs.Response;
using quanlirapphim.Services.Interfaces;

namespace quanlirapphim.Controllers
{
    [Authorize(Roles = "admin")]
    [Route("api/movie")]
    [ApiController]
    public class MovieController : ControllerBase
    {
        private readonly IMovieService _movieService;
        public MovieController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateMovie([FromBody] MovieRequest movie)
        {
            ResultResponse<object> response = await _movieService.CreateMovie(movie);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllMovie([FromQuery] int limit = 10,
                [FromQuery] int page = 1,
                [FromQuery] string? search = null)
        {
            ResultResponse<List<MovieResponse>> response = await _movieService.GetAllMovies(limit, page, search);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetMovieDetail(string id)
        {
            ResultResponse<MovieResponse> response = await _movieService.GetMovieDetails(id);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMovie([FromBody] MovieRequest movie, string id)
        {
            ResultResponse<object> response = await _movieService.UpdateMovie(id, movie);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(string id)
        {
            ResultResponse<object> response = await _movieService.DeleteMovie(id);
            if (response.success)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

    }
}
