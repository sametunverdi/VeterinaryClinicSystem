using VeterinaryClinic.Entities;
using System.Threading.Tasks;
namespace VeterinaryClinic.Business
{
    public interface IWeatherService
    {
        Task<WeatherInfo> GetWeatherByCityAsync(string city);
    }
}