using System;

namespace MovieSuggestBackend.Models
{
    public class WatchedMovie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string OriginalLanguage { get; set; }
        public string OriginalTitle { get; set; }
        public string Overview { get; set; }
        public double Popularity { get; set; }
        public double VoteAverage { get; set; } // TMDB'deki genel puanı

        // EKSTRA DEĞERLENDİRME ALANLARI 
        public float UserRating { get; set; } // Kullanıcının Android'de verdiği 5 üzerinden puan
        public string? MoviePosterPath { get; set; }
        public string UserComment { get; set; } // Kullanıcının yazdığı özel yorum
        public DateTime WatchedDate { get; set; } // Filmin izlendiği tam tarih ve saat
    }
}