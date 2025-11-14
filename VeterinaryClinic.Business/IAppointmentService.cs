using VeterinaryClinic.Entities;
using System.Collections.Generic;

namespace VeterinaryClinic.Business
{
    public interface IAppointmentService
    {
        IEnumerable<Appointment> GetAppointmentsByAnimalId(int animalId);

        IEnumerable<Appointment> GetAppointmentsByOwnerId(int ownerId);
        Appointment GetAppointmentById(int id);

        void CreateAppointment(Appointment appointment);
        void UpdateAppointment(Appointment appointment);

        IEnumerable<Appointment> GetAllAppointments();
    }
}