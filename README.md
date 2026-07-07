# 🚀 Softito 2026 — Backend ASP.NET Core Projeleri

Bu repo, Softito 2026 eğitim sürecinde geliştirilen **9 adet ASP.NET Core** projesini içermektedir. Her proje, bir öncekinin üzerine yeni bir teknoloji veya mimari yaklaşım ekleyerek ilerlemektedir.

---

## 📁 Proje Listesi

### 📗 Proje 1 — BorrowBookManager
**Teknoloji:** ASP.NET Core MVC · EF Core Code-First · SQL Server

Kitap ödünç alma yönetim sistemi. Code-First yaklaşımıyla veritabanı şeması oluşturulmuş; ödünç işlemleri, üyeler ve kitaplar için tam CRUD desteği sağlanmıştır. Raporlama sayfasında LINQ sorgulamalarıyla özet istatistikler sunulur ve bu veriler **Excel** ile **PDF** formatında indirilebilir.

**Öne Çıkan Özellikler:**
- EF Core Code-First & Migration
- LINQ tabanlı raporlama
- EPPlus ile Excel, QuestPDF ile PDF çıktısı

---

### 📘 Proje 2 — FarmManagement
**Teknoloji:** ASP.NET Core MVC · EF Core Db-First · ASP.NET Core Identity · SQL Server

Çiftlik yönetim sistemi. Mevcut bir veritabanından Db-First yaklaşımıyla scaffold edilen modeller üzerine kurulmuştur. ASP.NET Core Identity ile kullanıcı **kayıt ve giriş** sistemi entegre edilmiş; hayvan, ürün ve işletme kayıtları CRUD ile yönetilmektedir. Raporlama sayfasından **Excel** ve **PDF** çıktısı alınabilir.

**Öne Çıkan Özellikler:**
- EF Core Db-First & Scaffold
- ASP.NET Core Identity (Login / Register)
- EPPlus ile Excel, QuestPDF ile PDF çıktısı
- Rapor sayfası

---

### 📙 Proje 3 — OnlineLectureManagement
**Teknoloji:** ASP.NET Core MVC · EF Core Code-First · N-Katmanlı Mimari · SQL Server

Çevrimiçi ders yönetim sistemi. Proje; **Presentation**, **Business**, **DataAccess** ve **Entity** katmanlarına ayrılmış N-katmanlı mimariyle geliştirilmiştir. Dersler, eğitmenler ve kategoriler için arama destekli CRUD sağlanmış; Identity tabanlı **Login/Register** sistemi eklenmiştir. Raporlar sayfasından **Excel** ve **PDF** indirilebilir.

**Öne Çıkan Özellikler:**
- N-Katmanlı Mimari (4 katman)
- EF Core Code-First
- Arama / filtreleme
- Login / Register (Identity)
- Excel & PDF çıktısı
- Rapor sayfası

---

### 📕 Proje 4 — RazorPagePractice
**Teknoloji:** ASP.NET Core Razor Pages · ADO.NET · SQL Server

Film veritabanı uygulaması. Razor Pages modeli kullanılarak ve veritabanı erişimi için düşük seviyeli **ADO.NET** ile kurulmuştur. Sayfa tabanlı CRUD, başlık/yönetmen bazında arama ve cookie tabanlı **Login/Register** sistemi içermektedir. Raporlar sayfasından **Excel** ve **PDF** çıktısı alınabilir.

**Öne Çıkan Özellikler:**
- ASP.NET Core Razor Pages
- ADO.NET (SqlConnection / SqlCommand)
- Cookie Authentication ile Login / Register
- Arama filtresi
- Excel & PDF çıktısı

---

### 🛒 Proje 5 — NeGiysem
**Teknoloji:** ASP.NET Core MVC · EF Core · AJAX · SQL Server

Giyim e-ticaret kataloğu. Ürün listesi ve sepet işlemleri sayfayı yenilemeden **AJAX** ile gerçekleştirilmektedir. Ürün, kategori ve sipariş için CRUD desteği mevcuttur. Raporlar sayfasında sipariş istatistikleri özetlenir; **Excel** ve **PDF** indirme seçenekleri sunulur.

**Öne Çıkan Özellikler:**
- AJAX tabanlı CRUD (fetch API)
- EF Core
- Raporlama sayfası
- Excel & PDF çıktısı

---

### 🎬 Proje 6 — Setflix (API + MVC)
**Teknoloji:** ASP.NET Core Web API · ASP.NET Core MVC · EF Core · SQL Server

Netflix benzeri film platformu. **İki ayrı proje**: Web API sunucu tarafı veriye sahipken, MVC istemci tarafı tüm işlemleri HTTP üzerinden API'ye yönlendirir. Identity tabanlı **Login/Register**, film arama ve raporlama ekranından **Excel** ve **PDF** çıktısı alınabilir.

**Öne Çıkan Özellikler:**
- Ayrı API & MVC projeleri
- EF Core
- HttpClient ile API tüketimi
- Login / Register (Identity)
- Arama filtresi
- Excel & PDF çıktısı
- Rapor sayfası

---

### 🧙 Proje 7 — Dapper MagicShop
**Teknoloji:** ASP.NET Core MVC · Dapper · Stored Procedure · ADO.NET · SQL Server

Sihir malzemeleri mağazası. ORM olarak **Dapper** ve veritabanı mantığı için **Stored Procedure** kullanılarak geliştirilmiştir. Ürün, kategori ve atölye yönetimi CRUD işlemleri Dapper üzerinden çalıştırılır. Admin rapor panelinden **Excel** ve **PDF** çıktısı alınabilir.

**Öne Çıkan Özellikler:**
- Dapper + Stored Procedure
- ADO.NET
- Login / Register
- Arama
- Excel & PDF çıktısı
- Rapor sayfası

---

### 📋 Proje 8 — SubscriptionSystem (API + MVC + Dapper)
**Teknoloji:** ASP.NET Core Web API · ASP.NET Core MVC · Dapper · Stored Procedure · SQL Server

Abonelik yönetim sistemi. **İki ayrı proje**: API katmanı **Dapper + Stored Procedure** kombinasyonuyla veritabanı işlemlerini yönetir; MVC istemcisi ise **HttpClient** aracılığıyla API'yi tüketir. Müşteri ve abonelik CRUD'ına ek olarak arama filtresi, Dapper tabanlı **Login/Register** ve raporlar sayfasından **Excel/PDF** indirme desteği içerir.

**Öne Çıkan Özellikler:**
- Ayrı API & MVC projeleri
- Dapper + Stored Procedure
- HttpClient ile API tüketimi
- Cookie Authentication (Dapper tabanlı kullanıcı yönetimi)
- Müşteri & Abonelik CRUD + Arama
- Excel & PDF çıktısı
- Rapor sayfası

---

### 🎮 Proje 9 — StreamGamePlatform
**Teknoloji:** ASP.NET Core MVC · EF Core · N-Katmanlı Mimari · Repository Pattern · Unit of Work · Identity · SQL Server

Steam benzeri oyun dağıtım platformu. Proje üç katmana ayrılmıştır: **Model**, **Data** (Repository + Unit of Work) ve **Web** (Presentation). Admin panelinde oyun ve kategori yönetimi, kullanıcı panelinde mağaza, kütüphane, profil ve oyun inceleme ekranları bulunmaktadır. Identity ile **Login/Register**; Admin raporlar sayfasında 10 farklı LINQ sorgusu (GroupBy, Sum, Max, Min, Any, All, Distinct vb.) ve **Excel/PDF** çıktısı içerir.

**Öne Çıkan Özellikler:**
- N-Katmanlı Mimari
- Generic Repository Pattern + Unit of Work
- EF Core Code-First + Identity
- Admin & User alanı (Areas)
- Oyun arama & kütüphane sistemi
- 10 farklı LINQ operatörü ile raporlama
- Excel & PDF çıktısı
- Rapor sayfası

---

## 🛠 Kullanılan Teknolojiler

| Teknoloji | Kullanıldığı Projeler |
|---|---|
| ASP.NET Core MVC | Tüm projeler |
| ASP.NET Core Razor Pages | Proje 4 |
| EF Core Code-First | 1, 3, 5, 9 |
| EF Core Db-First | 2 |
| ASP.NET Core Identity | 2, 3, 6, 9 |
| ADO.NET | 4, 7 |
| Dapper + Stored Procedure | 7, 8 |
| Web API + MVC (Ayrı projeler) | 6, 8 |
| N-Katmanlı Mimari | 3, 9 |
| Repository + Unit of Work | 9 |
| AJAX | 5 |
| EPPlus (Excel) | Tüm projeler |
| QuestPDF (PDF) | Tüm projeler |

## ⚙️ Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server / LocalDB
- Visual Studio 2022+ veya VS Code

## 🚀 Çalıştırma

Her proje kendi klasöründe bağımsız olarak çalıştırılabilir:

```bash
cd proje_X/<ProjectName>
dotnet run
```

> Proje 6 ve Proje 8 için API ve MVC projelerinin **aynı anda** çalışması gerekmektedir. Önce API'yi, ardından MVC'yi başlatın.
