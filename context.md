# EnYakin360 — Production Context

> Acil ve planlı hizmet ihtiyaçlarını (çekici, vinç, forklift, nakliyat, lastikçi vb.) konum bazlı olarak
> en yakın hizmet sağlayıcıyla buluşturan, komisyonsuz abonelik tabanlı hizmet platformu.

---

## 1. Proje Özeti

| Parametre | Değer |
|---|---|
| **Platform Adı** | EnYakin360 |
| **Amaç** | Müşterilerin üye olmadan (opsiyonel) en yakın hizmet sağlayıcıya hızlıca ulaşmasını sağlamak; planlı ihtiyaçlar için ilan-teklif akışı sunmak |
| **Gelir Modeli** | Komisyonsuz — Abonelik ücreti, ilan ücreti, öne çıkarma ücreti |
| **Hedef Kitle** | Acil yol yardımı / nakliyat / lojistik ihtiyacı olan bireysel ve kurumsal müşteriler; çekici, vinç, forklift, nakliye, lastikçi vb. hizmet sağlayıcılar |
| **Platformlar** | Web (Next.js), Mobil (Flutter — Android & iOS), Admin Panel (.NET Core MVC) |

### Kullanıcı Rolleri

| Rol | Yetki |
|---|---|
| **Misafir Müşteri** | Hizmet arama, sağlayıcı profili görüntüleme, call center yönlendirmesi |
| **Kayıtlı Müşteri** | Misafir yetkiler + ilan oluşturma, teklif verme, yorum/puanlama, geçmiş, şikayet |
| **Hizmet Sağlayıcı** | Abonelik ile profil yönetimi, ilan (boş kapasite), teklif verme, istatistik, canlı konum paylaşımı |
| **Platform Yöneticisi** | Kullanıcı/ilan onayı, belge doğrulama, şikayet yönetimi, plan/indirim yönetimi, içerik moderasyonu |

---

## 2. Tech Stack

### 2.1 Backend

| Bileşen | Teknoloji | Kullanım Amacı |
|---|---|---|
| **Runtime** | .NET 10 / C# 13 | Ana uygulama runtime |
| **Framework** | ASP.NET Core 10 Minimal API | REST API katmanı |
| **ORM** | Entity Framework Core 10 | Veritabanı erişimi, migration yönetimi |
| **Veritabanı** | Microsoft SQL Server 2022 | Ana veri deposu |
| **Kimlik Yönetimi** | ASP.NET Core Identity + JWT | Kullanıcı yönetimi, token tabanlı kimlik doğrulama |
| **Harici Auth** | Google OAuth 2.0 | Google ile giriş |
| **Önbellek** | Redis 7 | Oturum, arama cache, GeoSpatial konum, rate limiting |
| **Mesaj Kuyruğu** | RabbitMQ 3.13 | Asenkron event işleme (bildirim, abonelik, belge workflow) |
| **Gerçek Zamanlı** | SignalR | Canlı konum takibi, anlık bildirimler, dispatch ekranı |
| **Coğrafi Veri** | NetTopologySuite + Redis GeoSpatial | Konum bazlı sorgular, yakınlık araması |
| **Doğrulama** | FluentValidation | Request/command validation |
| **CQRS/Mediator** | MediatR | Command/Query ayrımı, pipeline behaviors |
| **Loglama** | Serilog + Seq | Yapısal loglama |
| **API Dökümantasyon** | Swagger / OpenAPI | API keşif ve test |
| **CORS** | ASP.NET Core CORS Middleware | Cross-origin policy yönetimi |
| **PDF** | QuestPDF | Rapor / fatura PDF oluşturma |
| **Dosya Depolama** | Azure Blob Storage / MinIO | Belge, fotoğraf, medya depolama |
| **SMS** | SMS provider (Netgsm / İletimerkezi) | OTP doğrulama, bildirim SMS |
| **Push Notification** | Firebase Cloud Messaging (FCM) | Mobil push bildirimleri |

### 2.2 Frontend (Web — Müşteri & Hizmet Sağlayıcı)

| Bileşen | Teknoloji | Kullanım Amacı |
|---|---|---|
| **Framework** | Next.js 15 (App Router) | SSR/SSG, routing, SEO |
| **UI Library** | React 19 | Bileşen tabanlı UI |
| **Dil** | TypeScript 5 | Tip güvenliği |
| **Stil** | Tailwind CSS 4 | Utility-first responsive tasarım |
| **Native JS** | Vanilla JavaScript | Harita, GPS erişimi, performans-kritik bileşenler |
| **State Yönetimi** | Zustand | Client-side global state |
| **API İstemci** | Axios + React Query | HTTP istekleri, cache, optimistic updates |
| **Harita** | Google Maps JavaScript API | İnteraktif harita, konum seçimi, canlı takip |
| **Form** | React Hook Form + Zod | Form yönetimi, client-side doğrulama |
| **SEO** | Next.js Metadata API, JSON-LD | Arama motoru optimizasyonu |
| **AEO** | Schema.org yapılandırılmış veri | Yapay zeka motoru optimizasyonu |
| **Gerçek Zamanlı** | @microsoft/signalr | SignalR client bağlantısı |

### 2.3 Admin Panel (.NET Core MVC)

| Bileşen | Teknoloji | Kullanım Amacı |
|---|---|---|
| **Framework** | ASP.NET Core 10 MVC | Server-side rendered admin arayüzü |
| **View Engine** | Razor Views (.cshtml) | Sunucu tarafı HTML render |
| **Stil** | Tailwind CSS 4 | Utility-first responsive tasarım |
| **JavaScript** | Vanilla JS + SignalR JS Client | İnteraktif bileşenler, canlı konum haritası |
| **Harita** | Google Maps JavaScript API | Call center dispatch haritası, canlı konum takip |
| **Doğrulama** | jQuery Validation + FluentValidation | Client + server-side doğrulama |
| **Kimlik** | ASP.NET Core Identity (Cookie Auth) | Admin oturum yönetimi |
| **Yetkilendirme** | `[Authorize(Roles = "Admin")]` | Tüm controller'larda admin rolü zorunlu |

> Admin panel, backend solution içinde `EnYakin360.AdminPanel` projesi olarak yer alır.
> Domain, Application ve Infrastructure katmanlarını doğrudan referans alır (Clean Architecture bütünlüğü korunur).

### 2.4 Mobil Uygulama

| Bileşen | Teknoloji | Kullanım Amacı |
|---|---|---|
| **Framework** | Flutter 3 | Cross-platform (Android + iOS) |
| **Dil** | Dart 3 | Uygulama mantığı |
| **State Yönetimi** | Riverpod | Reaktif state management |
| **Navigasyon** | GoRouter | Deklaratif routing |
| **HTTP** | Dio | API istekleri, interceptor desteği |
| **Harita** | google_maps_flutter | Harita, konum, canlı takip |
| **Arka Plan Konum** | flutter_background_geolocation | Hizmet sağlayıcı canlı GPS takibi |
| **Push** | firebase_messaging (FCM) | Bildirimler |
| **Yerel Depolama** | Hive / SharedPreferences | Offline cache, token depolama |
| **Gerçek Zamanlı** | signalr_netcore | SignalR client |

### 2.5 Altyapı

| Bileşen | Teknoloji |
|---|---|
| **Containerization** | Docker + Docker Compose |
| **CI/CD** | GitHub Actions |
| **Reverse Proxy** | Nginx |
| **Monitoring** | Application Insights / Prometheus + Grafana |
| **Secret Yönetimi** | Azure Key Vault / Docker Secrets |

---

## 3. Mimari Yapı — Clean Architecture

### 3.1 Solution Yapısı

```
EnYakin360.sln
├── src/
│   ├── EnYakin360.Domain/                    # Çekirdek iş mantığı — dış bağımlılık sıfır
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── ValueObjects/
│   │   ├── Events/
│   │   ├── Exceptions/
│   │   └── Interfaces/
│   │
│   ├── EnYakin360.Application/               # Use-case katmanı — CQRS + MediatR
│   │   ├── Common/
│   │   │   ├── Behaviors/                    # ValidationBehavior, LoggingBehavior
│   │   │   ├── Interfaces/                   # IApplicationDbContext, ICacheService, vb.
│   │   │   ├── Models/                       # PagedResult<T>, Result<T>
│   │   │   └── Mappings/                     # DTO mapping profilleri
│   │   ├── Auth/
│   │   │   ├── Commands/                     # Register, Login, RefreshToken, GoogleLogin, VerifyOtp
│   │   │   └── Queries/                      # GetCurrentUser
│   │   ├── ServiceProviders/
│   │   │   ├── Commands/                     # Create, Update, Approve, Suspend, UpdateLocation
│   │   │   └── Queries/                      # GetById, Search, GetNearby, GetStatistics
│   │   ├── Listings/
│   │   │   ├── Commands/                     # CreateCustomerRequest, CreateCapacity, Renew, Cancel
│   │   │   └── Queries/                      # GetById, GetOpen, GetByProvider, GetByCustomer
│   │   ├── Bids/
│   │   │   ├── Commands/                     # PlaceBid, AcceptBid, RejectBid
│   │   │   └── Queries/                      # GetByListing, GetByProvider
│   │   ├── Subscriptions/
│   │   │   ├── Commands/                     # Purchase, Renew, Upgrade, ApplyDiscount
│   │   │   └── Queries/                      # GetPlans, GetCurrent, GetInvoices
│   │   ├── Reviews/
│   │   │   ├── Commands/                     # CreateReview
│   │   │   └── Queries/                      # GetByProvider, GetByCustomer
│   │   ├── Complaints/
│   │   │   ├── Commands/                     # Create, Resolve, Dismiss
│   │   │   └── Queries/                      # GetPending, GetById
│   │   ├── Documents/
│   │   │   ├── Commands/                     # Upload, Approve, Reject
│   │   │   └── Queries/                      # GetByProvider, GetExpiring
│   │   ├── Notifications/
│   │   │   ├── Commands/                     # MarkAsRead, Send
│   │   │   └── Queries/                      # GetByUser, GetUnreadCount
│   │   ├── CallCenter/
│   │   │   ├── Commands/                     # CreateDispatch, AssignProvider
│   │   │   └── Queries/                      # GetNearbyProviders, GetActiveDispatches
│   │   ├── Admin/
│   │   │   ├── Commands/                     # ManagePlans, ManageDiscountCodes, ManageDocumentTypes
│   │   │   └── Queries/                      # GetDashboard, GetPendingApprovals
│   │   └── DependencyInjection.cs
│   │
│   ├── EnYakin360.Infrastructure/            # Dış servis implementasyonları
│   │   ├── Persistence/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Configurations/               # EF Core entity konfigürasyon dosyaları
│   │   │   ├── Migrations/
│   │   │   ├── Interceptors/                 # AuditableEntityInterceptor, SoftDeleteInterceptor
│   │   │   └── Seeds/                        # Seed data (şehir/ilçe, varsayılan belge türleri)
│   │   ├── Identity/
│   │   │   ├── IdentityService.cs
│   │   │   ├── JwtService.cs
│   │   │   └── GoogleAuthService.cs
│   │   ├── Caching/
│   │   │   ├── RedisCacheService.cs
│   │   │   └── RedisGeoLocationService.cs
│   │   ├── Messaging/
│   │   │   ├── RabbitMqPublisher.cs
│   │   │   └── Consumers/                    # NotificationConsumer, SubscriptionExpiryConsumer, vb.
│   │   ├── RealTime/
│   │   │   ├── LocationHub.cs
│   │   │   └── NotificationHub.cs
│   │   ├── Services/
│   │   │   ├── SmsService.cs
│   │   │   ├── PushNotificationService.cs
│   │   │   ├── FileStorageService.cs
│   │   │   ├── PdfReportService.cs
│   │   │   └── InvoiceService.cs
│   │   └── DependencyInjection.cs
│   │
│   ├── EnYakin360.WebApi/                    # API giriş noktası
│   │   ├── Endpoints/                        # Minimal API endpoint grupları
│   │   ├── Filters/                          # ExceptionFilter, ValidationFilter
│   │   ├── Middleware/                        # RateLimiting, CorrelationId, RequestLogging
│   │   ├── appsettings.json
│   │   ├── appsettings.Development.json
│   │   ├── appsettings.Production.json
│   │   └── Program.cs
│   │
│   ├── EnYakin360.AdminPanel/                # Admin panel — ASP.NET Core MVC
│   │   ├── Controllers/
│   │   │   ├── DashboardController.cs
│   │   │   ├── ProviderManagementController.cs
│   │   │   ├── DocumentApprovalController.cs
│   │   │   ├── ComplaintController.cs
│   │   │   ├── SubscriptionPlanController.cs
│   │   │   ├── DiscountCodeController.cs
│   │   │   ├── CategoryController.cs
│   │   │   ├── DocumentTypeController.cs
│   │   │   └── DispatchController.cs        # Call center dispatch ekranı
│   │   ├── Views/
│   │   │   ├── Shared/
│   │   │   │   ├── _Layout.cshtml            # Ana layout (sidebar, header)
│   │   │   │   ├── _Sidebar.cshtml           # Sol menü navigasyonu
│   │   │   │   └── _Pagination.cshtml        # Sayfalama bileşeni
│   │   │   ├── Dashboard/
│   │   │   ├── ProviderManagement/
│   │   │   ├── DocumentApproval/
│   │   │   ├── Complaint/
│   │   │   ├── SubscriptionPlan/
│   │   │   ├── DiscountCode/
│   │   │   ├── Category/
│   │   │   ├── DocumentType/
│   │   │   └── Dispatch/                    # Canlı harita + liste görünümü
│   │   ├── ViewModels/                      # View-specific model'ler
│   │   ├── wwwroot/
│   │   │   ├── css/                          # Tailwind CSS output
│   │   │   ├── js/                           # Vanilla JS + SignalR client
│   │   │   └── lib/                          # 3rd party JS kütüphaneleri
│   │   ├── Filters/                          # AdminAuthorizationFilter
│   │   ├── TagHelpers/                       # Özel Razor tag helper'ları
│   │   ├── appsettings.json
│   │   └── Program.cs
│   │
│   └── EnYakin360.SharedKernel/              # Katmanlar arası paylaşılan sözleşmeler
│       ├── DTOs/
│       ├── Constants/
│       └── Extensions/
│
├── tests/
│   ├── EnYakin360.Domain.Tests/
│   ├── EnYakin360.Application.Tests/
│   ├── EnYakin360.Infrastructure.Tests/
│   ├── EnYakin360.WebApi.IntegrationTests/
│   └── EnYakin360.AdminPanel.Tests/
│
├── docker-compose.yml
├── docker-compose.override.yml
├── Dockerfile
└── .github/workflows/ci.yml
```

### 3.2 Katman Bağımlılık Kuralları

```
WebApi ──────→ Application → Domain
AdminPanel ──→ Application → Domain
                  ↑
           Infrastructure (implements Application interfaces)
```

| Katman | Bağımlılık | Sorumluluk |
|---|---|---|
| **Domain** | Hiçbir şey | Entity, value object, domain event, domain exception, interface tanımı |
| **Application** | Domain | CQRS handler, validator, DTO, iş akışı orkestrasyonu, interface tanımı |
| **Infrastructure** | Application + Domain | EF Core, Redis, RabbitMQ, SignalR, harici servis implementasyonları |
| **WebApi** | Application | REST API endpoint tanımı, middleware, DI composition root |
| **AdminPanel** | Application + Infrastructure | Admin MVC arayüzü, Razor view'lar, admin controller'lar |
| **SharedKernel** | Hiçbir şey | DTO, sabit değerler, yardımcı extension'lar |

### 3.3 CQRS Pipeline (MediatR)

```
HTTP Request (WebApi — Minimal API)  |  HTTP Request (AdminPanel — MVC Controller)
  → Endpoint / Controller Action
    → MediatR.Send(Command/Query)
      → ValidationBehavior<TRequest, TResponse>    (FluentValidation)
      → LoggingBehavior<TRequest, TResponse>        (Serilog)
      → CachingBehavior<TRequest, TResponse>        (Redis — sadece Query)
      → Handler (Application)
        → Domain Entity / Repository / External Service
      → Response DTO
    → HTTP Response (JSON)  |  View (Razor .cshtml)
```

---

## 4. Domain Modelleri

### 4.1 Entity İlişki Diyagramı (Özet)

```
ApplicationUser (Identity)
  ├── 1:1  CustomerProfile
  ├── 1:1  ServiceProviderProfile
  │          ├── 1:N  ServiceProviderDocument
  │          ├── 1:N  ServiceProviderPhoto
  │          ├── N:M  ServiceArea (City + District)
  │          ├── 1:N  ServiceProviderCategory (N:M ServiceCategory)
  │          └── 1:1  Subscription → SubscriptionPlan
  ├── 1:N  Listing
  │          └── 1:N  Bid
  ├── 1:N  Review (author / target)
  ├── 1:N  Complaint (author)
  ├── 1:N  ServiceHistory
  └── 1:N  Notification
```

### 4.2 Entity Detayları

#### ApplicationUser (ASP.NET Core Identity tabanlı)

```
ApplicationUser : IdentityUser<Guid>
├── Id                  : Guid (PK)
├── FirstName           : string [zorunlu, max 100]
├── LastName            : string [zorunlu, max 100]
├── PhoneNumber         : string [zorunlu, unique] (Identity'den)
├── Email               : string [opsiyonel]
├── PhoneNumberConfirmed: bool (OTP doğrulama)
├── UserType            : enum { Customer, ServiceProvider, Admin }
├── IsActive            : bool
├── CreatedAt           : DateTime
├── UpdatedAt           : DateTime?
├── LastLoginAt         : DateTime?
├── CustomerProfile     : CustomerProfile? (navigation)
├── ProviderProfile     : ServiceProviderProfile? (navigation)
└── Notifications       : ICollection<Notification>
```

**Roller (ASP.NET Core Identity Roles):**
- `Guest` — Sistem tarafından implicit (auth gerektirmeyen endpoint erişimi)
- `Customer` — Kayıtlı müşteri
- `ServiceProvider` — Hizmet sağlayıcı
- `Admin` — Platform yöneticisi

#### CustomerProfile

```
CustomerProfile
├── Id              : Guid (PK)
├── UserId          : Guid (FK → ApplicationUser, unique)
├── CityId          : int? (FK → City)
├── DistrictId      : int? (FK → District)
├── CreatedAt       : DateTime
├── ServiceHistories: ICollection<ServiceHistory>
├── Reviews         : ICollection<Review>
└── Complaints      : ICollection<Complaint>
```

#### ServiceProviderProfile

```
ServiceProviderProfile
├── Id                  : Guid (PK)
├── UserId              : Guid (FK → ApplicationUser, unique)
├── CompanyName         : string? [max 200]
├── Description         : string? [max 2000]
├── ProviderType        : enum { Individual, Company }
├── Status              : enum { PendingApproval, Active, Passive, Suspended, DocumentUpdateRequired, RevisionRequired }
├── WorkingHoursStart   : TimeOnly?
├── WorkingHoursEnd     : TimeOnly?
├── IsAvailable         : bool (müsaitlik durumu — canlı konum paylaşımını kontrol eder)
├── CurrentLatitude     : double?
├── CurrentLongitude    : double?
├── LocationUpdatedAt   : DateTime?
├── SuspensionReason    : string?
├── SuspendedAt         : DateTime?
├── ActivatedAt         : DateTime?
├── ArchivedAt          : DateTime?
├── CreatedAt           : DateTime
├── UpdatedAt           : DateTime?
├── SubscriptionId      : Guid? (FK → Subscription)
├── Subscription        : Subscription? (navigation)
├── Documents           : ICollection<ServiceProviderDocument>
├── Photos              : ICollection<ServiceProviderPhoto>
├── ServiceAreas        : ICollection<ServiceProviderServiceArea>
├── Categories          : ICollection<ServiceProviderCategory>
├── Listings            : ICollection<Listing>
├── Bids                : ICollection<Bid>
├── ReceivedReviews     : ICollection<Review>
├── ViewStatistics      : ICollection<ProviderViewStatistic>
└── CallStatistics      : ICollection<ProviderCallStatistic>
```

**Status Geçiş Kuralları:**
```
[Kayıt] → PendingApproval
PendingApproval → Active (admin onayı + ödeme OK)
PendingApproval → RevisionRequired (eksik belge)
RevisionRequired → PendingApproval (belge yeniden yüklendi)
Active → Passive (abonelik süresi doldu)
Active → Suspended (admin tarafından askıya alındı)
Active → DocumentUpdateRequired (belge süresi doldu)
Passive → Active (abonelik yenilendi)
Passive → Archived (30 gün pasiften sonra otomatik)
Suspended → Active (admin tarafından askı kaldırıldı)
DocumentUpdateRequired → Active (yeni belge yüklendi + admin onayı)
```

#### ServiceProviderDocument

```
ServiceProviderDocument
├── Id                  : Guid (PK)
├── ProviderId          : Guid (FK → ServiceProviderProfile)
├── DocumentTypeId      : int (FK → DocumentType)
├── FileUrl             : string [zorunlu]
├── FileName            : string [zorunlu]
├── FileSizeBytes       : long
├── ContentType         : string
├── ExpiryDate          : DateTime? (belge geçerlilik tarihi)
├── Status              : enum { Pending, Approved, Rejected }
├── RejectionReason     : string?
├── ReviewedByUserId    : Guid? (FK → ApplicationUser)
├── ReviewedAt          : DateTime?
├── CreatedAt           : DateTime
└── UpdatedAt           : DateTime?
```

#### DocumentType (Admin tarafından dinamik yönetilir)

```
DocumentType
├── Id          : int (PK, identity)
├── Name        : string [zorunlu, max 100] (örn. "Ruhsat", "Sigorta Poliçesi")
├── Description : string? [max 500]
├── IsRequired  : bool
├── IsActive    : bool
├── SortOrder   : int
├── CreatedAt   : DateTime
└── UpdatedAt   : DateTime?
```

#### ServiceProviderPhoto

```
ServiceProviderPhoto
├── Id          : Guid (PK)
├── ProviderId  : Guid (FK → ServiceProviderProfile)
├── FileUrl     : string [zorunlu]
├── FileName    : string
├── SortOrder   : int
├── IsPrimary   : bool
├── CreatedAt   : DateTime
└── UpdatedAt   : DateTime?
```

#### ServiceCategory

```
ServiceCategory
├── Id          : int (PK, identity)
├── Name        : string [zorunlu, max 100] (örn. "Çekici", "Vinç", "Forklift", "Nakliyat", "Lastikçi")
├── Slug        : string [zorunlu, unique] (SEO-friendly URL)
├── IconUrl     : string?
├── Description : string? [max 500]
├── IsEmergency : bool (acil talep kategorisi mi?)
├── IsActive    : bool
├── SortOrder   : int
├── CreatedAt   : DateTime
└── UpdatedAt   : DateTime?
```

#### ServiceProviderCategory (N:M ara tablo)

```
ServiceProviderCategory
├── ProviderId  : Guid (FK → ServiceProviderProfile)
├── CategoryId  : int (FK → ServiceCategory)
└── CreatedAt   : DateTime
PK: (ProviderId, CategoryId)
```

#### City & District

```
City
├── Id      : int (PK)
├── Name    : string [zorunlu, max 100]
├── PlateCode: int [unique] (TR il plaka kodu)
├── Latitude : double
├── Longitude: double
└── Districts: ICollection<District>

District
├── Id      : int (PK)
├── CityId  : int (FK → City)
├── Name    : string [zorunlu, max 100]
├── Latitude : double
└── Longitude: double
```

#### ServiceProviderServiceArea (N:M)

```
ServiceProviderServiceArea
├── ProviderId  : Guid (FK → ServiceProviderProfile)
├── CityId      : int (FK → City)
├── DistrictId  : int? (FK → District, null = tüm ilçeler)
└── CreatedAt   : DateTime
PK: (ProviderId, CityId, DistrictId)
```

#### Listing (İlan)

```
Listing
├── Id                  : Guid (PK)
├── ListingType         : enum { CustomerRequest, CapacityAnnouncement }
├── RequestType         : enum { Urgent, Planned }
├── Title               : string [zorunlu, max 200]
├── Description         : string [zorunlu, max 4000]
├── CategoryId          : int (FK → ServiceCategory)
├── Status              : enum { Active, Accepted, Expired, Cancelled }
│
│   -- Müşteri Talep İlanı alanları --
├── CustomerId          : Guid? (FK → ApplicationUser, sadece CustomerRequest)
├── BidDeadline         : DateTime? (teklif bekleme süresi — müşteri belirler)
├── Budget              : decimal? (opsiyonel bütçe)
│
│   -- Boş Kapasite İlanı alanları --
├── ProviderId          : Guid? (FK → ServiceProviderProfile, sadece CapacityAnnouncement)
│
│   -- Ortak konum alanları --
├── FromCityId          : int? (FK → City)
├── FromDistrictId      : int? (FK → District)
├── FromLatitude        : double?
├── FromLongitude       : double?
├── ToCityId            : int? (FK → City)
├── ToDistrictId        : int? (FK → District)
├── ToLatitude          : double?
├── ToLongitude         : double?
│
│   -- Tarih/zaman --
├── PreferredDate       : DateTime? (planlı talep / kapasite tarihi)
├── PreferredTimeStart  : TimeOnly?
├── PreferredTimeEnd    : TimeOnly?
│
│   -- Meta --
├── IsFeatured          : bool (öne çıkarılmış)
├── ViewCount           : int
├── CreatedAt           : DateTime
├── UpdatedAt           : DateTime?
├── ExpiredAt           : DateTime?
│
├── Photos              : ICollection<ListingPhoto>
├── Bids                : ICollection<Bid>
└── Category            : ServiceCategory (navigation)
```

**İlan Durum Geçişleri:**
```
CustomerRequest:
  [Oluşturuldu] → Active
  Active → Accepted (teklif kabul edildi → diğer teklifler otomatik reddedilir)
  Active → Expired (BidDeadline doldu)
  Active → Cancelled (müşteri iptal etti)
  Expired → Active (müşteri tarafından yenilendi — yeni BidDeadline)

CapacityAnnouncement:
  [Oluşturuldu] → Active
  Active → Expired (PreferredDate geçti)
  Active → Cancelled (sağlayıcı iptal etti)
```

#### ListingPhoto

```
ListingPhoto
├── Id          : Guid (PK)
├── ListingId   : Guid (FK → Listing)
├── FileUrl     : string [zorunlu]
├── FileName    : string
├── SortOrder   : int
└── CreatedAt   : DateTime
```

#### Bid (Teklif)

```
Bid
├── Id          : Guid (PK)
├── ListingId   : Guid (FK → Listing)
├── ProviderId  : Guid (FK → ServiceProviderProfile)
├── Price       : decimal [zorunlu]
├── Note        : string? [max 1000]
├── Status      : enum { Pending, Accepted, Rejected, AutoRejected }
├── CreatedAt   : DateTime
├── UpdatedAt   : DateTime?
└── RespondedAt : DateTime?
```

#### SubscriptionPlan (Admin tarafından dinamik yönetilir)

```
SubscriptionPlan
├── Id                      : int (PK, identity)
├── Name                    : string [zorunlu, max 100]
├── Description             : string? [max 1000]
├── MonthlyPrice            : decimal
├── YearlyPrice             : decimal
├── MonthlyListingQuota     : int
├── IsPhoneNumberVisible    : bool (müşteriler telefon numarasını görebilir mi?)
├── FeaturedListingQuota    : int (aylık öne çıkarma hakkı)
├── PhotoUploadLimit        : int
├── HasStatisticsAccess     : bool
├── HasCallCenterAccess     : bool (alt plan — call center yönlendirmesi)
├── IsActive                : bool
├── SortOrder               : int
├── CreatedAt               : DateTime
├── UpdatedAt               : DateTime?
└── Subscriptions           : ICollection<Subscription>
```

#### Subscription

```
Subscription
├── Id                  : Guid (PK)
├── ProviderId          : Guid (FK → ServiceProviderProfile)
├── PlanId              : int (FK → SubscriptionPlan)
├── PlanSnapshotJson    : string (satın alma anındaki plan detayı — plan değişse bile etkilenmez)
├── BillingPeriod       : enum { Monthly, Yearly }
├── StartDate           : DateTime
├── EndDate             : DateTime
├── Status              : enum { Active, Expired, Cancelled }
├── UsedListingQuota    : int (bu dönemde kullanılan ilan hakkı)
├── UsedFeaturedQuota   : int
├── DiscountCodeId      : Guid? (FK → DiscountCode)
├── PaidAmount          : decimal
├── PaymentMethod       : string?
├── PaymentTransactionId: string?
├── CreatedAt           : DateTime
├── UpdatedAt           : DateTime?
├── RenewedAt           : DateTime?
└── Invoices            : ICollection<Invoice>
```

#### DiscountCode

```
DiscountCode
├── Id              : Guid (PK)
├── Code            : string [zorunlu, unique, max 50]
├── DiscountType    : enum { Percentage, FixedAmount }
├── DiscountValue   : decimal (oran ise 0-100, tutar ise TL)
├── ValidFrom       : DateTime
├── ValidUntil      : DateTime
├── MaxUsageCount   : int
├── CurrentUsageCount: int
├── ApplicablePlanIds: string? (JSON — null ise tüm planlara uygulanır)
├── IsActive        : bool
├── CreatedAt       : DateTime
└── UpdatedAt       : DateTime?
```

#### Invoice

```
Invoice
├── Id              : Guid (PK)
├── SubscriptionId  : Guid (FK → Subscription)
├── InvoiceNumber   : string [unique]
├── Amount          : decimal
├── TaxAmount       : decimal
├── TotalAmount     : decimal
├── Description     : string
├── PdfUrl          : string?
├── IssuedAt        : DateTime
└── CreatedAt       : DateTime
```

#### Review

```
Review
├── Id                  : Guid (PK)
├── ServiceHistoryId    : Guid (FK → ServiceHistory)
├── ReviewerUserId      : Guid (FK → ApplicationUser)
├── TargetUserId        : Guid (FK → ApplicationUser)
├── ReviewerRole        : enum { Customer, ServiceProvider }
├── Rating              : int [1-5]
├── Comment             : string? [max 2000]
├── CreatedAt           : DateTime
└── UpdatedAt           : DateTime?
```

**Kısıtlamalar:**
- Yorum yalnızca `ServiceHistory.Status = Completed` olan etkileşimlerde yapılabilir
- Aynı ServiceHistory için her taraf yalnızca bir kez yorum yapabilir
- Hem müşteri → sağlayıcı hem sağlayıcı → müşteri yorum verebilir

#### Complaint

```
Complaint
├── Id                  : Guid (PK)
├── ServiceHistoryId    : Guid (FK → ServiceHistory)
├── ComplainantUserId   : Guid (FK → ApplicationUser)
├── TargetProviderId    : Guid (FK → ServiceProviderProfile)
├── Subject             : string [zorunlu, max 200]
├── Description         : string [zorunlu, max 4000]
├── Status              : enum { Pending, UnderReview, Resolved, Dismissed }
├── Resolution          : string? [max 2000]
├── ResolvedByUserId    : Guid? (FK → ApplicationUser, admin)
├── TicketNumber        : string [unique] (başvuru numarası)
├── CreatedAt           : DateTime
├── UpdatedAt           : DateTime?
├── ResolvedAt          : DateTime?
└── Attachments         : ICollection<ComplaintAttachment>
```

#### ComplaintAttachment

```
ComplaintAttachment
├── Id              : Guid (PK)
├── ComplaintId      : Guid (FK → Complaint)
├── FileUrl         : string [zorunlu]
├── FileName        : string
├── ContentType     : string
├── FileSizeBytes   : long
└── CreatedAt       : DateTime
```

#### ServiceHistory

```
ServiceHistory
├── Id                  : Guid (PK)
├── CustomerId          : Guid (FK → ApplicationUser)
├── ProviderId          : Guid (FK → ServiceProviderProfile)
├── CategoryId          : int (FK → ServiceCategory)
├── InteractionType     : enum { ListingBidAccepted, DirectCall, CallCenterDispatch }
├── ListingId           : Guid? (FK → Listing, eğer ilan üzerinden ise)
├── BidId               : Guid? (FK → Bid, eğer teklif kabul üzerinden ise)
├── DispatchId          : Guid? (FK → CallCenterDispatch, eğer call center üzerinden ise)
├── Status              : enum { InProgress, Completed, Cancelled }
├── ServiceDate         : DateTime
├── Notes               : string?
├── CreatedAt           : DateTime
├── UpdatedAt           : DateTime?
├── CompletedAt         : DateTime?
├── CustomerReview      : Review? (navigation)
└── ProviderReview      : Review? (navigation)
```

**Geçmişe Düşme Koşulları:**
| Etkileşim | Geçmişe Düşer mi? | Koşul |
|---|---|---|
| Planlı ilan → teklif kabul → hizmet alındı | Evet | `InteractionType = ListingBidAccepted` |
| Üst plan sağlayıcıyı doğrudan arama | Evet | `InteractionType = DirectCall`, müşteri kayıtlı |
| Call center yönlendirmesi (kayıtlı müşteri) | Evet | `InteractionType = CallCenterDispatch`, müşteri kayıtlı |
| Misafir call center yönlendirmesi | Hayır | Hesap yok |
| Teklif verildi ama reddedildi | Hayır | Kabul gerçekleşmedi |

#### Notification

```
Notification
├── Id          : Guid (PK)
├── UserId      : Guid (FK → ApplicationUser)
├── Title       : string [zorunlu, max 200]
├── Body        : string [zorunlu, max 1000]
├── Type        : enum { Push, SMS, InApp, Email }
├── Category    : enum { Subscription, Document, Bid, Listing, Complaint, System, Dispatch }
├── Priority    : enum { Low, Normal, High, Urgent }
├── IsRead      : bool
├── RelatedEntityType: string? (örn. "Listing", "Bid", "Subscription")
├── RelatedEntityId  : Guid?
├── SentAt      : DateTime
├── ReadAt      : DateTime?
└── CreatedAt   : DateTime
```

#### CallCenterDispatch

```
CallCenterDispatch
├── Id                      : Guid (PK)
├── OperatorUserId          : Guid (FK → ApplicationUser)
├── CustomerPhoneNumber     : string [zorunlu]
├── CustomerName            : string?
├── CustomerUserId          : Guid? (FK → ApplicationUser, kayıtlı müşteri ise)
├── CategoryId              : int (FK → ServiceCategory)
├── CityId                  : int (FK → City)
├── DistrictId              : int? (FK → District)
├── Latitude                : double?
├── Longitude               : double?
├── AssignedProviderId      : Guid? (FK → ServiceProviderProfile)
├── Status                  : enum { Pending, Assigned, Completed, Cancelled }
├── EstimatedArrivalMinutes : int?
├── Notes                   : string? [max 2000]
├── CreatedAt               : DateTime
├── AssignedAt              : DateTime?
├── CompletedAt             : DateTime?
└── UpdatedAt               : DateTime?
```

#### ProviderViewStatistic & ProviderCallStatistic

```
ProviderViewStatistic
├── Id          : Guid (PK)
├── ProviderId  : Guid (FK → ServiceProviderProfile)
├── ViewedAt    : DateTime
├── ViewerUserId: Guid? (kayıtlı ise)
├── Source      : enum { Search, DirectProfile, Listing }
└── Platform    : enum { Web, Mobile }

ProviderCallStatistic
├── Id          : Guid (PK)
├── ProviderId  : Guid (FK → ServiceProviderProfile)
├── CalledAt    : DateTime
├── CallerUserId: Guid? (kayıtlı ise)
├── CallType    : enum { DirectCall, CallCenterRedirect }
└── Platform    : enum { Web, Mobile }
```

---

## 5. API Endpoint Grupları

Tüm endpoint'ler `/api/v1` prefix'i altında. JWT Bearer token `Authorization` header'ında taşınır.

### 5.1 Auth

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| POST | `/auth/register` | Anonim | Telefon + şifre ile kayıt |
| POST | `/auth/verify-otp` | Anonim | OTP doğrulama |
| POST | `/auth/resend-otp` | Anonim | OTP yeniden gönder |
| POST | `/auth/login` | Anonim | Telefon + şifre ile giriş |
| POST | `/auth/google` | Anonim | Google OAuth token ile giriş/kayıt |
| POST | `/auth/refresh-token` | Anonim | Access token yenileme |
| POST | `/auth/logout` | Authenticated | Token revoke |
| GET | `/auth/me` | Authenticated | Mevcut kullanıcı bilgisi |

### 5.2 Search (Hizmet Arama)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/search/providers` | Anonim | Konum bazlı hizmet sağlayıcı arama |
| GET | `/search/providers/nearby` | Anonim | GPS koordinat bazlı yakın sağlayıcılar |
| GET | `/search/providers/by-area` | Anonim | Şehir/ilçe bazlı arama |
| GET | `/search/listings` | Anonim | Açık ilanları arama |

**Query Parametreleri (providers):**
```
?categoryId=1
&cityId=34
&districtId=440
&latitude=41.0082
&longitude=28.9784
&radiusKm=50
&sortBy=distance|rating|featured
&page=1
&pageSize=20
```

### 5.3 ServiceProviders (Hizmet Sağlayıcı Profil)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/providers/{id}` | Anonim | Profil detay (abonelik tier'a göre telefon gizleme) |
| POST | `/providers/register` | Authenticated (Customer) | Hizmet sağlayıcı olarak kayıt başlat |
| PUT | `/providers/profile` | ServiceProvider | Profil güncelle |
| PUT | `/providers/availability` | ServiceProvider | Müsaitlik durumu değiştir |
| PUT | `/providers/location` | ServiceProvider | Anlık konum güncelle |
| GET | `/providers/statistics` | ServiceProvider | Görüntülenme/aranma istatistikleri |
| GET | `/providers/statistics/export` | ServiceProvider | İstatistik PDF raporu |

### 5.4 Documents (Belge Yönetimi)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/documents/types` | Authenticated | Dinamik belge türleri listesi |
| POST | `/documents/upload` | ServiceProvider | Belge yükle |
| DELETE | `/documents/{id}` | ServiceProvider | Belge sil |
| GET | `/documents/my` | ServiceProvider | Kendi belgelerini listele |

### 5.5 Listings (İlan Yönetimi)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| POST | `/listings/customer-request` | Customer | Müşteri talep ilanı oluştur |
| POST | `/listings/capacity` | ServiceProvider | Boş kapasite ilanı oluştur |
| GET | `/listings/{id}` | Anonim | İlan detay |
| GET | `/listings/my` | Authenticated | Kendi ilanlarını listele |
| PUT | `/listings/{id}` | Owner | İlan güncelle |
| POST | `/listings/{id}/renew` | Customer | Süresi dolan ilanı yenile |
| POST | `/listings/{id}/cancel` | Owner | İlan iptal et |
| GET | `/listings/open` | ServiceProvider | Teklif verilebilir açık ilanlar |

### 5.6 Bids (Teklif Yönetimi)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| POST | `/listings/{listingId}/bids` | ServiceProvider | Teklif ver |
| GET | `/listings/{listingId}/bids` | Owner/Admin | İlan tekliflerini listele |
| POST | `/bids/{id}/accept` | Customer (ilan sahibi) | Teklif kabul et |
| POST | `/bids/{id}/reject` | Customer (ilan sahibi) | Teklif reddet |
| GET | `/bids/my` | ServiceProvider | Kendi tekliflerini listele |

### 5.7 Subscriptions (Abonelik)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/subscriptions/plans` | Anonim | Aktif planları listele |
| POST | `/subscriptions/purchase` | ServiceProvider | Plan satın al |
| POST | `/subscriptions/renew` | ServiceProvider | Abonelik yenile |
| POST | `/subscriptions/upgrade` | ServiceProvider | Plan yükselt |
| POST | `/subscriptions/apply-discount` | ServiceProvider | İndirim kodu uygula |
| GET | `/subscriptions/current` | ServiceProvider | Mevcut abonelik bilgisi |
| GET | `/subscriptions/invoices` | ServiceProvider | Fatura listesi |
| GET | `/subscriptions/invoices/{id}/pdf` | ServiceProvider | Fatura PDF indir |

### 5.8 Reviews (Yorum & Puanlama)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| POST | `/reviews` | Authenticated | Yorum & puan ver (ServiceHistory doğrulaması) |
| GET | `/providers/{id}/reviews` | Anonim | Sağlayıcı yorumlarını listele |
| GET | `/reviews/my` | Authenticated | Kendi verdiği/aldığı yorumlar |

### 5.9 Complaints (Şikayet)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| POST | `/complaints` | Customer | Şikayet oluştur (ServiceHistory doğrulaması) |
| GET | `/complaints/my` | Customer | Kendi şikayetlerini listele |
| GET | `/complaints/{id}` | Owner/Admin | Şikayet detay |

### 5.10 Service History

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/service-history` | Authenticated | Hizmet geçmişini listele |
| GET | `/service-history/{id}` | Owner | Geçmiş detay |
| POST | `/service-history/{id}/complete` | Owner | Hizmeti tamamlandı olarak işaretle |

### 5.11 CallCenter (Dispatch)

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| POST | `/callcenter/dispatch` | Admin | Call center yönlendirmesi oluştur |
| GET | `/callcenter/providers/nearby` | Admin | Canlı konum harita verileri |
| POST | `/callcenter/dispatch/{id}/assign` | Admin | Sağlayıcı ata |
| POST | `/callcenter/dispatch/{id}/complete` | Admin | Dispatch tamamla |
| GET | `/callcenter/dispatches` | Admin | Aktif dispatch listesi |

### 5.12 Notifications

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/notifications` | Authenticated | Bildirimlerim |
| GET | `/notifications/unread-count` | Authenticated | Okunmamış bildirim sayısı |
| POST | `/notifications/{id}/read` | Authenticated | Okundu olarak işaretle |
| POST | `/notifications/read-all` | Authenticated | Tümünü okundu işaretle |

### 5.13 Admin

| Method | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| GET | `/admin/providers/pending` | Admin | Onay bekleyen sağlayıcılar |
| POST | `/admin/providers/{id}/approve` | Admin | Sağlayıcı onayla |
| POST | `/admin/providers/{id}/reject` | Admin | Sağlayıcı reddet (revizyon) |
| POST | `/admin/providers/{id}/suspend` | Admin | Hesap askıya al |
| POST | `/admin/providers/{id}/unsuspend` | Admin | Askıyı kaldır |
| GET | `/admin/documents/pending` | Admin | Onay bekleyen belgeler |
| POST | `/admin/documents/{id}/approve` | Admin | Belge onayla |
| POST | `/admin/documents/{id}/reject` | Admin | Belge reddet |
| GET | `/admin/documents/expiring` | Admin | Süresi dolacak belgeler |
| CRUD | `/admin/plans` | Admin | Abonelik planı CRUD |
| CRUD | `/admin/discount-codes` | Admin | İndirim kodu CRUD |
| CRUD | `/admin/document-types` | Admin | Belge türü CRUD |
| CRUD | `/admin/categories` | Admin | Hizmet kategorisi CRUD |
| GET | `/admin/complaints` | Admin | Şikayet listesi |
| POST | `/admin/complaints/{id}/resolve` | Admin | Şikayet çözümle |
| POST | `/admin/complaints/{id}/dismiss` | Admin | Şikayet reddet |
| GET | `/admin/dashboard` | Admin | Genel dashboard istatistikleri |

---

## 6. Veritabanı & EF Core

### 6.1 MSSQL Konfigürasyonu

```csharp
// Infrastructure/Persistence/ApplicationDbContext.cs
public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    // DbSet tanımları...
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("eny"); // EnYakin360 schema
        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
```

### 6.2 Spatial Index Stratejisi

```csharp
// ServiceProviderProfile konfigürasyonunda:
builder.HasIndex(p => new { p.CurrentLatitude, p.CurrentLongitude })
    .HasFilter("[IsAvailable] = 1 AND [Status] = 'Active'")
    .HasDatabaseName("IX_Provider_Location_Active");
```

### 6.3 Önemli Indexler

| Tablo | Index | Tür |
|---|---|---|
| ServiceProviderProfile | (Status, IsAvailable) | Filtered |
| ServiceProviderProfile | (CurrentLatitude, CurrentLongitude) | Filtered (Active + Available) |
| ServiceProviderServiceArea | (CityId, DistrictId) | Composite |
| Listing | (Status, CategoryId, ListingType) | Composite |
| Listing | (BidDeadline) WHERE Status = Active | Filtered |
| Bid | (ListingId, Status) | Composite |
| Subscription | (EndDate) WHERE Status = Active | Filtered |
| ServiceProviderDocument | (ExpiryDate) WHERE Status = Approved | Filtered |
| Notification | (UserId, IsRead) | Composite |
| Review | (TargetUserId) INCLUDE (Rating) | Covering |

### 6.4 Soft Delete & Audit

```csharp
// Tüm entity'ler BaseEntity'den türer
public abstract class BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public abstract class AuditableEntity : BaseEntity
{
    public Guid? CreatedByUserId { get; set; }
    public Guid? UpdatedByUserId { get; set; }
}

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
    DateTime? DeletedAt { get; set; }
}
```

Global query filter ile soft-deleted kayıtlar otomatik filtrelenir:
```csharp
builder.HasQueryFilter(e => !e.IsDeleted);
```

### 6.5 Seed Data

- 81 il, tüm ilçeler (Türkiye idari bölümleri)
- Varsayılan hizmet kategorileri: Çekici, Çoklu Çekici, Vinç, Forklift, Evden Eve Nakliyat, Lastikçi, Nakliye
- Varsayılan belge türleri: Ruhsat, Ticari Araç Belgesi, Sigorta Poliçesi, Vergi Levhası
- Admin kullanıcı (ilk deploy)

---

## 7. Authentication & Authorization

### 7.1 Kimlik Doğrulama Akışları

**Telefon + Şifre (Birincil):**
```
1. POST /auth/register { phone, password, firstName, lastName }
2. → SMS ile OTP gönder
3. POST /auth/verify-otp { phone, otp }
4. → Hesap aktif, JWT döndür (access + refresh)
5. POST /auth/login { phone, password }
6. → JWT döndür
```

**Google OAuth 2.0:**
```
1. Client tarafında Google Sign-In → idToken al
2. POST /auth/google { idToken }
3. → Backend Google token doğrular
4. → Kullanıcı yoksa oluştur (telefon doğrulama sonraya bırakılabilir)
5. → JWT döndür
```

### 7.2 JWT Token Yapısı

```json
{
  "sub": "userId (Guid)",
  "email": "user@example.com",
  "phone": "+905xxxxxxxxx",
  "roles": ["Customer", "ServiceProvider"],
  "provider_id": "serviceProviderProfileId (varsa)",
  "subscription_tier": "Premium (varsa)",
  "jti": "unique-token-id",
  "iat": 1712000000,
  "exp": 1712003600
}
```

| Token | Ömür | Depolama |
|---|---|---|
| Access Token | 60 dakika | Memory (Frontend), Secure Storage (Mobil) |
| Refresh Token | 30 gün | HttpOnly Secure Cookie (Web), Secure Storage (Mobil) |

### 7.3 Authorization Policy'leri

```csharp
// Program.cs
builder.Services.AddAuthorizationBuilder()
    .AddPolicy("CustomerOnly", p => p.RequireRole("Customer"))
    .AddPolicy("ProviderOnly", p => p.RequireRole("ServiceProvider"))
    .AddPolicy("AdminOnly", p => p.RequireRole("Admin"))
    .AddPolicy("ProviderActive", p => p.Requirements.Add(new ActiveProviderRequirement()))
    .AddPolicy("ProviderPremium", p => p.Requirements.Add(new PremiumSubscriptionRequirement()))
    .AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());
```

---

## 8. Redis Stratejisi

### 8.1 Cache Katmanları

| Anahtar Deseni | TTL | Açıklama |
|---|---|---|
| `provider:location:{providerId}` | 30s | Canlı GPS konum (sık güncellenir) |
| `geo:providers` | — | Redis GeoSpatial set (GEOADD/GEORADIUS) |
| `search:providers:{hash}` | 5 dk | Arama sonuçları cache |
| `ref:cities` | 24 saat | İl listesi |
| `ref:districts:{cityId}` | 24 saat | İlçe listesi |
| `ref:categories` | 24 saat | Kategori listesi |
| `ref:plans` | 1 saat | Aktif abonelik planları |
| `ref:doctypes` | 1 saat | Belge türleri |
| `session:{userId}` | Oturum süresi | Kullanıcı oturum verisi |
| `ratelimit:{ip}:{endpoint}` | 1 dk | Rate limiting counter |
| `otp:{phone}` | 5 dk | OTP kodu |

### 8.2 GeoSpatial Konum Sorgusu

```
// Hizmet sağlayıcı canlı konum güncellediğinde:
GEOADD geo:providers:{categoryId} longitude latitude providerId

// Yakın sağlayıcı aranırken:
GEORADIUS geo:providers:{categoryId} longitude latitude 50 km ASC COUNT 20 WITHCOORD WITHDIST

// Müsaitlik değiştiğinde (offline olunca):
ZREM geo:providers:{categoryId} providerId
```

### 8.3 Cache Invalidation

- Referans veriler (il, ilçe, kategori, plan) değiştiğinde pub/sub ile tüm instance'lara invalidation gönderilir
- Arama cache'i, ilgili bölgedeki sağlayıcı durumu değiştiğinde temizlenir
- Canlı konum 30 saniyede bir güncellenir; 5 dakika güncelleme gelmezse otomatik olarak GeoSpatial set'ten kaldırılır

---

## 9. RabbitMQ Event Mimarisi

### 9.1 Exchange & Queue Yapısı

| Exchange | Tür | Açıklama |
|---|---|---|
| `enyakin360.notifications` | Topic | Bildirim event'leri |
| `enyakin360.subscriptions` | Direct | Abonelik lifecycle event'leri |
| `enyakin360.documents` | Direct | Belge workflow event'leri |
| `enyakin360.listings` | Topic | İlan lifecycle event'leri |
| `enyakin360.locations` | Fanout | Konum güncelleme event'leri |

### 9.2 Event Listesi

**Bildirim Event'leri:**
```
notification.push      → FCM push gönder
notification.sms       → SMS gönder
notification.email     → E-posta gönder
notification.inapp     → In-app bildirim kaydet
```

**Abonelik Event'leri:**
```
subscription.purchased       → Hoşgeldin bildirimi gönder
subscription.expiring.7days  → 7 gün hatırlatma (SMS + Push)
subscription.expiring.1day   → 1 gün hatırlatma (SMS + Push)
subscription.expired         → Profili Pasif yap, bildirim gönder
subscription.renewed         → Profili Aktif yap, ilanları yayına al
subscription.upgraded        → Yeni plan özelliklerini aktif et
subscription.passive.30days  → Profil ve ilanları arşivle
```

**Belge Event'leri:**
```
document.uploaded           → Admin'e onay bildirimi
document.approved           → Sağlayıcıya onay bildirimi
document.rejected           → Sağlayıcıya red + sebep bildirimi
document.expiring.30days    → 30 gün hatırlatma
document.expired            → Profil durumunu güncelle, admin + sağlayıcı bildirimi
```

**İlan Event'leri:**
```
listing.created.request     → Bölgedeki sağlayıcılara bildirim
listing.created.capacity    → İlgili müşterilere bildirim
listing.bid.placed          → İlan sahibine bildirim
listing.bid.accepted        → Sağlayıcıya bildirim, diğer teklifleri reddet
listing.bid.rejected        → Sağlayıcıya bildirim
listing.expiring            → İlan sahibine hatırlatma
listing.expired             → Durumu güncelle
```

**Dispatch Event'leri:**
```
dispatch.created            → Operatörlere bildirim
dispatch.assigned           → Sağlayıcıya SMS + Push, müşteriye SMS
dispatch.completed          → Geçmiş kaydı oluştur
```

### 9.3 Consumer Deseni

```csharp
// Her consumer bağımsız bir background service olarak çalışır
public class NotificationConsumer : BackgroundService
{
    // RabbitMQ message → ilgili bildirim kanalına yönlendir (FCM, SMS, InApp, Email)
    // Dead letter queue ile başarısız mesajlar yeniden denenebilir
    // Retry policy: 3 deneme, exponential backoff
}
```

---

## 10. SignalR — Gerçek Zamanlı İletişim

### 10.1 Hub Tanımları

**LocationHub** — Canlı konum takibi:
```
Hub: /hubs/location
├── Server Methods:
│   ├── UpdateLocation(double lat, double lng)       → Sağlayıcı konum gönderir
│   └── SetAvailability(bool isAvailable)             → Müsaitlik durumu
├── Client Methods:
│   ├── ReceiveProviderLocation(providerId, lat, lng) → Haritada konum güncelle
│   ├── ProviderWentOffline(providerId)               → Haritadan kaldır
│   └── ProviderCameOnline(providerId, lat, lng)      → Haritaya ekle
└── Groups:
    ├── area:{cityId}                                 → Bölge bazlı konum yayını
    └── dispatch:{dispatchId}                         → Dispatch takip grubu
```

**NotificationHub** — Anlık bildirimler:
```
Hub: /hubs/notifications
├── Client Methods:
│   ├── ReceiveNotification(notification)             → Anlık bildirim
│   ├── NewBidReceived(listingId, bid)                → Yeni teklif bildirimi
│   ├── BidStatusChanged(bidId, status)               → Teklif durumu değişti
│   └── UnreadCountChanged(count)                     → Badge güncelle
└── Groups:
    └── user:{userId}                                 → Kullanıcı bazlı bildirim kanalı
```

---

## 11. Bildirim Sistemi

### 11.1 Bildirim Tetikleyicileri

| Tetikleyici | Kanal | Öncelik | Hedef |
|---|---|---|---|
| Abonelik 7 gün kala | Push + SMS | Normal | Sağlayıcı |
| Abonelik 1 gün kala | Push + SMS | High | Sağlayıcı |
| Abonelik süresi doldu | Push + SMS + InApp | Urgent | Sağlayıcı |
| Belge süresi 30 gün kala | Push + InApp | Normal | Sağlayıcı |
| Belge süresi doldu | Push + SMS + InApp | High | Sağlayıcı + Admin |
| Profil onaylandı | Push + SMS + InApp | Normal | Sağlayıcı |
| Profil reddedildi (revizyon) | Push + SMS + InApp | High | Sağlayıcı |
| Hesap askıya alındı | Push + SMS + InApp | Urgent | Sağlayıcı |
| Yeni teklif geldi | Push + InApp | Normal | İlan sahibi (müşteri) |
| Teklif kabul edildi | Push + SMS + InApp | High | Sağlayıcı |
| Teklif reddedildi | Push + InApp | Normal | Sağlayıcı |
| İlan süresi dolmak üzere | Push + InApp | Normal | İlan sahibi |
| Call center yönlendirmesi | SMS | Urgent | Müşteri + Sağlayıcı |
| Yeni şikayet oluşturuldu | InApp | Normal | Admin |
| Şikayet sonuçlandı | Push + InApp | Normal | Müşteri |
| Yeni müşteri ilanı (bölgede) | Push + InApp | Normal | Bölgedeki sağlayıcılar |

### 11.2 SMS Entegrasyonu

```csharp
// Application/Common/Interfaces/ISmsService.cs
public interface ISmsService
{
    Task<bool> SendOtpAsync(string phoneNumber, string otpCode, CancellationToken ct);
    Task<bool> SendNotificationAsync(string phoneNumber, string message, CancellationToken ct);
    Task<bool> SendBulkAsync(IEnumerable<string> phoneNumbers, string message, CancellationToken ct);
}
```

### 11.3 Push Notification (FCM)

```csharp
// Application/Common/Interfaces/IPushNotificationService.cs
public interface IPushNotificationService
{
    Task SendToUserAsync(Guid userId, string title, string body, Dictionary<string, string>? data, CancellationToken ct);
    Task SendToTopicAsync(string topic, string title, string body, Dictionary<string, string>? data, CancellationToken ct);
}
```

---

## 12. Frontend Mimarisi — Next.js

### 12.1 Proje Yapısı

```
enyakin360-web/
├── src/
│   ├── app/
│   │   ├── (public)/                          # Herkese açık sayfalar
│   │   │   ├── page.tsx                       # Ana sayfa
│   │   │   ├── search/page.tsx                # Hizmet arama
│   │   │   ├── providers/[id]/page.tsx        # Sağlayıcı profil detay
│   │   │   ├── listings/page.tsx              # İlan listesi
│   │   │   ├── listings/[id]/page.tsx         # İlan detay
│   │   │   └── categories/[slug]/page.tsx     # Kategori sayfası
│   │   │
│   │   ├── (auth)/                            # Kimlik doğrulama sayfaları
│   │   │   ├── login/page.tsx
│   │   │   ├── register/page.tsx
│   │   │   ├── verify-otp/page.tsx
│   │   │   └── forgot-password/page.tsx
│   │   │
│   │   ├── (dashboard)/                       # Kayıtlı müşteri paneli
│   │   │   ├── layout.tsx
│   │   │   ├── page.tsx                       # Dashboard ana sayfa
│   │   │   ├── listings/                      # İlanlarım
│   │   │   │   ├── page.tsx
│   │   │   │   ├── new/page.tsx
│   │   │   │   └── [id]/page.tsx
│   │   │   ├── bids/page.tsx                  # Tekliflerim
│   │   │   ├── history/page.tsx               # Hizmet geçmişi
│   │   │   ├── complaints/page.tsx            # Şikayetlerim
│   │   │   ├── notifications/page.tsx
│   │   │   └── profile/page.tsx               # Profil düzenle
│   │   │
│   │   ├── (provider)/                        # Hizmet sağlayıcı paneli
│   │   │   ├── layout.tsx
│   │   │   ├── page.tsx                       # Provider dashboard
│   │   │   ├── profile/page.tsx               # Profil yönetimi
│   │   │   ├── documents/page.tsx             # Belge yönetimi
│   │   │   ├── listings/                      # İlanlarım (kapasite)
│   │   │   ├── open-listings/page.tsx         # Açık müşteri ilanları (teklif vermek için)
│   │   │   ├── bids/page.tsx                  # Verdiğim teklifler
│   │   │   ├── subscription/page.tsx          # Abonelik yönetimi
│   │   │   ├── statistics/page.tsx            # İstatistikler
│   │   │   └── reviews/page.tsx               # Yorumlar
│   │   │
│   │   ├── layout.tsx                         # Root layout
│   │   ├── not-found.tsx
│   │   └── error.tsx
│   │
│   ├── components/
│   │   ├── ui/                                # Temel UI bileşenleri (Button, Input, Modal, vb.)
│   │   ├── maps/                              # Google Maps bileşenleri
│   │   │   ├── SearchMap.tsx                  # Arama haritası
│   │   │   ├── LiveLocationMarker.tsx         # Canlı konum marker
│   │   │   └── LocationPicker.tsx             # Manuel konum seçici
│   │   ├── listings/                          # İlan bileşenleri
│   │   ├── providers/                         # Sağlayıcı bileşenleri
│   │   └── layout/                            # Header, Footer, Sidebar, vb.
│   │
│   ├── lib/
│   │   ├── api/                               # API client (Axios instance + interceptors)
│   │   ├── hooks/                             # Custom React hooks
│   │   ├── stores/                            # Zustand stores
│   │   ├── utils/                             # Yardımcı fonksiyonlar
│   │   ├── signalr/                           # SignalR connection manager
│   │   └── validators/                        # Zod şemaları
│   │
│   ├── types/                                 # TypeScript tip tanımları
│   └── styles/                                # Global stiller
│
├── public/
│   ├── robots.txt
│   ├── sitemap.xml
│   └── manifest.json
│
├── next.config.ts
├── tailwind.config.ts
├── tsconfig.json
└── package.json
```

### 12.2 SSR / SSG Stratejisi

| Sayfa | Strateji | Gerekçe |
|---|---|---|
| Ana sayfa | SSG + ISR (1 saat) | SEO, performans |
| Kategori sayfaları | SSG + ISR (1 saat) | SEO, statik içerik |
| Sağlayıcı profil | SSR | Dinamik veri (rating, müsaitlik) |
| Arama sonuçları | Client-side | Konum bazlı, anlık güncelleme |
| İlan detay | SSR | SEO + dinamik teklif sayısı |
| Dashboard / Panel sayfaları | Client-side | Auth gerekli, dinamik veri |

### 12.3 SEO & AEO

**Meta Tag Yönetimi (Next.js Metadata API):**
```typescript
// app/(public)/providers/[id]/page.tsx
export async function generateMetadata({ params }): Promise<Metadata> {
  const provider = await getProvider(params.id);
  return {
    title: `${provider.companyName} - ${provider.category} | EnYakin360`,
    description: provider.description,
    openGraph: { ... },
    alternates: { canonical: `https://enyakin360.com/providers/${params.id}` },
  };
}
```

**JSON-LD Yapılandırılmış Veri (Schema.org):**
```json
{
  "@context": "https://schema.org",
  "@type": "LocalBusiness",
  "name": "ABC Çekici Hizmetleri",
  "description": "7/24 çekici hizmeti",
  "address": { "@type": "PostalAddress", "addressLocality": "İstanbul", "addressRegion": "Kadıköy" },
  "geo": { "@type": "GeoCoordinates", "latitude": 41.0, "longitude": 29.0 },
  "aggregateRating": { "@type": "AggregateRating", "ratingValue": "4.5", "reviewCount": "120" },
  "openingHours": "Mo-Su 00:00-23:59"
}
```

**AEO (Answer Engine Optimization):**
- Kategori sayfalarında FAQ schema
- Hizmet açıklamalarında HowTo schema
- Breadcrumb schema tüm sayfalarda
- `robots.txt` ve `sitemap.xml` otomatik oluşturma

### 12.4 Harita Entegrasyonu

```typescript
// components/maps/SearchMap.tsx
// Google Maps JavaScript API + SignalR ile canlı konum
// - Kullanıcı konumu (GPS / manuel seçim)
// - Yakındaki sağlayıcılar (marker cluster)
// - Canlı konum güncelleme (SignalR → marker hareketi)
// - ETA hesaplama (Google Directions API)
// - Marker tıklama → sağlayıcı profil popup
```

---

## 12A. Admin Panel Mimarisi — ASP.NET Core MVC

Admin paneli, backend solution içinde ayrı bir `EnYakin360.AdminPanel` projesi olarak Clean Architecture bütünlüğü içinde yer alır. Application ve Infrastructure katmanlarını doğrudan referans alarak MediatR üzerinden CQRS handler'lara erişir.

### 12A.1 Mimari Bağlantı

```
EnYakin360.AdminPanel (MVC)
  ├── References: Application, Infrastructure, SharedKernel
  ├── DI: Application + Infrastructure servislerini kaydeder
  ├── Controller'lar MediatR.ISender üzerinden Command/Query gönderir
  └── Razor View'lar ViewModel'ler ile render edilir
```

```csharp
// AdminPanel/Controllers/ProviderManagementController.cs
[Authorize(Roles = "Admin")]
public class ProviderManagementController : Controller
{
    private readonly ISender _sender;

    public ProviderManagementController(ISender sender) => _sender = sender;

    public async Task<IActionResult> Pending(CancellationToken ct)
    {
        var result = await _sender.Send(new GetPendingProvidersQuery(), ct);
        return View(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        await _sender.Send(new ApproveProviderCommand(id), ct);
        TempData["Success"] = "Hizmet sağlayıcı onaylandı.";
        return RedirectToAction(nameof(Pending));
    }
}
```

### 12A.2 Sayfa Yapısı

| Controller | Sayfa | Açıklama |
|---|---|---|
| Dashboard | `/admin` | Genel istatistikler, bekleyen işlemler özeti |
| ProviderManagement | `/admin/providers/pending` | Onay bekleyen sağlayıcılar listesi |
| | `/admin/providers/{id}` | Sağlayıcı detay (belgeler, abonelik, geçmiş şikayetler) |
| DocumentApproval | `/admin/documents` | Onay bekleyen belgeler |
| | `/admin/documents/expiring` | Süresi dolacak belgeler |
| Complaint | `/admin/complaints` | Şikayet listesi (öncelik sıralı) |
| | `/admin/complaints/{id}` | Şikayet detay + çözümleme |
| SubscriptionPlan | `/admin/plans` | Plan CRUD (isim, fiyat, kota, özellikler) |
| DiscountCode | `/admin/discount-codes` | İndirim kodu CRUD |
| Category | `/admin/categories` | Hizmet kategorisi CRUD |
| DocumentType | `/admin/document-types` | Belge türü CRUD (zorunlu/opsiyonel) |
| Dispatch | `/admin/dispatch` | Call center dispatch ekranı (canlı harita + liste) |

### 12A.3 Call Center Dispatch Ekranı

```html
<!-- Views/Dispatch/Index.cshtml -->
<!-- Split-view: Sol panel (sağlayıcı listesi) + Sağ panel (Google Maps canlı harita) -->
<!-- SignalR JS client ile sağlayıcı konumları gerçek zamanlı güncellenir -->
<!-- Operatör: Şehir/ilçe filtreler → haritada marker'lar güncellenir -->
<!-- Marker tıklama → sağlayıcı detay popup → "Yönlendir" butonu -->
```

```javascript
// wwwroot/js/dispatch.js
// SignalR bağlantısı ile LocationHub'dan canlı konum dinleme
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/location")
    .withAutomaticReconnect()
    .build();

connection.on("ReceiveProviderLocation", (providerId, lat, lng) => {
    updateMarkerPosition(providerId, lat, lng);
});
```

### 12A.4 Kimlik & Güvenlik

- Admin paneli ASP.NET Core Identity **Cookie Authentication** kullanır (API'den farklı olarak JWT değil)
- Tüm controller'lar `[Authorize(Roles = "Admin")]` attribute ile korunur
- CSRF koruması: `[ValidateAntiForgeryToken]` tüm POST/PUT/DELETE action'larda
- Admin paneli ayrı subdomain'de çalışır: `https://admin.enyakin360.com`
- IP kısıtlaması (opsiyonel): Sadece belirli IP adreslerinden erişim

---

## 13. Mobil Uygulama Mimarisi — Flutter

### 13.1 Proje Yapısı

```
enyakin360_mobile/
├── lib/
│   ├── main.dart
│   ├── app/
│   │   ├── app.dart                           # MaterialApp + GoRouter
│   │   ├── theme/                             # Tema tanımları
│   │   └── di/                                # Dependency injection (Riverpod providers)
│   │
│   ├── core/
│   │   ├── network/
│   │   │   ├── api_client.dart                # Dio instance + interceptors
│   │   │   ├── api_endpoints.dart
│   │   │   └── signalr_service.dart           # SignalR connection manager
│   │   ├── storage/
│   │   │   ├── secure_storage.dart            # Token depolama
│   │   │   └── local_cache.dart               # Hive ile offline cache
│   │   ├── location/
│   │   │   └── background_location_service.dart  # Arka plan GPS takibi
│   │   ├── notifications/
│   │   │   └── fcm_service.dart               # Firebase Cloud Messaging
│   │   └── utils/
│   │
│   ├── features/
│   │   ├── auth/
│   │   │   ├── data/                          # Repository impl, data sources
│   │   │   ├── domain/                        # Entity, repository interface, use cases
│   │   │   └── presentation/                  # Pages, widgets, controllers/notifiers
│   │   ├── search/                            # Hizmet arama + harita
│   │   ├── providers/                         # Sağlayıcı profil görüntüleme
│   │   ├── listings/                          # İlan oluşturma, listeleme
│   │   ├── bids/                              # Teklif yönetimi
│   │   ├── dashboard/                         # Müşteri dashboard
│   │   ├── provider_panel/                    # Sağlayıcı paneli
│   │   │   ├── profile/
│   │   │   ├── documents/
│   │   │   ├── subscription/
│   │   │   ├── statistics/
│   │   │   └── location_sharing/              # Canlı konum paylaşımı
│   │   ├── history/                           # Hizmet geçmişi
│   │   ├── reviews/                           # Yorum & puanlama
│   │   ├── complaints/                        # Şikayet
│   │   └── notifications/                     # Bildirimler
│   │
│   └── shared/
│       ├── widgets/                           # Ortak UI bileşenleri
│       ├── models/                            # Paylaşılan DTO'lar
│       └── extensions/
│
├── android/
├── ios/
├── test/
├── pubspec.yaml
└── analysis_options.yaml
```

### 13.2 Arka Plan Konum Takibi (Hizmet Sağlayıcı Modu)

```dart
// core/location/background_location_service.dart
// flutter_background_geolocation paketi ile:
// - Sağlayıcı "Müsait" moduna geçtiğinde arka plan konum izleme başlar
// - Her 15 saniyede bir konum güncelleme API'ye ve SignalR'a gönderilir
// - Pil optimizasyonu: distance filter (50m), activity recognition
// - "Müsait Değil" veya uygulama kapatılınca izleme durur
// - Android: Foreground Service + Notification
// - iOS: Background Location Updates capability
```

### 13.3 Platform Spesifik Özellikler

| Özellik | Android | iOS |
|---|---|---|
| GPS arka plan izleme | Foreground Service | Background Modes |
| Doğrudan telefon arama | `url_launcher` | `url_launcher` |
| Push bildirim | FCM | APNs via FCM |
| Dosya yükleme | `image_picker` + `file_picker` | `image_picker` + `file_picker` |
| Yerel depolama | SharedPreferences + Hive | SharedPreferences + Hive |
| Deep linking | App Links | Universal Links |

---

## 14. İş Akışları

### 14.1 Acil Talep Akışı

```
Müşteri (Misafir/Kayıtlı)
  │
  ├── [Mobil] GPS ile konum al
  │   veya
  ├── [Web] Şehir/İlçe seç veya haritadan seç
  │
  ▼
Yakın sağlayıcılar listelenir (konum + kategori + müsaitlik filtresi)
  │
  ├── [Üst Plan Sağlayıcı]
  │     ├── Telefon numarası görünür
  │     ├── "Hemen Ara" → doğrudan arama
  │     └── Sistem: arama istatistiği kaydedilir
  │         └── Kayıtlı müşteri ise: ServiceHistory oluşturulur
  │
  └── [Alt Plan Sağlayıcı]
        ├── Telefon numarası gizli
        ├── "Yönlendir" → CallCenter dispatch oluşturulur
        ├── Operatör: Dispatch ekranında canlı haritada sağlayıcıları görür
        ├── Operatör: Uygun sağlayıcıyı seçer → SMS + Push gönderilir
        └── Müşteriye bilgilendirici SMS gönderilir (sağlayıcı adı, ETA)
```

### 14.2 Planlı Talep (İlan → Teklif → Kabul) Akışı

```
Kayıtlı Müşteri
  │
  ▼
İlan Oluştur (hizmet türü, lokasyon, tarih, açıklama, fotoğraf, bütçe, teklif süresi)
  │
  ▼
İlan yayına girer → Status: Active
  │
  ├── RabbitMQ: listing.created.request event → bölgedeki sağlayıcılara bildirim
  │
  ▼
Sağlayıcılar teklif verir (fiyat + not)
  │
  ├── RabbitMQ: listing.bid.placed event → müşteriye bildirim
  │
  ▼
Müşteri teklifleri karşılaştırır (fiyat, puan, profil)
  │
  ├── Teklif kabul → Bid.Status: Accepted, diğerleri: AutoRejected
  │     ├── İlan: Status → Accepted
  │     ├── ServiceHistory oluşturulur
  │     ├── Sağlayıcıya bildirim + iletişim bilgisi paylaşılır
  │     └── Hizmet sonrası → karşılıklı yorum/puanlama aktif olur
  │
  ├── BidDeadline doldu, teklif yok/hepsi reddedildi
  │     ├── İlan: Status → Expired
  │     └── Müşteri: Yenileyebilir (Active'e döner) veya iptal edebilir
  │
  └── Müşteri iptal etti → Status: Cancelled
```

### 14.3 Hizmet Sağlayıcı Kayıt & Onay Akışı

```
Kullanıcı (yeni kayıt veya mevcut müşteri)
  │
  ▼
Hizmet sağlayıcı kayıt formu doldurulur
  │
  ├── Kişisel/firma bilgileri
  ├── Hizmet kategorileri seçilir
  ├── Hizmet bölgeleri seçilir (şehir + ilçe)
  ├── Dinamik belge listesi gösterilir → belgeler yüklenir
  └── Abonelik planı seçilir → indirim kodu → ödeme
  │
  ▼
Profil: Status → PendingApproval
  │
  ├── RabbitMQ: document.uploaded → admin'e bildirim
  │
  ▼
Admin panelinde "Onay Bekleyenler" listesine düşer
  │
  ├── Admin belgeleri inceler + ödeme durumunu kontrol eder
  │
  ├── [Onaylandı]
  │     ├── Status → Active
  │     ├── Sağlayıcıya bildirim + SMS
  │     └── Platform üzerinde listelerde yayına girer
  │
  └── [Reddedildi / Eksik belge]
        ├── Status → RevisionRequired
        ├── Sağlayıcıya eksik belge bildirimi
        └── Sağlayıcı belgeyi düzeltip tekrar yükler → PendingApproval'a döner
```

### 14.4 Abonelik Lifecycle

```
Sağlayıcı: Abonelik satın alır
  │
  ▼
Subscription.Status: Active, EndDate belirlenir
  │
  ├── EndDate - 7 gün → RabbitMQ: subscription.expiring.7days → SMS + Push
  ├── EndDate - 1 gün → RabbitMQ: subscription.expiring.1day → SMS + Push
  │
  ├── [Yenilendi]
  │     └── EndDate güncellenir, dönem sıfırlanır, fatura oluşturulur
  │
  ├── [Yükseltildi]
  │     ├── Yeni plan anında geçerli olur
  │     ├── Fark ücreti / tam ücret ödenir
  │     └── Fatura oluşturulur
  │
  └── [Süre doldu]
        ├── Subscription.Status → Expired
        ├── ServiceProviderProfile.Status → Passive
        ├── Listelerde görünmez, iletişim butonları devre dışı
        ├── Mevcut ilanlar pasife alınır
        │
        ├── [30 gün içinde yenilendi]
        │     ├── Status → Active, ilanlar yeniden yayına girer
        │     └── Sağlayıcıya bildirim
        │
        └── [30 gün geçti, yenilenmedi]
              ├── Profil + ilanlar arşivlenir
              └── Sağlayıcıya bilgilendirilme bildirimi
```

### 14.5 Belge Lifecycle

```
Sağlayıcı: Belge yükler (geçerlilik tarihi ile)
  │
  ▼
Document.Status: Pending
  │
  ├── Admin onayı → Status: Approved
  └── Admin reddi → Status: Rejected + sebep bildirimi
  │
  ▼ (Approved belge için)
  │
  ├── ExpiryDate - 30 gün → RabbitMQ: document.expiring.30days → sağlayıcı uyarı
  │
  └── ExpiryDate doldu
        ├── ServiceProviderProfile.Status → DocumentUpdateRequired
        ├── Profil listelerde görünür ama uyarı etiketi gösterilir
        ├── Admin'e bildirim
        │
        └── [Yeni belge yüklendi + admin onayı]
              └── Status → Active (önceki durum Active idiyse)
```

### 14.6 Misafirden Kayıtlı Üyeliğe Geçiş

```
Misafir kullanıcı uygulamada hizmet arar
  │
  ├── Sağlayıcı profili görüntüler ✅
  ├── Yorum yapmak / ilan oluşturmak ister ❌
  │
  ▼
Sistem: "Bu işlem için kayıt gerekli" bilgi ekranı
  │
  ▼
"Kayıt Ol" → ad soyad, telefon(zorunlu), e-posta(opsiyonel), şifre
  │
  ▼
OTP gönderilir → doğrulama → hesap aktif
  │
  ▼
Otomatik giriş → kaldığı sayfaya yönlendirilir
```

### 14.7 Call Center Dispatch Akışı

```
Müşteri: Call center'ı arar
  │
  ▼
Operatör: Dispatch ekranını açar
  │
  ├── Müşteri bilgileri girilir (telefon, ad, şehir, ilçe, kategori)
  ├── Kayıtlı müşteri ise eşleştirilir
  │
  ▼
Sistem: O bölgedeki aktif + müsait sağlayıcıları getirir
  │
  ├── İnteraktif harita: Canlı konum marker'ları (SignalR ile anlık güncelleme)
  ├── Liste görünümü: Mesafe, ETA, puan, profil bilgisi
  │
  ▼
Operatör: Uygun sağlayıcıyı seçer → "Yönlendir"
  │
  ├── Sağlayıcıya: Push + SMS (müşteri bilgisi, konum)
  ├── Müşteriye: SMS (sağlayıcı adı, tahmini varış süresi)
  └── Dispatch.Status → Assigned
  │
  ▼
Hizmet tamamlandığında: Dispatch.Status → Completed
  └── Kayıtlı müşteri ise ServiceHistory oluşturulur
```

### 14.8 Şikayet Yönetimi Akışı

```
Kayıtlı müşteri: Geçmiş → Hizmet seç → "Şikayet Oluştur"
  │
  ├── Konu, açıklama, kanıt (fotoğraf/video) yüklenir
  │
  ▼
Complaint.Status: Pending, TicketNumber atanır
  │
  ├── Müşteriye: Başvuru numarası + bilgilendirme
  ├── Admin'e: Yeni şikayet bildirimi
  │
  ▼
Admin: Şikayeti inceler (müşteri beyanı, kanıtlar, sağlayıcı geçmişi)
  │
  ├── [Haklı bulundu]
  │     ├── Complaint.Status → Resolved
  │     ├── Sağlayıcı hesabı askıya alınabilir (Status → Suspended)
  │     ├── Askıya alma sebebi kayıt altına alınır
  │     └── Müşteriye sonuç bildirimi
  │
  └── [Reddedildi]
        ├── Complaint.Status → Dismissed
        └── Müşteriye bilgilendirme
```

---

## 15. Güvenlik

### 15.1 OWASP Top 10 Önlemleri

| OWASP Riski | Önlem |
|---|---|
| A01: Broken Access Control | Role + Policy-based authorization, resource ownership kontrolü |
| A02: Cryptographic Failures | HTTPS zorunlu, bcrypt password hashing, token encryption |
| A03: Injection | EF Core parametrized queries, FluentValidation input sanitization |
| A04: Insecure Design | Threat modeling, abuse case analizi (sahte ilan, sahte yorum engelleme) |
| A05: Security Misconfiguration | Environment-specific config, default credential yok, CORS strict policy |
| A06: Vulnerable Components | Dependabot, NuGet/npm audit, güncel paket versiyonları |
| A07: Identity & Auth Failures | Rate limiting (login), OTP brute force koruması, refresh token rotation |
| A08: Data Integrity Failures | Signed JWT, integrity check, CI/CD pipeline güvenliği |
| A09: Logging & Monitoring | Serilog yapısal loglama, güvenlik event'leri izleme |
| A10: SSRF | URL allowlist, harici istek kısıtlaması |

### 15.2 Dosya Yükleme Güvenliği

```
- İzin verilen dosya türleri: .jpg, .jpeg, .png, .pdf, .webp
- Maksimum dosya boyutu: 10 MB (belge), 5 MB (fotoğraf)
- Dosya içeriği Content-Type header + magic bytes ile doğrulanır
- Dosya adı UUID ile yeniden adlandırılır (path traversal engelleme)
- Yükleme ayrı storage servise yönlendirilir (API sunucusunda tutulmaz)
```

### 15.3 Rate Limiting

```
- Login: 5 istek / dakika / IP
- OTP gönderme: 3 istek / 5 dakika / telefon numarası
- API genel: 100 istek / dakika / kullanıcı
- Arama: 30 istek / dakika / IP
- Dosya yükleme: 10 istek / dakika / kullanıcı
```

### 15.4 CORS Policy

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Production", policy =>
    {
        policy.WithOrigins(
                "https://enyakin360.com",
                "https://www.enyakin360.com",
                "https://admin.enyakin360.com")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
```

---

## 16. Zamanlı Görevler (Background Jobs)

| Görev | Zamanlama | Açıklama |
|---|---|---|
| Abonelik hatırlatma (7 gün) | Günlük 09:00 | EndDate - 7 gün olan aboneliklere bildirim |
| Abonelik hatırlatma (1 gün) | Günlük 09:00 | EndDate - 1 gün olan aboneliklere bildirim |
| Abonelik süre dolumu | Günlük 00:01 | Süresi dolan abonelikleri Expired/Passive yap |
| Abonelik arşivleme (30 gün) | Günlük 02:00 | 30 gün pasif olan profilleri arşivle |
| İlan süre dolumu | Saatlik | BidDeadline / PreferredDate geçmiş ilanları Expired yap |
| Belge süresi hatırlatma (30 gün) | Günlük 09:00 | ExpiryDate - 30 gün olan belgelere uyarı |
| Belge süre dolumu | Günlük 00:01 | Süresi dolan belgeleri işaretle, profil durumunu güncelle |
| Konum temizliği | 5 dakikada bir | 5 dakikadır güncellenmemiş konumları Redis'ten sil |
| İstatistik özeti | Haftasonu / aybaşı | Sağlayıcılara periyodik rapor gönder |

---

## 17. Deployment & Altyapı

### 17.1 Docker Compose (Geliştirme)

```yaml
services:
  api:
    build: ./src/EnYakin360.WebApi
    ports: ["5000:8080"]
    depends_on: [mssql, redis, rabbitmq]
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=...
      - Redis__ConnectionString=redis:6379
      - RabbitMQ__HostName=rabbitmq

  admin:
    build: ./src/EnYakin360.AdminPanel
    ports: ["5010:8080"]
    depends_on: [mssql, redis, rabbitmq]
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - ConnectionStrings__DefaultConnection=...
      - Redis__ConnectionString=redis:6379
      - RabbitMQ__HostName=rabbitmq

  mssql:
    image: mcr.microsoft.com/mssql/server:2022-latest
    ports: ["1433:1433"]
    volumes: ["mssql-data:/var/opt/mssql"]

  redis:
    image: redis:7-alpine
    ports: ["6379:6379"]

  rabbitmq:
    image: rabbitmq:3.13-management-alpine
    ports: ["5672:5672", "15672:15672"]

  seq:
    image: datalust/seq:latest
    ports: ["5341:80"]

volumes:
  mssql-data:
```

### 17.2 Environment Konfigürasyonu

| Ortam | API URL | Admin Panel URL | Veritabanı | Log Seviyesi |
|---|---|---|---|---|
| Development | `https://localhost:5001` | `https://localhost:5011` | Local MSSQL | Debug |
| Staging | `https://api-staging.enyakin360.com` | `https://admin-staging.enyakin360.com` | Staging DB | Information |
| Production | `https://api.enyakin360.com` | `https://admin.enyakin360.com` | Production DB (replicated) | Warning |

### 17.3 CI/CD Pipeline (GitHub Actions)

```
push → main branch
  │
  ├── Build (.NET restore + build)
  ├── Test (dotnet test)
  ├── Code Analysis (SonarQube / CodeQL)
  ├── Docker Build + Push
  └── Deploy to staging / production
```

---

## 18. Senaryo Kapsam Doğrulama

| # | Senaryo | Kapsayan Bileşenler |
|---|---|---|
| 1 | Misafir — Acil çekici (call center) | Search API, CallCenter Dispatch, SignalR LocationHub, SMS |
| 2 | Kayıtlı müşteri — Üst plan doğrudan arama | Search API, Provider profil (telefon görünür), ProviderCallStatistic |
| 3 | Sağlayıcı — Boş kapasite ilanı | Listings API (CapacityAnnouncement), Subscription kota kontrolü |
| 4 | Sağlayıcı — Rapor görüntüleme | Statistics API, PdfReportService |
| 5 | Müşteri — Yorum ve puanlama | Reviews API, ServiceHistory doğrulama |
| 6 | Sağlayıcı — Kayıt ve belge onayı | Auth API, Documents API, Subscriptions API, Admin onay akışı |
| 7 | Misafir → Kayıtlı üyelik geçişi | Auth API (register + OTP), UI redirect |
| 8 | Müşteri — Talep ilanı ve teklif yönetimi | Listings API (CustomerRequest), Bids API, Notification events |
| 9 | Müşteri — Hizmet geçmişi ve şikayet | ServiceHistory API, Complaints API |
| 10 | Sağlayıcı — Abonelik yenileme/yükseltme | Subscriptions API (renew/upgrade), Invoice, DiscountCode |
| 11 | Sağlayıcı — Müşteri ilanına teklif verme | Listings (open), Bids API (place), Notification |
| 12 | Admin — Belge onayı | Admin API (providers/pending, documents/approve), Notification |
| 13 | Admin — Şikayet inceleme, hesap askıya alma | Admin API (complaints, suspend), Notification |
| 14 | Admin — Plan ve indirim kodu yönetimi | Admin API (plans CRUD, discount-codes CRUD) |
