using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VeterinaryClinic.DataAccess;
using VeterinaryClinic.Entities;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace VeterinaryClinic.Business
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;

        // Constructor'a UnitOfWork ekledik ki veritabanına erişebilsin
        public ReportService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // --- İSTATİSTİKLERİ HESAPLAYAN YENİ METOT ---
        public async Task<DashboardDto> GetDashboardStatsAsync()
        {
            var dto = new DashboardDto();

            // 1. Toplam Hayvan Sayısı
            var animals = _unitOfWork.AnimalRepository.GetAll();
            dto.TotalAnimals = animals.Count();

            // 2. Bekleyen ("Scheduled") Randevular
            // (Not: IQueryable hatası almamak için önce listeyi çekip sonra sayıyoruz, en garantisi)
            var appointments = _unitOfWork.AppointmentRepository.Find(a => a.Status == "Scheduled");
            dto.PendingAppointments = appointments.Count();

            // 3. Toplam Kazanç
            // Basitlik olsun diye: "Completed" (Tamamlanmış) randevu sayısı x 500 TL diyelim.
            var completedApps = _unitOfWork.AppointmentRepository.Find(a => a.Status == "Completed");
            dto.TotalEarnings = completedApps.Count() * 500;

            return await Task.FromResult(dto);
        }

        // --- PDF METODU (AYNEN KORUNDU) ---
        public byte[] GenerateAppointmentsPdf(List<Appointment> appointments)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Text("Randevu Raporu").SemiBold().FontSize(20).FontColor(Colors.Blue.Medium);

                    page.Content().PaddingVertical(1, Unit.Centimetre).Table(table =>
                    {
                        table.ColumnsDefinition(columns => {
                            columns.RelativeColumn(); columns.RelativeColumn(); columns.RelativeColumn();
                        });

                        table.Header(header => {
                            header.Cell().Text("Tarih").SemiBold();
                            header.Cell().Text("Hayvan").SemiBold();
                            header.Cell().Text("Durum").SemiBold();
                        });

                        foreach (var item in appointments)
                        {
                            table.Cell().Text(item.Date.ToString("g"));
                            table.Cell().Text(item.Animal?.Name ?? "-");
                            table.Cell().Text(item.Status);
                        }
                    });
                });
            });
            return document.GeneratePdf();
        }
    }
}