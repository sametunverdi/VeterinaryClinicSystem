using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Entities
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal AmountPaid { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; } // "Credit Card", "Cash" vb.

        // --- İlişki (Navigation Property) ---

        // Bu ödeme hangi randevu için yapıldı? (Bire-bir ilişki)
        public int AppointmentId { get; set; } // Foreign Key
        public virtual Appointment Appointment { get; set; }
    }
}
