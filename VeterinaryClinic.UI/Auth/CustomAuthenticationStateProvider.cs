using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json; // JSON parse için
using System.Threading.Tasks;

namespace VeterinaryClinic.UI.Auth
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ILocalStorageService _localStorage;
        private readonly HttpClient _httpClient;

        public CustomAuthenticationStateProvider(ILocalStorageService localStorage, HttpClient httpClient)
        {
            _localStorage = localStorage;
            _httpClient = httpClient;
        }

        // Blazor'un "Kullanıcı kim?" diye sorduğu ana metot
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            var token = await _localStorage.GetItemAsStringAsync("authToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity())); // Boş kimlik
            }

            // Not: HttpClient'a token ekleme işini burada yapmıyoruz,
            // bunu HttpClientFactory ile daha merkezi yapacağız.
            // _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));

            return new AuthenticationState(identity);
        }

        // --- GİRİŞ / ÇIKIŞ YARDIMCILARI ---

        // Kullanıcı 'Login' butonuna bastığında bu metodu çağıracağız
        public async void MarkUserAsAuthenticated(string token)
        {
            await _localStorage.SetItemAsStringAsync("authToken", token);

            var claims = ParseClaimsFromJwt(token);
            var identity = new ClaimsPrincipal(new ClaimsIdentity(claims, "jwt"));

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(identity)));
        }

        // Kullanıcı 'Logout' butonuna bastığında bu metodu çağıracağız
        public async void MarkUserAsLoggedOut()
        {
            await _localStorage.RemoveItemAsync("authToken");

            var identity = new ClaimsPrincipal(new ClaimsIdentity());

            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(identity)));
        }


        // --- DÜZELTİLMİŞ JWT PARÇALAMA METODU ---
        // Bu, API'nin "role" diye yazdığını, Blazor'un 'ClaimTypes.Role' diye
        // anlamasını sağlayan "akıllı" çevirmen.
        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var claims = new List<Claim>();
            var payload = jwt.Split('.')[1];
            var jsonBytes = ParseBase64WithoutPadding(payload);
            var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);

            if (keyValuePairs != null)
            {
                foreach (var kvp in keyValuePairs)
                {
                    // Token'daki 'role' etiketini (API'nin yazdığı) bul
                    if (kvp.Key == "role")
                    {
                        if (kvp.Value is JsonElement rolesElement && rolesElement.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var r in rolesElement.EnumerateArray())
                            {
                                // Blazor'un anlayacağı 'ClaimTypes.Role' (uzun ad) olarak ekle
                                claims.Add(new Claim(ClaimTypes.Role, r.ToString()));
                            }
                        }
                        else
                        {
                            // Tek bir rolse, onu 'ClaimTypes.Role' olarak ekle
                            claims.Add(new Claim(ClaimTypes.Role, kvp.Value.ToString()));
                        }
                    }
                    // Token'daki 'name' etiketini (API'nin yazdığı) bul
                    else if (kvp.Key == "name")
                    {
                        // Blazor'un anlayacağı 'ClaimTypes.Name' (uzun ad) olarak ekle
                        claims.Add(new Claim(ClaimTypes.Name, kvp.Value.ToString()));
                    }
                    // Diğer her şeyi (fullName, email, jti vb.) olduğu gibi ekle
                    else
                    {
                        claims.Add(new Claim(kvp.Key, kvp.Value.ToString()));
                    }
                }
            }
            return claims;
        }

        // ParseClaimsFromJwt'nin yardımcısı (Buna dokunmadık)
        private byte[] ParseBase64WithoutPadding(string base64)
        {
            switch (base64.Length % 4)
            {
                case 2: base64 += "=="; break;
                case 3: base64 += "="; break;
            }
            return Convert.FromBase64String(base64);
        }
    }
}