using Microsoft.EntityFrameworkCore;
using MovieSuggest.API.Entities;
using MovieSuggestBackend.Models;

namespace MovieSuggest.API.Data
{
    // DbContext sınıfından miras alarak burayı veritabanı yönetim merkezimiz yapıyoruz.
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Veritabanında "Users" adında bir tablo oluştur diyoruz.
        public DbSet<User> Users { get; set; }

        // Veritabanında "Watchlists" adında bir tablo oluştur diyoruz.
        public DbSet<Watchlist> Watchlists { get; set; }
        public DbSet<WatchedMovie> WatchedMovies { get; set; }
    }
}