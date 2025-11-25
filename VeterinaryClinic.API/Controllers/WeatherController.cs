using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business;
using Microsoft.AspNetCore.Authorization; // [Authorize] için
using System.Threading.Tasks;

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // Bu kapıya sadece giriş yapmış (Token'ı olan) kullanıcılar erişsin
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
        }

        // GET: api/weather/Istanbul
        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeather(string city)
       
        {
            try
            {
                var weatherData = await _weatherService.GetWeatherByCityAsync(city);
                return Ok(weatherData);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message); // "Şehir bulunamadı" vs.
            }
        }
    }
}