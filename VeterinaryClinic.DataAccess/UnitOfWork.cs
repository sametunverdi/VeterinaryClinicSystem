using VeterinaryClinic.Entities;

namespace VeterinaryClinic.DataAccess
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly VeterinaryClinicContext _context;

        public IGenericRepository<User> UserRepository { get; private set; }
        public IGenericRepository<Animal> AnimalRepository { get; private set; }
        public IGenericRepository<Appointment> AppointmentRepository { get; private set; }
        public IGenericRepository<Treatment> TreatmentRepository { get; private set; }
        public IGenericRepository<Payment> PaymentRepository { get; private set; }
        public IGenericRepository<WeatherInfo> WeatherInfoRepository { get; private set; }

        public UnitOfWork(VeterinaryClinicContext context)
        {
            _context = context;
           
            UserRepository = new GenericRepository<User>(_context);
            AnimalRepository = new GenericRepository<Animal>(_context);
            AppointmentRepository = new GenericRepository<Appointment>(_context);
            TreatmentRepository = new GenericRepository<Treatment>(_context);
            PaymentRepository = new GenericRepository<Payment>(_context);
            WeatherInfoRepository = new GenericRepository<WeatherInfo>(_context);
        }

        public int Save()
        {
            return _context.SaveChanges();
        }

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}