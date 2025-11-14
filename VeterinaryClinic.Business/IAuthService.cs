using System.Threading.Tasks;

namespace VeterinaryClinic.Business
{
    // Dışarıdan 'Kayıt Ol' ve 'Giriş Yap' için
    // hangi verilerin geleceğini tanımlayan DTO'lar (Data Transfer Objects)
    public class RegisterDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Customer" veya "Manager"
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class AuthResponseDto
    {
        public bool IsSuccess { get; set; }
        public string Token { get; set; }
        public string Message { get; set; }
    }

    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    }
}