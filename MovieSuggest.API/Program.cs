using Microsoft.EntityFrameworkCore;
using MovieSuggest.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Veritabaný baðlantýmýzý sisteme kaydediyoruz
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. JWT Güvenlik sisteminin kurallarýný belirliyoruz
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "MovieSuggestBackend",
            ValidAudience = "MovieSuggestMobile",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("BuBizimCokGizliVeUzunFilmUygulamasiAnahtarimizdir12345!"))
        };
    });

builder.Services.AddControllers();

// 3. MovieService ve internet motorunu güvenlik ayarlarýyla birbirine baðlýyoruz
builder.Services.AddHttpClient<MovieSuggest.API.Services.MovieService>()
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        // Bilgisayardaki tüm SSL engellerini görmezden gelerek senin API anahtarýnýn TMDB'ye pürüzsüz ulaþmasýný saðla
        ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
    });

// 4. Swagger test ekranýnýn altyapýsýný projeye ekliyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Gerekli paket yüklü olduðu için artýk kýrmýzý çizgi çýkmayacak

var app = builder.Build();

// 5. Eðer geliþtirme modundaysak test ekranýný otomatik aç diyoruz
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 6. Güvenlik katmanlarýný sýrasýyla çalýþtýrýyoruz
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();