using Microsoft.Extensions.Configuration; // appsettings.json'ı okumak için
using System;
using System.Net.Http;
using System.Net.Http.Json; // GetFromJsonAsync için
using System.Threading.Tasks;

namespace VeterinaryClinic.Business
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public WeatherService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;

            // appsettings.json'daki kasadan anahtarı ve adresi al
            _apiKey = _configuration["WeatherSettings:APIKey"];
            _baseUrl = _configuration["WeatherSettings:BaseUrl"];
        }

        public async Task<WeatherApiResponse> GetWeatherByCityAsync(string city)
        {
            if (string.IsNullOrEmpty(_apiKey) || string.IsNullOrEmpty(_baseUrl))
            {
                throw new Exception("Hava durumu API anahtarı (WeatherSettings) appsettings.json'da ayarlanmamış.");
            }

            // Adresi oluştur: 
            // https://api.openweathermap.org/data/2.5/weather?q=Istanbul&appid=...&units=metric&lang=tr
            var requestUrl = $"weather?q={city}&appid={_apiKey}&units=metric&lang=tr";

            try
            {
                // API'ye isteği at ve JSON cevabı WeatherApiResponse modeline çevir
                var response = await _httpClient.GetFromJsonAsync<WeatherApiResponse>(requestUrl);
                return response;
            }
            catch (Exception ex)
            {
                // Hata olursa (örn: şehir bulunamadı)
                throw new Exception($"Hava durumu alınamadı: {ex.Message}");
            }
        }
    }
}