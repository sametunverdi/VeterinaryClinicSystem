using Microsoft.AspNetCore.Mvc;
using VeterinaryClinic.Business; // IPaymentService
using VeterinaryClinic.Entities; // Payment

namespace VeterinaryClinic.API.Controllers
{
    [Route("api/[controller]")] // Adres: api/payments
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET: api/payments/appointment/5
        // 5 ID'li randevunun ödemesini getir
        [HttpGet("appointment/{appointmentId}")]
        public IActionResult GetPaymentForAppointment(int appointmentId)
        {
            var payment = _paymentService.GetPaymentByAppointmentId(appointmentId);
            if (payment == null)
            {
                return NotFound(); // 404
            }
            return Ok(payment); // 200
        }

        // POST: api/payments
        // Yeni bir ödeme oluştur
        [HttpPost]
        public IActionResult CreatePayment(Payment payment)
        {
            try
            {
                _paymentService.CreatePayment(payment);
                return Ok(payment);
            }
            catch (Exception ex)
            {
                // "Bu randevu zaten ödenmiş" hatası
                return BadRequest(ex.Message); // 400
            }
        }
    }
}