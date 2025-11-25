# 🐾 Veteriner Klinik Yönetim Sistemi (Veterinary Clinic Management System)

![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet) ![Blazor](https://img.shields.io/badge/Blazor-Server-512BD4?style=flat&logo=blazor) ![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-green) ![License](https://img.shields.io/badge/License-MIT-orange)

Modern veteriner kliniklerinin dijitalleşme sürecini yönetmek için geliştirilmiş; randevu takibi, hasta yönetimi, finansal raporlama ve dış servis entegrasyonlarını içeren kapsamlı, **Katmanlı Mimari** prensiplerine uygun bir web uygulamasıdır.

---

## 📸 Proje Ekran Görüntüleri

Bu proje, **Yönetici (Admin)** ve **Müşteri (Customer)** olmak üzere iki farklı arayüze ve yetkilendirme sistemine sahiptir.

### 1. Yönetim Paneli (Dashboard)
Klinik genel durumunu (Toplam hasta, bekleyen randevular, tahmini kazanç) ve anlık hava durumunu gösteren ana ekran.

<img width="1913" height="912" alt="Ekran görüntüsü 2025-11-25 084254" src="https://github.com/user-attachments/assets/18725f78-4f87-4b94-a095-beb6908c9556" />

*(Kartlar responsive olarak tasarlanmıştır ve veriler canlı olarak API'den çekilir)*

### 2. Güvenli Giriş Ekranı
JWT Token ve Identity altyapısı ile korunan, modern tasarımlı giriş sayfası.

<img width="1915" height="910" alt="Ekran görüntüsü 2025-11-25 084243" src="https://github.com/user-attachments/assets/b5390480-033c-461f-8b1c-5d6340f58f53" />


### 3. Randevu Yönetimi & PDF Raporlama
Yöneticilerin randevuları onaylayıp iptal edebildiği ve listeyi **PDF** olarak indirebildiği yönetim paneli.

<img width="1909" height="910" alt="Ekran görüntüsü 2025-11-25 084335" src="https://github.com/user-attachments/assets/7552be2f-d67e-471f-a1d3-de2f65d18618" />


### 4. Müşteri Paneli (Kullanıcı Ekranları)
Müşterilerin kendi hayvanlarını yönetebildiği ve randevu alabildiği arayüzler.

| Yeni Hayvan Ekleme | Randevularım | Randevu Alma Ekranı |
| :---: | :---: | :---: |
|  <img width="1914" height="910" alt="Ekran görüntüsü 2025-11-25 084306" src="https://github.com/user-attachments/assets/bf342054-25ae-412b-81eb-7aab9f67f1b2" /> | <img width="1915" height="913" alt="Ekran görüntüsü 2025-11-25 084315" src="https://github.com/user-attachments/assets/e0d47b57-c132-4e6f-9e65-965f8fb27f87" /> | <img width="1911" height="910" alt="Ekran görüntüsü 2025-11-25 084324" src="https://github.com/user-attachments/assets/d1925a58-62a1-4e24-b8f8-4e2229ae64bb" />  |  


  

*(Kullanıcılar bu ekranlardan kendi evcil hayvanlarını sisteme kaydedebilir ve veteriner müsaitliğine göre randevu oluşturabilirler)*

---

## 🚀 Proje Hakkında ve Özellikler

Bu sistem, **.NET 8** ve **Blazor Server** kullanılarak, **Clean Architecture (Temiz Mimari)** yapısında geliştirilmiştir. Güvenlik, performans ve sürdürülebilirlik ön planda tutulmuştur.

### 🎯 Temel Fonksiyonlar

* **🔐 Rol Bazlı Güvenlik (RBAC):**
    * **Yönetici:** Tüm randevuları yönetir, müşteri listelerini görür, onay/iptal işlemleri yapar.
    * **Müşteri:** Sadece kendi hayvanlarını ekleyebilir ve kendi randevularını görür.
* **📅 Akıllı Randevu Sistemi:** Müşteriler hayvanları için randevu talep eder, yöneticiler bu talepleri yönetir.
* **🐾 Hasta (Hayvan) Kaydı:** Müşteriler evcil hayvanlarını sisteme (Tür, Cins, Yaş bilgileriyle) kaydedebilir.
* **📄 Raporlama Modülü:** `QuestPDF` kütüphanesi kullanılarak, randevu listeleri profesyonel PDF formatında dışa aktarılır.
* **🌤️ Hava Durumu Entegrasyonu:** `OpenWeatherMap API` kullanılarak kliniğin bulunduğu şehrin anlık hava durumu bilgisi Dashboard'da gösterilir.
* **📊 Dinamik İstatistikler:** Ana sayfadaki veriler (Hayvan sayısı, kazanç vb.) veritabanından anlık olarak hesaplanır.

---

## 🛠️ Teknolojiler ve Mimari

Proje, endüstri standardı **N-Tier (5 Katmanlı) Mimari** üzerine inşa edilmiştir. Bu yapı, projenin geliştirilebilirliğini ve bakımını kolaylaştırır.



[Image of Clean Architecture Diagram]


| Katman | Teknoloji / Görev |
| :--- | :--- |
| **VeterinaryClinic.UI** | **Blazor Server** (Frontend), Bootstrap 5, SB Admin 2 Teması |
| **VeterinaryClinic.API** | **ASP.NET Core Web API** (.NET 8), JWT Authentication, Swagger |
| **VeterinaryClinic.Business** | İş Mantığı, DTO Dönüşümleri, Validasyonlar, External Services |
| **VeterinaryClinic.DataAccess** | **Entity Framework Core 8** (Code First), Repository Pattern, Unit of Work |
| **VeterinaryClinic.Entities** | Veritabanı Modelleri ve İlişkiler (POCO Classes) |

**Kullanılan Kütüphaneler:**
* `QuestPDF` (Raporlama)
* `Blazored.LocalStorage` (Token Yönetimi)
* `Microsoft.AspNetCore.Identity` (Üyelik Sistemi)
* `Serilog` (Loglama)

---

## 📂 Proje Klasör Yapısı

```bash
VeterinaryClinicSystem/
├── src/
│   ├── VeterinaryClinic.API        # REST API (Motor)
│   ├── VeterinaryClinic.UI         # Arayüz (Kaporta)
│   ├── VeterinaryClinic.Business   # Servisler (AuthService, ReportService...)
│   ├── VeterinaryClinic.DataAccess # Veritabanı İşlemleri (Migrations)
│   └── VeterinaryClinic.Entities   # Veri Modelleri (User, Animal, Appointment)
└── README.md
