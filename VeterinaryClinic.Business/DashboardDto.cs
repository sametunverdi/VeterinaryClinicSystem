namespace VeterinaryClinic.Business
{
    public class DashboardDto
    {
        public int TotalAnimals { get; set; }        // Toplam Hayvan
        public int PendingAppointments { get; set; } // Bekleyen Randevu
        public decimal TotalEarnings { get; set; }   // Toplam Kazanç
    }
}