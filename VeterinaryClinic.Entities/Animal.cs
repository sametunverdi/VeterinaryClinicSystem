using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Entities
{
    public class Animal
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public double Weight { get; set; }
        public double Height { get; set; }
        public string Species { get; set; } // Tür (Kedi, Köpek vb.)
        public string Breed { get; set; }   // Cins (Tekir, Golden vb.)
        public string MedicalHistory { get; set; }

        // --- İlişkiler (Navigation Properties) ---

        // Bu hayvan hangi sahibe (User) ait?
        public int OwnerId { get; set; } // Foreign Key
        public virtual User? Owner { get; set; }

        // Bu hayvanın birden fazla randevusu olabilir
        public virtual ICollection<Appointment>? Appointments { get; set; }
    }
}
