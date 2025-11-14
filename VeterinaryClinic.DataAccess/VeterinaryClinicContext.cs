using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinaryClinic.Entities;

namespace VeterinaryClinic.DataAccess
{
    // 1. 'DbContext' yerine 'IdentityDbContext'ten miras alıyoruz.
    //    <User> -> Bizim Entities'deki User sınıfımızı kullan
    //    <IdentityRole<int>> -> Microsoft'un Rol sınıfını (int ID'li) kullan
    //    <int> -> Kullanıcı ID'si (key) olarak 'int' kullan
    public class VeterinaryClinicContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        // Bu constructor (yapıcı metot) aynı kalıyor.
        public VeterinaryClinicContext(DbContextOptions<VeterinaryClinicContext> options) : base(options)
        {
        }

        // 2. BU EN ÖNEMLİSİ: 'Users' DbSet'ini siliyoruz.
        //    Çünkü 'IdentityDbContext' bunu zaten kendi içinde hallediyor.
        // public DbSet<User> Users { get; set; } // <--- BU SATIR SİLİNDİ VEYA YORUMA ALINDI

        // Diğer tüm tablolarımız (DbSet) olduğu gibi kalıyor
        public DbSet<Animal> Animals { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<WeatherInfo> WeatherInfos { get; set; }
    }
}