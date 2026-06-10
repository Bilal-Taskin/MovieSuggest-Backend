using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieSuggest.API.Data;
using MovieSuggest.API.Entities;
using System.Linq;
using System.Security.Claims;

namespace MovieSuggest.API.Controllers
{
    [Route("api/[controller]")] // Bu kapının internet adresi: api/watchlists
    [ApiController]
    public class WatchlistsController : ControllerBase
    {
        private readonly AppDbContext _context; // Veritabanı yönetim merkezimiz

        public WatchlistsController(AppDbContext context)
        {
            _context = context;
        }

        // 1. İŞLEV: LİSTEME FİLM EKLE (api/watchlists/add)
        [HttpPost("add")]
        public IActionResult AddToWatchlist(int movieId, string movieTitle, int userId, string moviePosterPath = "")
        {
            try
            {
                // Adım A: Gelen bilgilere göre yeni bir İzleme Listesi satırı hazırla
                var watchlistItem = new Watchlist
                {
                    UserId = userId,
                    MovieId = movieId,

                    // --- KÖKTEN ÇÖZÜM: SQL Server'ın inatla istediği iki alanı da dolduruyoruz ---
                    MovieTitle = movieTitle,
                    Title = movieTitle, // SQL'in hata fırlattığı o meşhur alan artık boş değil!

                    MoviePosterPath = string.IsNullOrEmpty(moviePosterPath) ? "default_poster.jpg" : moviePosterPath
                };

                // Adım B: Veritabanındaki tabloya ekle ve kilitle (Kaydet)
                _context.Watchlists.Add(watchlistItem);
                _context.SaveChanges(); // Artık SQL Server tamamen ikna oldu, hata fırlatmayacak!

                return Ok("Film başarıyla izleme listenize eklendi.");
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"Ekleme sırasında veritabanı hatası oluştu: {ex.Message}");
            }
        }

        // 2. İŞLEV: BENİM LİSTEMİ GETİR (api/watchlists/user/5)
        [HttpGet("user/{userId}")]
        public IActionResult GetUserWatchlist(int userId)
        {
            // --- BÜYÜK MÜHÜR: OrderByDescending ekleyerek en son eklenen filmi en tepeye yerleştiriyoruz Bilal ---
            var list = _context.Watchlists
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.Id) // Son eklenen (büyük Id'li) film en başa mühürlendi!
                .ToList();

            return Ok(list);
        }
    }
}