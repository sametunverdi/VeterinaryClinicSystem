using VeterinaryClinic.Entities;

namespace VeterinaryClinic.Business
{
    public interface ITreatmentService
    {
        void AddTreatmentToAppointment(int appointmentId, Treatment treatment);
        void UpdateTreatment(Treatment treatment);
        void DeleteTreatment(int treatmentId);
    }
}