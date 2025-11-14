using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business;
using VeterinaryClinic.Entities;
using Microsoft.AspNetCore.Authorization; // [Authorize] için bu satırı ekledim
using System; // Exception için bu satırı ekledim

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }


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
            if (appointment == null)
            {
                return NotFound(); // 404
            }
            return Ok(appointment); // 200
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
            if (id != appointment.Id)
            {
                return BadRequest("ID uyuşmazlığı");
            }

            _appointmentService.UpdateAppointment(appointment);
            return NoContent(); // 204
        }

        // --- YENİ EKLENEN KAPIMIZ BURADA ---
        // GET: api/appointments/all
        // Bu, 'Manager' (Yönetici) rolü için tüm randevuları getirecek
        // [Authorize(Roles = "Manager")] // Şimdilik kapalı, testten sonra açacağız
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var appointments = _appointmentService.GetAllAppointments();
            return Ok(appointments);
        }
        // --- EKLEME SONU ---
    }
}