using System.Threading.Tasks;

namespace VeterinaryClinic.Business
{
    public interface IWeatherService
    {
        // Git bana bu şehrin hava durumunu getir
        // Cevap olarak o ana 'WeatherApiResponse' modelini döndür
        Task<WeatherApiResponse> GetWeatherByCityAsync(string city);
    }
}