using Microsoft.AspNetCore.Identity; // Bunu ekliyoruz
using System.Collections.Generic;

namespace VeterinaryClinic.Entities
{
    // Artık 'IdentityUser<int>' sınıfından miras alıyoruz.
    // <int> dememizin sebebi, ID'mizin 'int' olmasını istememiz.
    public class User : IdentityUser<int>
    {
        // IdentityUser zaten Email, PasswordHash, Id gibi alanlara sahip.

        // Bize özel olan 'FullName' alanını ekliyoruz.
        public string FullName { get; set; }

        // Role (Rol) alanını sildik, çünkü Identity bunu kendi yönetiyor.

        // İlişkimiz (Navigation Property) olduğu gibi duruyor.
        public virtual ICollection<Animal> Animals { get; set; }
    }
}