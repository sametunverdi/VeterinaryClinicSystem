using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business; 
using VeterinaryClinic.Entities; 

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")] // Adres: api/treatments
    [ApiController]
    public class TreatmentsController : ControllerBase
    {
        private readonly ITreatmentService _treatmentService;

        public TreatmentsController(ITreatmentService treatmentService)
        {
            _treatmentService = treatmentService;
        }

        // POST: api/treatments
        // Yeni bir tedavi oluştur (ve bir randevuya bağla)
        // [FromBody] Treatment nesnesi hem 'AppointmentId' hem de 
        // 'Cost', 'Notes' gibi bilgileri içermeli.
        [HttpPost]
        public IActionResult AddTreatment(Treatment treatment)
        {
            try
            {
                // Not: Servisimiz 'appointmentId' ve 'treatment' ayrı istiyordu.
                // Controller'ı basitleştirmek için servisi değiştirebiliriz
                // VEYA servise uyabiliriz. Şimdilik servise uyalım.
                // Ama en temizi, servise direkt 'treatment' nesnesini vermektir.
                // Şimdilik 'AddTreatmentToAppointment' metodunu kullanıyoruz.

                _treatmentService.AddTreatmentToAppointment(treatment.AppointmentId, treatment);
                return Ok(treatment); // 200 OK
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message); // 400 Hata
            }
        }

        // PUT: api/treatments/2
        // 2 ID'li tedaviyi güncelle
        [HttpPut("{id}")]
        public IActionResult UpdateTreatment(int id, Treatment treatment)
        {
            if (id != treatment.Id)
            {
                return BadRequest("ID uyuşmazlığı");
            }
            _treatmentService.UpdateTreatment(treatment);
            return NoContent(); // 204
        }

        // DELETE: api/treatments/2
        // 2 ID'li tedaviyi sil
        [HttpDelete("{id}")]
        public IActionResult DeleteTreatment(int id)
        {
            _treatmentService.DeleteTreatment(id);
            return NoContent(); // 204
        }
    }
}