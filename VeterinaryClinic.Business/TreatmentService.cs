using VeterinaryClinic.Entities;
using VeterinaryClinic.DataAccess;
using System.Linq;

namespace VeterinaryClinic.Business
{
    public class TreatmentService : ITreatmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TreatmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void AddTreatmentToAppointment(int appointmentId, Treatment treatment)
        {
            var appointment = _unitOfWork.AppointmentRepository.GetById(appointmentId);
            if (appointment == null)
            {
                throw new Exception("Tedavi eklenecek randevu bulunamadı.");
            }
            treatment.AppointmentId = appointmentId;

            _unitOfWork.TreatmentRepository.Add(treatment);
            _unitOfWork.Save();
        }

        public void DeleteTreatment(int treatmentId)
        {
            var treatment = _unitOfWork.TreatmentRepository.GetById(treatmentId);
            if (treatment != null)
            {
                _unitOfWork.TreatmentRepository.Remove(treatment);
                _unitOfWork.Save();
            }
        }

        public void UpdateTreatment(Treatment treatment)
        {
            _unitOfWork.TreatmentRepository.Update(treatment);
            _unitOfWork.Save();
        }
    }
}