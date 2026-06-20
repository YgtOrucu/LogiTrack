# 🚢 LogiTrack — Global Lojistik & Kargo Takip Sistemi

<div align="center">

![.NET Core](https://img.shields.io/badge/.NET%20Core-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Dapper](https://img.shields.io/badge/Dapper-ORM-0769AD?style=for-the-badge&logo=nuget&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)
![Razor](https://img.shields.io/badge/Razor-Views-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)

**1.000.000+ satırlık sevkiyat verisini yönetebilen, kurumsal düzeyde küresel kargo takip ve lojistik yönetim sistemi.**

</div>

---


## 📸 Proje Galerisi (Arayüz Tasarımı)

<details>
  <summary><b>🔍 Ekran Görüntülerini İncelemek İçin Tıklayın</b></summary>
  <br>
  <p align="center">
    <img width="100%" alt="Ekran görüntüsü 2026-06-20 182607" src="https://github.com/user-attachments/assets/66c5e3af-03ad-4fe3-96be-935b8cf7d739" />
    <br><br>
    <img width="100%" alt="Ekran görüntüsü 2026-06-20 182633" src="https://github.com/user-attachments/assets/963e02be-a9be-4e40-875b-60594dff051f" />
    <br><br>
    <img width="100%" alt="Ekran görüntüsü 2026-06-20 182642" src="https://github.com/user-attachments/assets/22eea99f-c98e-4ce1-a095-8062319c4680" />
    <br><br>
    <img width="100%" alt="Ekran görüntüsü 2026-06-20 182703" src="https://github.com/user-attachments/assets/865707bd-8b81-45f7-a16d-7a387112bad7" />
    <br><br>
  </p>
</details>

--- 

## 🎯 Proje Hakkında

LogiTrack, **küresel lojistik operasyonlarını** merkezi bir platform üzerinden yönetmek için geliştirilmiş kurumsal bir web uygulamasıdır. SQL Server'da **1 milyonun üzerinde sevkiyat kaydını** yüksek performansla işleyebilmekte; CSV tabanlı toplu veri aktarımı, gelişmiş filtreleme ve gerçek zamanlı operasyon yönetimi sunmaktadır.

---

## ✨ Özellikler

### 📊 Yönetici Panosu (Dashboard)
- **6 KPI Widget** — Toplam Sevkiyat, Dağıtımdaki, Gümrükteki, Geciken, Bugün Eklenen, Toplam Sigorta Bedeli
- Son 10 kargo hareketi özet tablosu
- Gerçek zamanlı istatistik kartları (soft shadow, renk kodlu)

### ⚙️ Operasyon Merkezi (CRUD)
- Tam şema destekli **yeni kargo ekleme formu** (16 alan, 2 sütunlu düzen)
- Sayfa yenilenmeden açılan **Bootstrap Modal** ile satır içi güncelleme
- `data-*` attribute tabanlı otomatik form doldurma (JavaScript)
- Operasyonel kayıt tablosu ile Güncelle / Sil işlemleri

### 📦 Kargo Listesi & Filtreleme
- **Gelişmiş 4'lü filtre paneli** — Takip No, Kargo Durumu, Kaynak Ülke, Taşıma Türü
- Aktif filtre etiketleri (chip sistemi)
- Renkli Bootstrap badge'leri ile durum gösterimi
- **Dapper OFFSET-FETCH** tabanlı yüksek performanslı sayfalama

### 📥 Büyük Veri (Bulk Import)
- Header'dan erişilebilen **sürükle & bırak** CSV yükleme alanı
- `SqlBulkCopy` ile **500 MB'a kadar** toplu veri aktarımı
- **10.000'er satırlık chunk** sistemi — kesintisiz, bellek dostu
- Duplicate `TrackingNumber` kontrolü — çakışan kayıtları atlayarak devam eder
- Başarı / hata bildirimleri (`TempData` ile)

---

## 🛠 Teknoloji Stack

| Katman | Teknoloji |
|---|---|
| **Backend** | ASP.NET Core 8.0, Razor Views |
| **Veritabanı** | Microsoft SQL Server 2022 |
| **ORM / Data Access** | Dapper, ADO.NET, SqlBulkCopy |
| **Frontend** | Bootstrap 5.3, FontAwesome 6, Poppins (Google Fonts) |
| **CSV İşleme** | CsvHelper |
| **Mimari** | MVC, Repository Pattern, DTO Pattern |
| **Güvenlik** | Anti-Forgery Token, Model Validation |

---

## 🏗 Mimari

```
LogiTrack/
├── Controllers/
│   ├── DashboardController.cs
│   ├── OperationController.cs
│   └── ShipmentsController.cs      ← BulkImport action dahil
│
├── Models/
│   └── DTOs/
│       ├── DashboardViewModel.cs   ← DashboardSummaryDto içerir
│       ├── ShipmentCrudDto.cs      ← Ekleme/Güncelleme formu
│       └── ShipmentListDto.cs      ← Listeleme + PagedResult<T>
│
├── Services/
│   └── CsvImportService.cs         ← Chunk tabanlı SqlBulkCopy
│
├── Context/
│   └── LogiTrackContext.cs         ← Dapper bağlantı yöneticisi
│
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml          ← Sidebar + Header + Bulk Import UI
│   ├── Dashboard/
│   │   └── Index.cshtml
│   ├── Operation/
│   │   └── Index.cshtml            ← Form + Tablo + Modal
│   └── Shipments/
│       └── Index.cshtml            ← Filtre + Tablo + Pagination
│
└── CsvGenerator/                   ← Bağımsız Console uygulaması
    └── Program.cs                  ← 1M satır test verisi üreteci
```

### CSV → SQL Veri Akışı

```
CSV Dosyası (≤500 MB)
    │
    ▼
_Layout.cshtml  →  ShipmentsController.BulkImport()
    │
    ▼
CsvImportService.ImportAsync(Stream)
    │
    ├── CsvReader ile başlık okunur
    ├── SQL'deki mevcut TrackingNumber'lar HashSet'e alınır
    │
    └── [10.000 satırlık döngü]
            │
            ├── Duplicate kontrolü → varsa atla
            ├── DataTable'a ekle
            └── SqlBulkCopy.WriteToServerAsync(table)
                    │
                    ▼
            [dbo].[Shipments] — SQL Server
```

---

## 📥 Büyük Veri İçe Aktarma

### Test Verisi Üretme (1 Milyon Satır)

```bash
cd CsvGenerator
dotnet run -c Release
```

Yaklaşık **20-30 saniyede** `shipments_1m.csv` dosyası üretilir (~140 MB).

### CSV Formatı

Dosyanın ilk satırı aşağıdaki başlıkları içermelidir:

```
SenderName,SenderEmail,OriginCountry,ReceiverName,ReceiverPhone,
DestinationCountry,TrackingNumber,TransportType,Weight,CargoStatus,
Description,EstimatedDelivery,InsuranceValue,CreatedDate
```

> **Not:** `IsDeleted` kolonu CSV'de bulunmaz; SQL Server `DEFAULT (0)` ile otomatik doldurur.

### Yükleme Süreci

1. Arayüzde Header kısmındaki **"Büyük Veri (CSV) Yükle"** alanına tıkla veya sürükle & bırak
2. **"İçe Aktar"** butonuna tıkla
3. Sistem 10.000'er satırlık chunk'larla veriyi SQL'e aktarır
4. Tamamlandığında başarı bildirimi görüntülenir

---

## 📈 Performans

| Metrik | Değer |
|---|---|
| Test veri seti | 1.000.000 satır |
| CSV dosya boyutu | ~140 MB |
| Bulk import süresi | ~45-90 saniye |
| Chunk boyutu | 10.000 satır |
| SqlBulkCopy batch | 5.000 satır |
| Sayfalama yöntemi | Dapper OFFSET-FETCH |
| Sayfa başı kayıt | 20 |

### Önerilen İndeksler

1 milyonun üzerinde kayıt için aşağıdaki indekslerin oluşturulması şiddetle önerilir:

```sql
-- Filtreleme sorguları için
CREATE INDEX IX_Shipments_CargoStatus ON [dbo].[Shipments] (CargoStatus, IsDeleted);

-- Dashboard COUNT sorguları için
CREATE INDEX IX_Shipments_CreatedDate ON [dbo].[Shipments] (CreatedDate DESC) INCLUDE (CargoStatus);

-- Unique constraint (zaten var)
-- UNIQUE INDEX on TrackingNumber
```

---

## 🎨 UI/UX Standartları

| Öğe | Değer |
|---|---|
| **Tema** | Açık Mod (Light Mode) |
| **Ana Renk** | `#1a3a5c` — Derin Lojistik Mavisi |
| **Vurgu Rengi** | `#ffbe33` — Canlı Sarı/Turuncu |
| **Font** | Poppins (Google Fonts) |
| **CSS Framework** | Bootstrap 5.3 |
| **İkon Seti** | FontAwesome 6 |
| **Gölge Stili** | Soft Shadow (yumuşak) |

---

<div align="center">
  <sub>⚓ LogiTrack — Global Logistics Management System</sub>
</div>
