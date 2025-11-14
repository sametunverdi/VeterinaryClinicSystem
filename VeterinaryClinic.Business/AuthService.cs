using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration; // IConfiguration (appsettings.json okumak) için
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using VeterinaryClinic.Entities;

namespace VeterinaryClinic.Business
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IConfiguration _configuration;

        public AuthService(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            // 1. Kullanıcı var mı diye bak
            var userExists = await _userManager.FindByEmailAsync(registerDto.Email);
            if (userExists != null)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Bu e-posta adresi zaten kullanılıyor." };
            }

            // 2. Yeni User nesnesi oluştur
            var user = new User
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                UserName = registerDto.Email // UserName, Email ile aynı olsun
            };

            // 3. Kullanıcıyı veritabanına kaydet (şifreyi hash'leyerek)
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return new AuthResponseDto { IsSuccess = false, Message = "Kullanıcı oluşturulamadı. Şifre karmaşık değil?" };
            }

            // --- ROL İŞLEMLERİ ---
            // 4. "Customer" ve "Manager" rolleri veritabanında var mı? Yoksa oluştur.
            if (await _roleManager.FindByNameAsync("Customer") == null)
            {
                await _roleManager.CreateAsync(new IdentityRole<int>("Customer"));
            }
            if (await _roleManager.FindByNameAsync("Manager") == null)
            {
                await _roleManager.CreateAsync(new IdentityRole<int>("Manager"));
            }

            // 5. Yeni kullanıcıya rolünü ata (varsayılan "Customer" olsun)
            var role = "Customer"; // Varsayılan rol
            if (!string.IsNullOrEmpty(registerDto.Role) && registerDto.Role == "Manager")
            {
                role = "Manager"; // API'den "Manager" gelirse
            }
            await _userManager.AddToRoleAsync(user, role);
            // --- ROL BİTTİ ---


            return new AuthResponseDto { IsSuccess = true, Message = "Kayıt başarılı." };
        }


        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            // 1. Kullanıcıyı bul
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            // 2. Kullanıcıyı ve şifresini doğrula
            if (user == null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
            {
                return new AuthResponseDto { IsSuccess = false, Message = "E-posta veya şifre hatalı." };
            }

            // 3. Kullanıcının rollerini al
            var roles = await _userManager.GetRolesAsync(user);

            // 4. Token için "Claim" (bildirim) listesi oluştur
            // Token'ın içine "Bu adamın ID'si 5'tir, adı 'Samet'tir" gibi bilgiler gömüyoruz
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // ID
                new Claim(ClaimTypes.Email, user.Email), // E-posta
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Benzersiz Token ID

                // --- BUNLARI EKLE ---
                // Blazor'un @context.User.Identity.Name'i e-postayı okusun
                new Claim(ClaimTypes.Name, user.Email), 
                // Biz de "fullName" diye özel bir claim ekleyelim (Samet Yönetici)
                new Claim("fullName", user.FullName)
            };

            // Kullanıcının her rolü için bir 'claim' ekle
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // 5. O GİZLİ ANAHTARI (SecretKey) appsettings'den al
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

            // 6. Token'ı oluştur
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                expires: DateTime.Now.AddHours(3), // 3 saat geçerli
                claims: claims,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            // 7. Token'ı string'e çevir
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // 8. Bileti (Token) döndür
            return new AuthResponseDto { IsSuccess = true, Token = tokenString, Message = "Giriş başarılı." };
        }
    }
}