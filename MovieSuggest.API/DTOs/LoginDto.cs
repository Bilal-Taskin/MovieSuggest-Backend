namespace MovieSuggest.API.DTOs
{
    // Kullanıcı giriş yaparken mobilden sadece bu iki bilgi istenecek
    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}