using VeterinaryClinic.Entities;
using VeterinaryClinic.DataAccess;
using System.Linq;

namespace VeterinaryClinic.Business
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void CreatePayment(Payment payment)
        {
            var existing = _unitOfWork.PaymentRepository.Find(p => p.AppointmentId == payment.AppointmentId);
            if (existing.Any())
            {
                throw new Exception("Bu randevu için zaten bir ödeme mevcut.");
            }

            payment.PaymentDate = System.DateTime.Now;
            _unitOfWork.PaymentRepository.Add(payment);
            _unitOfWork.Save();
        }

        public Payment GetPaymentByAppointmentId(int appointmentId)
        {
            return _unitOfWork.PaymentRepository.Find(p => p.AppointmentId == appointmentId).FirstOrDefault();
        }
    }
}