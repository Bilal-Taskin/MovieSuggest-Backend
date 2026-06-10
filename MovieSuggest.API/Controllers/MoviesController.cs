    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using MovieSuggest.API.Services;
    using System.Threading.Tasks;

    namespace MovieSuggest.API.Controllers
    {
        [Route("api/[controller]")] // Bu kapının internet adresi: api/movies
        [ApiController]
        public class MoviesController : ControllerBase
        {
            private readonly MovieService _movieService; // Bizim çalışkan garsona erişim izni

            // Constructor: Garsonu bu kapıda görevlendiriyoruz
            public MoviesController(MovieService movieService)
            {
                _movieService = movieService;
            }

            // FİLM GETİRME KAPISI: (api/movies/popular)
            [HttpGet("popular")]
            public async Task<IActionResult> GetPopular()
            {
                // Garsonu internete (TMDB'ye) gönderiyoruz
                var movieData = await _movieService.GetPopularMoviesAsync();

                if (movieData == null)
                {
                    return BadRequest("Film verileri dış kaynaktan çekilemedi!");
                }

                // Gelen gerçek, canlı film verilerini doğrudan mobile fırlatıyoruz
                return Content(movieData, "application/json");
            }
        }
    }