using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using VeterinaryClinic.DataAccess;
using VeterinaryClinic.Entities;

namespace VeterinaryClinic.Business
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public void CreateAppointment(Appointment appointment)
        {
            var existing = _unitOfWork.AppointmentRepository.Find(
                a => a.AnimalId == appointment.AnimalId && a.Date == appointment.Date
            );

            if (existing.Any())
            {
                throw new Exception("Bu hayvanın bu saatte zaten bir randevusu var.");
            }
            _unitOfWork.AppointmentRepository.Add(appointment);
            _unitOfWork.Save();
        }

        public Appointment GetAppointmentById(int id)
        {
            return _unitOfWork.AppointmentRepository.GetById(id);
        }

        // BU ZATEN DOĞRUYDU:
        public IEnumerable<Appointment> GetAppointmentsByAnimalId(int animalId)
        {
            // Git randevuları bul, AMA pakete 'Animal' (hayvan) nesnesini de DAHİL ET (Include).
            return _unitOfWork.AppointmentRepository.Find(a => a.AnimalId == animalId)
                                                    .Include(a => a.Animal)
                                                    .ToList();
        }

        // --- DÜZELTME BURADA ---
        public IEnumerable<Appointment> GetAppointmentsByOwnerId(int ownerId)
        {
            var animals = _unitOfWork.AnimalRepository.Find(a => a.OwnerId == ownerId);
            var animalIds = animals.Select(a => a.Id).ToList();

            // O son satıra da 'Include' ekliyoruz
            return _unitOfWork.AppointmentRepository.Find(app => animalIds.Contains(app.AnimalId))
                                                    .Include(a => a.Animal) // Bunu ekledik
                                                    .ToList(); // Bunu ekledik
        }
        // --- DÜZELTME BİTTİ ---

        public void UpdateAppointment(Appointment appointmentFromUI)
        {
            // 1. "Tepsi"yi (UnitOfWork) aç ve o 'Repository'i kullanarak
            //    veritabanından *gerçek* randevuyu 'Id' ile bul.
            var existingAppointment = _unitOfWork.AppointmentRepository.GetById(appointmentFromUI.Id);

            // 2. Veritabanında böyle bir kayıt varsa...
            if (existingAppointment != null)
            {
                // 3. SADECE UI'dan gelen 'Status' bilgisini al, 
                //    gerçek kaydın üzerine yaz.
                existingAppointment.Status = appointmentFromUI.Status;

                // (İleride "Notlar"ı veya "Tarih"i de güncellemek istersek
                //  onları da buraya ekleriz)
                // existingAppointment.Notes = appointmentFromUI.Notes;

                // 4. 'Repository.Update()' metodunu çağırmaya GEREK YOK.
                //    Çünkü 'existingAppointment' nesnesini zaten veritabanından (Context) çektik,
                //    o şu an "takip ediliyor".
                //    Sadece "Kaydet" dememiz yeterli.
                _unitOfWork.Save();
            }
            // Eğer 'existingAppointment' null ise (ki olmamalı),
            // hiçbir şey yapma, hata da verme.
        }


        public IEnumerable<Appointment> GetAllAppointments()
        {           
            return _unitOfWork.AppointmentRepository.Find(a => true)
                                                    .Include(a => a.Animal)
                                                    .ToList();
        }

    }
}