using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business; // IAuthService ve DTO'lar burada
using System.Threading.Tasks;

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")] // Adres: api/auth
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        // Yeni kullanıcı kayıt etme kapısı
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var result = await _authService.RegisterAsync(registerDto);

            if (!result.IsSuccess)
            {
                // "Bu e-posta zaten var" gibi bir hata
                return BadRequest(result.Message); // HTTP 400
            }

            return Ok(result.Message); // HTTP 200
        }

        // POST: api/auth/login
        // Giriş yapma ve Token (Bilet) alma kapısı
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var result = await _authService.LoginAsync(loginDto);

            if (!result.IsSuccess)
            {
                // "Şifre yanlış" hatası
                return Unauthorized(result.Message); // HTTP 401
            }

            // Her şey yolundaysa, kullanıcıya Token'ı (Bileti) ver
            return Ok(new { token = result.Token }); // HTTP 200
        }
    }
}