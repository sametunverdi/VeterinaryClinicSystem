using System.Collections.Generic;
using System.Text.Json.Serialization; // JSON isimlerini C#'a uydurmak için

namespace VeterinaryClinic.Business
{
    // Bu 4 sınıf, OpenWeatherMap'ten gelen karmaşık JSON'ı
    // C# nesnelerine dönüştürmek için gereklidir.

    // 1. Ana Cevap (Tepedeki)
    public class WeatherApiResponse
    {
        [JsonPropertyName("weather")]
        public List<WeatherDescription> Weather { get; set; }

        [JsonPropertyName("main")]
        public MainTemp Main { get; set; }

        [JsonPropertyName("name")]
        public string CityName { get; set; }
    }

    // 2. "weather" listesinin içindeki "description" (açıklama)
    public class WeatherDescription
    {
        [JsonPropertyName("description")]
        public string Description { get; set; }

        [JsonPropertyName("icon")]
        public string Icon { get; set; } // Hava durumu ikonu (örn: "01d")
    }

    // 3. "main" nesnesinin içindeki "temp" (sıcaklık)
    public class MainTemp
    {
        [JsonPropertyName("temp")]
        public double Temperature { get; set; }
    }
}