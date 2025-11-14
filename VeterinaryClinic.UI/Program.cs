using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using VeterinaryClinic.UI.Auth;
using VeterinaryClinic.UI.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(); // Bu satýr sende vardý, doðru.

// --- BU BLOÐU EKLE ---
// UI projesine bir "internet telefonu" (HttpClient) ekliyoruz
// ve adýný "Api" koyuyoruz.
builder.Services.AddHttpClient("Api", client =>
{
    // Hýzlý arama listesine API'mýzýn ana adresini kaydediyoruz.
    // (Senin not aldýðýn adres)
    client.BaseAddress = new Uri("https://localhost:7172");
});
// --- EKLEME SONU ---
// --- BU BLOÐU EKLE ---

// 1. "Cep" paketini (Blazored.LocalStorage) servislere ekle.
builder.Services.AddBlazoredLocalStorage();

// 2. Blazor'un temel güvenlik/yetkilendirme servislerini ekle.
// Bu, [AuthorizeView] gibi bileþenlerin çalýþmasýný saðlar.
builder.Services.AddAuthorizationCore();
// --- BU ÝKÝ SATIRI EKLE ---

// 1. Blazor'a "Senin 'Kullanýcý kim?' soruna kim cevap verecek?" sorusunu ayarlýyoruz.
// "Artýk AuthenticationStateProvider olarak bizim CustomAuthenticationStateProvider'ýmýzý kullan."
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();

// 2. Bu, UI projesinin tamamýnda kimlik doðrulama hizmetlerini kullanabilmemizi saðlar.
builder.Services.AddCascadingAuthenticationState();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();