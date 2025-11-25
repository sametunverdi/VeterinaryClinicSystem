using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business;
using VeterinaryClinic.Entities;
using Microsoft.AspNetCore.Authorization;
using System;

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IReportService _reportService; // <-- YENİ EKLENDİ

        // Constructor'a ReportService'i de ekledik
        public AppointmentsController(IAppointmentService appointmentService, IReportService reportService)
        {
            _appointmentService = appointmentService;
            _reportService = reportService;
        }

        // ... (Diğer metotlar aynen kalıyor: GetAppointmentsByAnimal, Create, Update vb...)
        // Yer kaplamasın diye onları buraya tekrar yazmıyorum ama senin dosyanın içinde durmalılar.
        // Sadece YENİ ekleyeceğimiz metodu ve Constructor değişikliğini yapman yeterli.
        // KARIŞIKLIK OLMASIN DİYE TAMAMINI AŞAĞIYA YAZIYORUM:

        [HttpGet("animal/{animalId}")]
        public IActionResult GetAppointmentsByAnimal(int animalId)
        {
            var appointments = _appointmentService.GetAppointmentsByAnimalId(animalId);
            return Ok(appointments);
        }

        [HttpGet("owner/{ownerId}")]
        public IActionResult GetAppointmentsByOwner(int ownerId)
        {
            var appointments = _appointmentService.GetAppointmentsByOwnerId(ownerId);
            return Ok(appointments);
        }

        [HttpGet("{id}")]
        public IActionResult GetAppointment(int id)
        {
            var appointment = _appointmentService.GetAppointmentById(id);
            if (appointment == null) return NotFound();
            return Ok(appointment);
        }

        [HttpPost]
        public IActionResult CreateAppointment(Appointment appointment)
        {
            try
            {
                _appointmentService.CreateAppointment(appointment);
                return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateAppointment(int id, Appointment appointment)
        {
            if (id != appointment.Id) return BadRequest("ID uyuşmazlığı");
            _appointmentService.UpdateAppointment(appointment);
            return NoContent();
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var appointments = _appointmentService.GetAllAppointments();
            return Ok(appointments);
        }

        // --- YENİ RAPOR KAPISI ---
        // GET: api/appointments/report
        [HttpGet("report")]
        public IActionResult GetPdfReport()
        {
            // 1. Tüm randevuları çek
            var appointments = _appointmentService.GetAllAppointments(); // (Şimdilik hepsini alıyoruz)

            // 2. PDF oluştur
            var pdfBytes = _reportService.GenerateAppointmentsPdf(appointments.ToList());

            // 3. Dosya olarak geri döndür
            return File(pdfBytes, "application/pdf", "randevu_raporu.pdf");
        }
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboardStats()
        {
            // Servisten istatistikleri iste ve UI'a gönder
            var stats = await _reportService.GetDashboardStatsAsync();
            return Ok(stats);
        }
    }
}