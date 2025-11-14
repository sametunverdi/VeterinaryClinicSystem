using VeterinaryClinic.Entities;

namespace VeterinaryClinic.DataAccess
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<User> UserRepository { get; }
        IGenericRepository<Animal> AnimalRepository { get; }
        IGenericRepository<Appointment> AppointmentRepository { get; }
        IGenericRepository<Treatment> TreatmentRepository { get; }
        IGenericRepository<Payment> PaymentRepository { get; }
        IGenericRepository<WeatherInfo> WeatherInfoRepository { get; }
        int Save();
    }
}