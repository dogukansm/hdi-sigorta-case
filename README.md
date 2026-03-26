# HDI Sigorta - Case Study Projesi

Bu projeyi, HDI Sigorta bünyesinde gerçekleştirmeyi hedeflediğim teknik değerlendirme (Case Study) için özel olarak hazırladım. Proje; çok kiracılı (**Multi-tenant**) yapı, sözleşme yönetimi, iş ortağı takibi ve gelişmiş risk analiz süreçlerini kapsayan, modern bir teknoloji yığınıyla (React & .NET) geliştirilmiş uçtan uca bir çözüm sunmaktadır.

## 🏛️ Mimari Yaklaşımım

Geliştirme sürecinde sürdürülebilirliği ve modülerliği ön planda tutan bir yapı kurguladım.

### 1. Backend: .NET Core (N-Tier Clean Architecture)

Backend tarafını, katmanlar arası bağımlılığı (tight coupling) en aza indiren **N-Tier Clean Architecture** prensipleriyle geliştirdim.

*   **HDI.Frameworks.Core**: Tüm projelerde ortak olarak kullanılabilecek `BaseEntity`, `Generic Repository` ve `Unified Results` (başarı/hata sarmalayıcıları) gibi temel bileşenleri burada topladım.
*   **HDI.Frameworks.Entity**: Veritabanı modellerini (Partner, Agreement, Tenant vb.), DTO'ları ve Enum yapılarını burada tanımladım.
*   **HDI.Frameworks.Repository**: Veri erişim katmanıdır. Identity ve uygulama tablolarını yöneten `DataContext` ile somut Repository sınıflarını burada hayata geçirdim.
*   **HDI.Frameworks.Business**: İş mantığının merkezidir. Kontrolcülerin (Controllers) ince ("thin") tutulması için tüm iş süreçlerini buradaki `Management` servislerinde yönettim.
*   **HDI.Services.Api**: Uygulamanın dış dünyaya açılan REST API kapısıdır. JWT tabanlı güvenli erişim ve Swagger dokümantasyonunu kurguladım.

### 2. Frontend: React & TypeScript (Vite)

Yönetim paneli kısmını, modern bir kullanıcı deneyimi sunması için **React 19** ve **TypeScript** kullanarak geliştirdim.

*   **Vite**: Hızlı ve modern bir geliştirme ortamı için tercih ettim.
*   **Routing**: `react-router-dom` ile sayfa geçişlerini ve yetki kontrolünü yönettim.
*   **API Layer**: `axios` kullanarak backend ile iletişimi standartlaştırdığım bir yapı kurdum.
*   **Charts**: Verilerin görselleştirilmesi için `recharts` kütüphanesini tercih ettim.
*   **UI/UX**: `framer-motion` ile akıcı animasyonlar, `lucide-react` ile modern ikon seçimleri yaptım.

## 📁 Proje Klasör Yapısı

```text
src/
├── Frameworks/             # Backend Çerçeve Projeleri
│   ├── Business/           # İş Mantığı (Logic)
│   ├── Core/               # Çekirdek Soyutlamalar (Interfaces, Bases)
│   ├── Entity/             # Data Models & DTOs
│   └── Repository/         # Veritabanı Erişimi (EF Core)
├── Services/
│   └── Api/                # ASP.NET Core API
└── Clients/                # React (Vite) Frontend Uygulaması
```

## 🚀 Öne Çıkan Özellikler

-   **Multi-tenancy**: Kayıtların birbirinden izole edilmesi için Tenant bazlı bir ayrıştırma kurguladım.
-   **Soft Delete**: Kayıtları kalıcı silmek yerine pasife alan güvenli bir yapı kurdum.
-   **Unified Response**: Tüm API yanıtlarının aynı standartta (Code, Message, Data) dönmesini sağladım.
-   **JWT Security**: Rol tabanlı yetkilendirme ve güvenli jeton tabanlı erişim mekanizması ekledim.
-   **N-Tier Clean Architecture**: Katmanlar arası bağımlılığı (tight coupling) en aza indiren esnek bir yapı kurdum.


## 🛠️ Teknik Envanter

### Backend
- .NET 8.0 SDK
- Entity Framework Core (SQL Server)
- ASP.NET Core Identity
- JWT Authentication

### Frontend
- React 19 (TypeScript)
- Vite
- Framer Motion (Animations)
- Recharts (Data Visualization)
- Axios & Lucide Icons

## ⚙️ Nasıl Çalıştırılır?

### Backend
1. `src/Services/HDI.Services.Api/appsettings.json` dosyasındaki SQL Server bağlantı dizgesini kendi ortamınıza göre güncelleyin.
2. `src/` klasöründe `HDI.sln` dosyasını Visual Studio ile açın veya terminalden `dotnet run --project Services/HDI.Services.Api` komutunu çalıştırın.

### Frontend
1. `src/Clients` klasörüne gidin.
2. Bağımlılıkları yükleyin: `npm install`
3. Uygulamayı başlatın: `npm run dev`

### 🔑 Test Giriş Bilgileri

Sisteme erişmek için aşağıdaki varsayılan yönetici hesabını kullanabilirsiniz:
- **E-Posta:** `admin@admin.com`
- **Şifre:** `Password1234!`