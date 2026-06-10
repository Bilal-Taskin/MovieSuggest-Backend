using Microsoft.AspNetCore.Mvc;
using MovieSuggest.API.Data;
using MovieSuggestBackend.Models;
using System;
using System.Linq;

namespace MovieSuggestBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WatchedMoviesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WatchedMoviesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("AddWithReview")]
        public IActionResult AddWithReview([FromBody] WatchedMovie watchedMovie)
        {
            if (watchedMovie == null) return BadRequest("Film verisi boş olamaz.");

            try
            {
                // 1. ADIM: İzleme tarihini şu anki zaman olarak ayarla
                watchedMovie.WatchedDate = DateTime.Now;

                // 2. ADIM: Filmi "WatchedMovies" tablosuna kaydet
                _context.WatchedMovies.Add(watchedMovie);

                // 3. ADIM: Bu filmi "Watchlists" tablosundan bul ve kalıcı olarak SİL!
                var watchlistItem = _context.Watchlists
                    .FirstOrDefault(x => x.Title.ToLower() == watchedMovie.Title.ToLower());

                if (watchlistItem != null)
                {
                    _context.Watchlists.Remove(watchlistItem);
                }

                // 4. ADIM: İşlemleri veritabanına mühürle
                _context.SaveChanges();

                return Ok(new { message = "Film izleme listesinden kalıcı olarak silindi ve arşive eklendi!" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Veritabanı hatası: {ex.Message}");
            }
        }

        // --- BÜYÜK DÜZELTME: En son izlenen filmi en başta getiriyoruz ---
        [HttpGet("GetMyWatchedMovies")]
        public IActionResult GetMyWatchedMovies()
        {
            // OrderByDescending(x => x.Id) diyerek en son eklenen (büyük Id'li) filmi en tepeye mühürledik!
            var list = _context.WatchedMovies
                .OrderByDescending(x => x.Id)
                .ToList();

            return Ok(list);
        }

        // --- BÜYÜK DÜZELTME: En son yapılan değerlendirmeyi en başta getiriyoruz ---
        [HttpGet("GetMyReviews")]
        public IActionResult GetMyReviews()
        {
            // Hem yorumu olanları filtreliyoruz hem de en son yazılanı en üstte sıralıyoruz Bilal
            var reviews = _context.WatchedMovies
                .Where(m => !string.IsNullOrEmpty(m.UserComment))
                .OrderByDescending(m => m.Id)
                .ToList();

            return Ok(reviews);
        }
    }
}