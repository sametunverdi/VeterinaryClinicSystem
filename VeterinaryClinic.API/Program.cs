// --- GEREKLÝ KÜTÜPHANELER ---
using Microsoft.AspNetCore.Identity;
using VeterinaryClinic.Entities;
using VeterinaryClinic.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using VeterinaryClinic.Business;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// --- 1. VERÝTABANI VE CONTEXT ---
builder.Services.AddDbContext<VeterinaryClinicContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- 2. IDENTITY SÝSTEMÝNÝ EKLE ---
builder.Services.AddIdentity<User, IdentityRole<int>>()
    .AddEntityFrameworkStores<VeterinaryClinicContext>()
    .AddDefaultTokenProviders();

// --- 3. JWT (TOKEN) AYARLARINI EKLE ---
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// --- 4. SERVÝSLERÝ SÝSTEME TANI (Dependency Injection) ---
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IAnimalService, AnimalService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<ITreatmentService, TreatmentService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<RoleManager<IdentityRole<int>>>();
builder.Services.AddScoped<IUserService, UserService>();


builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddScoped<IReportService, ReportService>();
// --- EKLEME SONU ---

// --- 5. AddControllers (Sonsuz Döngü Düzeltmesi) ---
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
});

// --- 6. HAVA DURUMU ÝÇÝN ÖZEL HTTPCLIENT ---
// WeatherService'in o 'BaseUrl' (ana adres) ile çalýþmasýný saðlýyoruz
builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["WeatherSettings:BaseUrl"]);
});
// --- EKLEME SONU ---

// ... (Swagger vb.)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ... (Kalan kodlar ayný)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();