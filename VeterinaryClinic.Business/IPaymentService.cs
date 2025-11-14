using VeterinaryClinic.Entities;

namespace VeterinaryClinic.Business
{
    public interface IPaymentService
    {
        void CreatePayment(Payment payment);
        Payment GetPaymentByAppointmentId(int appointmentId);
    }
}