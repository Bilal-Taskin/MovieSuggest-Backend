using Microsoft.AspNetCore.Mvc;
using MovieSuggest.API.Data;
using MovieSuggest.API.DTOs;
using MovieSuggest.API.Entities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Linq;

namespace MovieSuggest.API.Controllers
{
    [Route("api/[controller]")] // Bu kapının internet adresi: api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context; // Veritabanı merkezimize erişim kilidi

        // Constructor: Veritabanı bağlantısını bu kapıya bağlıyoruz
        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        // 1. KAPININ İŞLEVİ: KAYIT OL (api/auth/register)
        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            // Adım A: Bu kullanıcı adı daha önce alınmış mı kontrol et
            var userExists = _context.Users.Any(u => u.Username == dto.Username);
            if (userExists)
            {
                return BadRequest("Bu kullanıcı adı zaten alınmış!"); // Hata fırlat
            }

            // Adım B: Yeni kullanıcı formunu doldur
            // (Temelimizi sağlamlaştırmak için şimdilik şifreyi düz metin tutuyoruz, ileride şifreleyeceğiz)
            var newUser = new User
            {
                Username = dto.Username,
                PasswordHash = dto.Password,
                Email = dto.Email
            };

            // Adım C: Veritabanına ekle ve kaydet
            _context.Users.Add(newUser);
            _context.SaveChanges();

            return Ok("Kullanıcı başarıyla kaydedildi."); // Başarılı mesajı dön
        }

        // 2. KAPININ İŞLEVİ: GİRİŞ YAP (api/auth/login)
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            // Adım A: Veritabanında bu kullanıcı adı ve şifreye sahip biri var mı bak
            var user = _context.Users.FirstOrDefault(u => u.Username == dto.Username && u.PasswordHash == dto.Password);

            // Adım B: Eğer eşleşen kullanıcı bulunamadıysa giriş reddedilir
            if (user == null)
            {
                return Unauthorized("Kullanıcı adı veya şifre hatalı!");
            }

            // Adım C: Giriş başarılıysa şimdilik onay mesajı dönüyoruz
            // (Bir sonraki adımlarda burayı JWT Token verecek şekilde güçlendireceğiz)
            // Giriş başarılıysa kullanıcıya özel token'ı üretiyoruz
            var token = GenerateJwtToken(user);

            // Mobil uygulamaya hem başarı mesajını hem de bu sihirli bilekliği (Token) gönderiyoruz
            return Ok(new { Message = "Giriş başarılı!", Token = token });
        }

        [NonAction] // Bu bir API kapısı değil, içeride çalışan yardımcı bir motordur.
        private string GenerateJwtToken(User user)
        {
            // Adım 1: appsettings içindeki gizli anahtarımızı dijital bir mühre dönüştürüyoruz
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("BuBizimCokGizliVeUzunFilmUygulamasiAnahtarimizdir12345!"));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Adım 2: Bilekliğin içine kullanıcının kimlik bilgilerini (Claim) yazıyoruz
            var claims = new[]
            {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.Username)
    };

            // Adım 3: Bilekliği (Token) basıyoruz (1 gün boyunca geçerli olacak şekilde)
            var token = new JwtSecurityToken(
                issuer: "MovieSuggestBackend",
                audience: "MovieSuggestMobile",
                claims: claims,
                expires: System.DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            // Adım 4: Basılan dijital bilekliği okunabilir şifreli bir metne dönüştürüp teslim ediyoruz
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}