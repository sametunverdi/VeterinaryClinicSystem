using System.Collections.Generic;
using System.Threading.Tasks; // <-- Bu eklendi
using VeterinaryClinic.Entities;

namespace VeterinaryClinic.Business
{
    public interface IReportService
    {
        byte[] GenerateAppointmentsPdf(List<Appointment> appointments);

        // --- YENİ EKLENEN METOT ---
        Task<DashboardDto> GetDashboardStatsAsync();
    }
}