using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeterinaryClinic.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } // Planda Date ve Time ayrı verilmiş, ben DateTime'da birleştirdim. 
                                           // EF Core için daha kolaydır.
        public string Status { get; set; } // Scheduled, Completed, Cancelled
        public string Notes { get; set; }

        // --- İlişkiler (Navigation Properties) ---

        // Bu randevu hangi hayvana ait?
        public int AnimalId { get; set; } // Foreign Key
        public virtual Animal? Animal { get; set; }

        // Bu randevuda birden fazla tedavi uygulanabilir
        public virtual ICollection<Treatment>? Treatments { get; set; }

        // Bu randevunun bir tane ödemesi olabilir
        public virtual Payment? Payment { get; set; }
    }
}
