using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Entities
{
    public class Treatment
    {
        public int Id { get; set; }
        public string TreatmentType { get; set; }
        public string Notes { get; set; }
        public decimal Cost { get; set; } // Para birimi için her zaman 'decimal' kullan

        // --- İlişki (Navigation Property) ---

        // Bu tedavi hangi randevuya ait?
        public int AppointmentId { get; set; } // Foreign Key
        public virtual Appointment Appointment { get; set; }
    }
}
