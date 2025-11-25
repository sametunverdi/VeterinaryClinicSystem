using Blazored.LocalStorage;
using Microsoft.AspNetCore.Authentication.Cookies; // <-- BU GEREKLÝ
using Microsoft.AspNetCore.Components.Authorization;
using VeterinaryClinic.UI.Auth;
using VeterinaryClinic.UI.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 1. Internet Telefonu (API Baðlantýsý)
builder.Services.AddHttpClient("Api", client =>
{
    // API Adresi
    client.BaseAddress = new Uri("https://localhost:7172");
});

// 2. Cep (LocalStorage)
builder.Services.AddBlazoredLocalStorage();

// 3. Temel Yetkilendirme Servisleri
builder.Services.AddAuthorizationCore();

// --- DÜZELTME BURADA ---
// Varsayýlan olarak Çerez (Cookie) tabanlý kimlik doðrulama kullan.
// Bu, [Authorize] etiketi gördüðünde ne yapacaðýný sisteme öðretir.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login"; // Giriþ yapmamýþsa buraya at
        options.LogoutPath = "/logout";
    });
// --- DÜZELTME SONU ---

// 4. Özel Bilet Kontrolörü (Custom Auth State Provider)
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// 5. Yetkilendirme durumunu tüm bileþenlere yay
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

// --- ÖNEMLÝ: Authentication ve Authorization Middleware'leri eklenmeli ---
app.UseAuthentication();
app.UseAuthorization();
// -----------------------------------------------------------------------

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();