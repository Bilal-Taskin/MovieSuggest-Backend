namespace MovieSuggest.API.DTOs
{
    // Kullanıcı kayıt olurken mobilden istenecek zorunlu bilgiler
    public class RegisterDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}