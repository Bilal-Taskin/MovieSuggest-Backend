namespace MovieSuggest.API.Entities
{
    public class Watchlist
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Bu film hangi kullanıcıya ait?
        public int MovieId { get; set; } // TMDB'den gelen benzersiz film numarası
        public string MovieTitle { get; set; } // Filmin adı
        public string MoviePosterPath { get; set; } // Filmin afiş resmi yolu
        public string Title { get; set; }
        public User User { get; set; }
    }
}