using System.Net.Http;
using System.Threading.Tasks;

namespace MovieSuggest.API.Services
{
    public class MovieService
    {
        private readonly HttpClient _httpClient;

        // Senin TMDB sitesinden aldığın orijinal taze API Key
        private readonly string _apiKey = "YOUR_TMDB_API_KEY_HERE";

        public MovieService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetPopularMoviesAsync()
        {
            // Tarayıcı kimlik başlığını ekliyoruz (Güvenlik turnikesi için şart)
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

            // Senin anahtarınla çalışan canlı TMDB adresi
            var url = $"https://api.themoviedb.org/3/movie/popular?api_key={_apiKey}&language=tr-TR&page=1";

            var response = await _httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            return null;
        }
    }
}