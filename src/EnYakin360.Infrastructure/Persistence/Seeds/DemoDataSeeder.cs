using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EnYakin360.Infrastructure.Persistence.Seeds;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            // Skip if demo data already exists
            if (await context.SubscriptionPlans.AnyAsync()) return;

            var now = DateTime.UtcNow;

            // ── 1. Subscription Plans ──
            var plans = new List<SubscriptionPlan>
            {
                new() { Name = "Başlangıç", Description = "Küçük işletmeler için ideal plan", MonthlyPrice = 299, YearlyPrice = 2990, MonthlyListingQuota = 10, FeaturedListingQuota = 1, PhotoUploadLimit = 5, IsPhoneNumberVisible = false, HasStatisticsAccess = false, HasCallCenterAccess = false, IsActive = true, SortOrder = 1, CreatedAt = now },
                new() { Name = "Profesyonel", Description = "Büyüyen işletmeler için kapsamlı plan", MonthlyPrice = 599, YearlyPrice = 5990, MonthlyListingQuota = 30, FeaturedListingQuota = 5, PhotoUploadLimit = 15, IsPhoneNumberVisible = true, HasStatisticsAccess = true, HasCallCenterAccess = false, IsActive = true, SortOrder = 2, CreatedAt = now },
                new() { Name = "Kurumsal", Description = "Tüm özelliklerin dahil olduğu premium plan", MonthlyPrice = 999, YearlyPrice = 9990, MonthlyListingQuota = 100, FeaturedListingQuota = 20, PhotoUploadLimit = 50, IsPhoneNumberVisible = true, HasStatisticsAccess = true, HasCallCenterAccess = true, IsActive = true, SortOrder = 3, CreatedAt = now },
            };
            context.SubscriptionPlans.AddRange(plans);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} subscription plans.", plans.Count);

            // ── 2. Discount Codes ──
            var discountCodes = new List<DiscountCode>
            {
                new() { Id = Guid.NewGuid(), Code = "HOSGELDIN20", DiscountType = DiscountType.Percentage, DiscountValue = 20, ValidFrom = now.AddMonths(-1), ValidUntil = now.AddMonths(3), MaxUsageCount = 100, CurrentUsageCount = 12, IsActive = true, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Code = "YAZ2026", DiscountType = DiscountType.Percentage, DiscountValue = 15, ValidFrom = now, ValidUntil = now.AddMonths(2), MaxUsageCount = 50, CurrentUsageCount = 3, IsActive = true, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Code = "SABIT100", DiscountType = DiscountType.FixedAmount, DiscountValue = 100, ValidFrom = now.AddMonths(-2), ValidUntil = now.AddMonths(1), MaxUsageCount = 200, CurrentUsageCount = 45, IsActive = true, CreatedAt = now },
                new() { Id = Guid.NewGuid(), Code = "ESKIKOD", DiscountType = DiscountType.Percentage, DiscountValue = 10, ValidFrom = now.AddMonths(-6), ValidUntil = now.AddMonths(-1), MaxUsageCount = 30, CurrentUsageCount = 30, IsActive = false, CreatedAt = now.AddMonths(-6) },
            };
            context.DiscountCodes.AddRange(discountCodes);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} discount codes.", discountCodes.Count);

            // ── 3. Customer Users ──
            var customers = new List<(ApplicationUser user, string password)>
            {
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905551110001", PhoneNumber = "+905551110001", PhoneNumberConfirmed = true, Email = "ahmet.yilmaz@test.com", EmailConfirmed = true, FirstName = "Ahmet", LastName = "Yılmaz", UserType = UserType.Customer, IsActive = true, CreatedAt = now }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905551110002", PhoneNumber = "+905551110002", PhoneNumberConfirmed = true, Email = "fatma.demir@test.com", EmailConfirmed = true, FirstName = "Fatma", LastName = "Demir", UserType = UserType.Customer, IsActive = true, CreatedAt = now }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905551110003", PhoneNumber = "+905551110003", PhoneNumberConfirmed = true, Email = "mehmet.kaya@test.com", EmailConfirmed = true, FirstName = "Mehmet", LastName = "Kaya", UserType = UserType.Customer, IsActive = true, CreatedAt = now }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905551110004", PhoneNumber = "+905551110004", PhoneNumberConfirmed = true, Email = "ayse.celik@test.com", EmailConfirmed = true, FirstName = "Ayşe", LastName = "Çelik", UserType = UserType.Customer, IsActive = false, CreatedAt = now.AddMonths(-2) }, "Test123!"),
            };

            foreach (var (user, pwd) in customers)
            {
                var result = await userManager.CreateAsync(user, pwd);
                if (result.Succeeded) await userManager.AddToRoleAsync(user, "Customer");
            }

            // Customer Profiles
            var istanbul = await context.Cities.FirstAsync(c => c.Name == "İstanbul");
            var istanbulDistrict = await context.Districts.FirstAsync(d => d.CityId == istanbul.Id);
            var ankara = await context.Cities.FirstAsync(c => c.Name == "Ankara");
            var ankaraDistrict = await context.Districts.FirstAsync(d => d.CityId == ankara.Id);

            var customerProfiles = new List<CustomerProfile>
            {
                new() { Id = Guid.NewGuid(), UserId = customers[0].user.Id, CityId = istanbul.Id, DistrictId = istanbulDistrict.Id, CreatedAt = now },
                new() { Id = Guid.NewGuid(), UserId = customers[1].user.Id, CityId = ankara.Id, DistrictId = ankaraDistrict.Id, CreatedAt = now },
                new() { Id = Guid.NewGuid(), UserId = customers[2].user.Id, CityId = istanbul.Id, DistrictId = istanbulDistrict.Id, CreatedAt = now },
                new() { Id = Guid.NewGuid(), UserId = customers[3].user.Id, CityId = ankara.Id, DistrictId = ankaraDistrict.Id, CreatedAt = now.AddMonths(-2) },
            };
            context.CustomerProfiles.AddRange(customerProfiles);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} customers.", customers.Count);

            // ── 4. Service Provider Users ──
            var providerUsers = new List<(ApplicationUser user, string password)>
            {
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905552220001", PhoneNumber = "+905552220001", PhoneNumberConfirmed = true, Email = "hakan.oto@test.com", EmailConfirmed = true, FirstName = "Hakan", LastName = "Arslan", UserType = UserType.ServiceProvider, IsActive = true, CreatedAt = now }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905552220002", PhoneNumber = "+905552220002", PhoneNumberConfirmed = true, Email = "murat.cekici@test.com", EmailConfirmed = true, FirstName = "Murat", LastName = "Öztürk", UserType = UserType.ServiceProvider, IsActive = true, CreatedAt = now }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905552220003", PhoneNumber = "+905552220003", PhoneNumberConfirmed = true, Email = "ali.vinc@test.com", EmailConfirmed = true, FirstName = "Ali", LastName = "Koç", UserType = UserType.ServiceProvider, IsActive = true, CreatedAt = now }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905552220004", PhoneNumber = "+905552220004", PhoneNumberConfirmed = true, Email = "veli.nakliyat@test.com", EmailConfirmed = true, FirstName = "Veli", LastName = "Şahin", UserType = UserType.ServiceProvider, IsActive = true, CreatedAt = now.AddMonths(-3) }, "Test123!"),
                (new ApplicationUser { Id = Guid.NewGuid(), UserName = "+905552220005", PhoneNumber = "+905552220005", PhoneNumberConfirmed = true, Email = "kemal.forklift@test.com", EmailConfirmed = true, FirstName = "Kemal", LastName = "Yıldız", UserType = UserType.ServiceProvider, IsActive = true, CreatedAt = now.AddMonths(-1) }, "Test123!"),
            };

            foreach (var (user, pwd) in providerUsers)
            {
                var result = await userManager.CreateAsync(user, pwd);
                if (result.Succeeded) await userManager.AddToRoleAsync(user, "ServiceProvider");
            }

            // ── 5. Service Provider Profiles ──
            var categories = await context.ServiceCategories.ToListAsync();
            var cekiciCat = categories.First(c => c.Slug == "cekici");
            var vincCat = categories.First(c => c.Slug == "vinc");
            var nakliyatCat = categories.First(c => c.Slug == "evden-eve-nakliyat");
            var forkliftCat = categories.First(c => c.Slug == "forklift");
            var lastikciCat = categories.First(c => c.Slug == "lastikci");

            var providers = new List<ServiceProviderProfile>
            {
                new() { Id = Guid.NewGuid(), UserId = providerUsers[0].user.Id, CompanyName = "Arslan Çekici Hizmetleri", Description = "7/24 profesyonel oto çekici hizmeti", ProviderType = ProviderType.Company, Status = ProviderStatus.Active, IsAvailable = true, CurrentLatitude = 41.0082, CurrentLongitude = 28.9784, TaxNumber = "1234567890", VehiclePlate = "34 ABC 123", VehicleInfo = "Mercedes Actros 2545", ActivatedAt = now.AddMonths(-2), WorkingHoursStart = new TimeOnly(0, 0), WorkingHoursEnd = new TimeOnly(23, 59), CreatedAt = now.AddMonths(-3) },
                new() { Id = Guid.NewGuid(), UserId = providerUsers[1].user.Id, CompanyName = "Öztürk Kurtarma", Description = "Acil yol yardım ve çekici servisi", ProviderType = ProviderType.Individual, Status = ProviderStatus.Active, IsAvailable = true, CurrentLatitude = 39.9334, CurrentLongitude = 32.8597, VehiclePlate = "06 XYZ 456", VehicleInfo = "Iveco Daily", ActivatedAt = now.AddMonths(-1), WorkingHoursStart = new TimeOnly(8, 0), WorkingHoursEnd = new TimeOnly(22, 0), CreatedAt = now.AddMonths(-2) },
                new() { Id = Guid.NewGuid(), UserId = providerUsers[2].user.Id, CompanyName = "Koç Vinç ve Kaldırma", Description = "Ağır yük kaldırma ve vinç hizmeti", ProviderType = ProviderType.Company, Status = ProviderStatus.PendingApproval, IsAvailable = false, TaxNumber = "9876543210", VehiclePlate = "34 VNC 789", VehicleInfo = "Liebherr LTM 1100", WorkingHoursStart = new TimeOnly(7, 0), WorkingHoursEnd = new TimeOnly(19, 0), CreatedAt = now.AddDays(-5) },
                new() { Id = Guid.NewGuid(), UserId = providerUsers[3].user.Id, CompanyName = "Şahin Nakliyat A.Ş.", Description = "Şehirlerarası ve şehir içi nakliye hizmeti", ProviderType = ProviderType.Company, Status = ProviderStatus.Suspended, IsAvailable = false, TaxNumber = "5555555555", SuspensionReason = "Müşteri şikayetleri nedeniyle askıya alındı", SuspendedAt = now.AddDays(-10), VehiclePlate = "35 NKL 321", VehicleInfo = "MAN TGS", WorkingHoursStart = new TimeOnly(6, 0), WorkingHoursEnd = new TimeOnly(20, 0), CreatedAt = now.AddMonths(-6) },
                new() { Id = Guid.NewGuid(), UserId = providerUsers[4].user.Id, CompanyName = "Yıldız Forklift Kiralama", Description = "Forklift kiralama ve operatör hizmeti", ProviderType = ProviderType.Individual, Status = ProviderStatus.PendingApproval, IsAvailable = false, VehiclePlate = "41 FRK 654", VehicleInfo = "Toyota 8FG25", CreatedAt = now.AddDays(-2) },
            };
            context.ServiceProviderProfiles.AddRange(providers);
            await context.SaveChangesAsync();

            // Provider-Category mappings
            var providerCategories = new List<ServiceProviderCategory>
            {
                new() { ProviderId = providers[0].Id, CategoryId = cekiciCat.Id, CreatedAt = now },
                new() { ProviderId = providers[0].Id, CategoryId = lastikciCat.Id, CreatedAt = now },
                new() { ProviderId = providers[1].Id, CategoryId = cekiciCat.Id, CreatedAt = now },
                new() { ProviderId = providers[2].Id, CategoryId = vincCat.Id, CreatedAt = now },
                new() { ProviderId = providers[3].Id, CategoryId = nakliyatCat.Id, CreatedAt = now },
                new() { ProviderId = providers[4].Id, CategoryId = forkliftCat.Id, CreatedAt = now },
            };
            context.ServiceProviderCategories.AddRange(providerCategories);

            // Provider-ServiceArea mappings
            var izmir = await context.Cities.FirstAsync(c => c.Name == "İzmir");
            var izmirDistrict = await context.Districts.FirstAsync(d => d.CityId == izmir.Id);
            var providerAreas = new List<ServiceProviderServiceArea>
            {
                new() { ProviderId = providers[0].Id, CityId = istanbul.Id, DistrictId = istanbulDistrict.Id, CreatedAt = now },
                new() { ProviderId = providers[1].Id, CityId = ankara.Id, DistrictId = ankaraDistrict.Id, CreatedAt = now },
                new() { ProviderId = providers[2].Id, CityId = istanbul.Id, DistrictId = istanbulDistrict.Id, CreatedAt = now },
                new() { ProviderId = providers[3].Id, CityId = izmir.Id, DistrictId = izmirDistrict.Id, CreatedAt = now },
                new() { ProviderId = providers[4].Id, CityId = istanbul.Id, DistrictId = istanbulDistrict.Id, CreatedAt = now },
            };
            context.ServiceProviderServiceAreas.AddRange(providerAreas);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} service providers.", providers.Count);

            // ── 6. Provider Documents ──
            var docTypes = await context.DocumentTypes.ToListAsync();
            var ruhsat = docTypes.First(d => d.Name == "Ruhsat");
            var sigorta = docTypes.First(d => d.Name == "Sigorta Poliçesi");
            var vergi = docTypes.First(d => d.Name == "Vergi Levhası");

            var documents = new List<ServiceProviderDocument>
            {
                new() { Id = Guid.NewGuid(), ProviderId = providers[0].Id, DocumentTypeId = ruhsat.Id, FileUrl = "/uploads/docs/ruhsat_arslan.pdf", FileName = "ruhsat_arslan.pdf", ContentType = "application/pdf", FileSizeBytes = 245000, ExpiryDate = now.AddYears(1), Status = DocumentStatus.Approved, ReviewedAt = now.AddMonths(-2), CreatedAt = now.AddMonths(-3) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[0].Id, DocumentTypeId = sigorta.Id, FileUrl = "/uploads/docs/sigorta_arslan.pdf", FileName = "sigorta_arslan.pdf", ContentType = "application/pdf", FileSizeBytes = 189000, ExpiryDate = now.AddDays(15), Status = DocumentStatus.Approved, ReviewedAt = now.AddMonths(-2), CreatedAt = now.AddMonths(-3) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[1].Id, DocumentTypeId = ruhsat.Id, FileUrl = "/uploads/docs/ruhsat_ozturk.pdf", FileName = "ruhsat_ozturk.pdf", ContentType = "application/pdf", FileSizeBytes = 312000, ExpiryDate = now.AddMonths(8), Status = DocumentStatus.Approved, ReviewedAt = now.AddMonths(-1), CreatedAt = now.AddMonths(-2) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[2].Id, DocumentTypeId = ruhsat.Id, FileUrl = "/uploads/docs/ruhsat_koc.pdf", FileName = "ruhsat_koc.pdf", ContentType = "application/pdf", FileSizeBytes = 275000, Status = DocumentStatus.Pending, CreatedAt = now.AddDays(-5) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[2].Id, DocumentTypeId = vergi.Id, FileUrl = "/uploads/docs/vergi_koc.pdf", FileName = "vergi_koc.pdf", ContentType = "application/pdf", FileSizeBytes = 198000, Status = DocumentStatus.Pending, CreatedAt = now.AddDays(-5) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[3].Id, DocumentTypeId = sigorta.Id, FileUrl = "/uploads/docs/sigorta_sahin.pdf", FileName = "sigorta_sahin.pdf", ContentType = "application/pdf", FileSizeBytes = 156000, ExpiryDate = now.AddDays(-30), Status = DocumentStatus.Rejected, RejectionReason = "Belge süresi dolmuş, güncel belge yükleyin", ReviewedAt = now.AddDays(-15), CreatedAt = now.AddMonths(-1) },
            };
            context.ServiceProviderDocuments.AddRange(documents);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} provider documents.", documents.Count);

            // ── 7. Subscriptions (for active providers) ──
            var subscriptions = new List<Subscription>
            {
                new() { Id = Guid.NewGuid(), ProviderId = providers[0].Id, PlanId = plans[1].Id, PlanSnapshotJson = "{}", BillingPeriod = BillingPeriod.Monthly, StartDate = now.AddMonths(-2), EndDate = now.AddMonths(10), Status = SubscriptionStatus.Active, PaidAmount = 599, PaymentMethod = "Kredi Kartı", UsedListingQuota = 8, UsedFeaturedQuota = 2, CreatedAt = now.AddMonths(-2) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[1].Id, PlanId = plans[0].Id, PlanSnapshotJson = "{}", BillingPeriod = BillingPeriod.Yearly, StartDate = now.AddMonths(-6), EndDate = now.AddMonths(6), Status = SubscriptionStatus.Active, PaidAmount = 2990, PaymentMethod = "Havale/EFT", UsedListingQuota = 5, UsedFeaturedQuota = 0, CreatedAt = now.AddMonths(-6) },
                new() { Id = Guid.NewGuid(), ProviderId = providers[3].Id, PlanId = plans[2].Id, PlanSnapshotJson = "{}", BillingPeriod = BillingPeriod.Monthly, StartDate = now.AddMonths(-8), EndDate = now.AddMonths(-1), Status = SubscriptionStatus.Expired, PaidAmount = 999, PaymentMethod = "Kredi Kartı", UsedListingQuota = 45, UsedFeaturedQuota = 10, CreatedAt = now.AddMonths(-8) },
            };
            context.Subscriptions.AddRange(subscriptions);
            await context.SaveChangesAsync();

            // Update provider subscription references
            providers[0].SubscriptionId = subscriptions[0].Id;
            providers[1].SubscriptionId = subscriptions[1].Id;
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} subscriptions.", subscriptions.Count);

            // ── 8. Invoices ──
            var invoices = new List<Invoice>
            {
                new() { Id = Guid.NewGuid(), SubscriptionId = subscriptions[0].Id, InvoiceNumber = "INV-2026-0001", Amount = 508.47m, TaxAmount = 90.53m, TotalAmount = 599m, Description = "Profesyonel Plan - Aylık Abonelik", IssuedAt = now.AddMonths(-2), CreatedAt = now.AddMonths(-2) },
                new() { Id = Guid.NewGuid(), SubscriptionId = subscriptions[0].Id, InvoiceNumber = "INV-2026-0002", Amount = 508.47m, TaxAmount = 90.53m, TotalAmount = 599m, Description = "Profesyonel Plan - Aylık Abonelik", IssuedAt = now.AddMonths(-1), CreatedAt = now.AddMonths(-1) },
                new() { Id = Guid.NewGuid(), SubscriptionId = subscriptions[1].Id, InvoiceNumber = "INV-2026-0003", Amount = 2533.90m, TaxAmount = 456.10m, TotalAmount = 2990m, Description = "Başlangıç Plan - Yıllık Abonelik", IssuedAt = now.AddMonths(-6), CreatedAt = now.AddMonths(-6) },
                new() { Id = Guid.NewGuid(), SubscriptionId = subscriptions[2].Id, InvoiceNumber = "INV-2025-0010", Amount = 847.46m, TaxAmount = 151.54m, TotalAmount = 999m, Description = "Kurumsal Plan - Aylık Abonelik", IssuedAt = now.AddMonths(-8), CreatedAt = now.AddMonths(-8) },
            };
            context.Invoices.AddRange(invoices);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} invoices.", invoices.Count);

            // ── 9. Listings ──
            var listings = new List<Listing>
            {
                new() { Id = Guid.NewGuid(), ListingType = ListingType.CustomerRequest, RequestType = RequestType.Urgent, Title = "Acil Çekici İhtiyacı - Kadıköy", Description = "Aracım yolda kaldı, acil çekici lazım", CategoryId = cekiciCat.Id, Status = ListingStatus.Active, CustomerId = customers[0].user.Id, Budget = 500, FromCityId = istanbul.Id, FromDistrictId = istanbulDistrict.Id, PreferredDate = now.AddHours(1), CreatedAt = now.AddHours(-1) },
                new() { Id = Guid.NewGuid(), ListingType = ListingType.CustomerRequest, RequestType = RequestType.Planned, Title = "Evden Eve Nakliyat - Ankara-İstanbul", Description = "3+1 daire eşyası taşınacak", CategoryId = nakliyatCat.Id, Status = ListingStatus.Active, CustomerId = customers[1].user.Id, Budget = 8000, FromCityId = ankara.Id, FromDistrictId = ankaraDistrict.Id, ToCityId = istanbul.Id, ToDistrictId = istanbulDistrict.Id, PreferredDate = now.AddDays(7), BidDeadline = now.AddDays(3), CreatedAt = now.AddDays(-1) },
                new() { Id = Guid.NewGuid(), ListingType = ListingType.CapacityAnnouncement, RequestType = RequestType.Planned, Title = "Vinç Hizmeti Müsait - İstanbul", Description = "100 tonluk mobil vinç, hafta içi müsait", CategoryId = vincCat.Id, Status = ListingStatus.Active, ProviderId = providers[0].Id, FromCityId = istanbul.Id, PreferredDate = now.AddDays(5), IsFeatured = true, ViewCount = 42, CreatedAt = now.AddDays(-3) },
                new() { Id = Guid.NewGuid(), ListingType = ListingType.CustomerRequest, RequestType = RequestType.Urgent, Title = "Lastik Patladı - E-5 Üzeri", Description = "Arka sağ lastik patladı, stepne yok", CategoryId = lastikciCat.Id, Status = ListingStatus.Accepted, CustomerId = customers[2].user.Id, Budget = 300, FromCityId = istanbul.Id, CreatedAt = now.AddDays(-2) },
                new() { Id = Guid.NewGuid(), ListingType = ListingType.CustomerRequest, RequestType = RequestType.Planned, Title = "Forklift Kiralama - 3 Gün", Description = "Depo düzenlemesi için 3 günlük forklift lazım", CategoryId = forkliftCat.Id, Status = ListingStatus.Expired, CustomerId = customers[0].user.Id, Budget = 4500, FromCityId = istanbul.Id, PreferredDate = now.AddDays(-10), ExpiredAt = now.AddDays(-3), CreatedAt = now.AddDays(-15) },
                new() { Id = Guid.NewGuid(), ListingType = ListingType.CustomerRequest, RequestType = RequestType.Planned, Title = "Ofis Taşıma - Kadıköy-Beylikdüzü", Description = "Küçük ofis taşınacak", CategoryId = nakliyatCat.Id, Status = ListingStatus.Cancelled, CustomerId = customers[3].user.Id, Budget = 3000, FromCityId = istanbul.Id, CreatedAt = now.AddDays(-20) },
            };
            context.Listings.AddRange(listings);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} listings.", listings.Count);

            // ── 10. Bids ──
            var bids = new List<Bid>
            {
                new() { Id = Guid.NewGuid(), ListingId = listings[0].Id, ProviderId = providers[0].Id, Price = 450, Note = "30 dakika içinde orada olabilirim", Status = BidStatus.Pending, CreatedAt = now.AddMinutes(-30) },
                new() { Id = Guid.NewGuid(), ListingId = listings[0].Id, ProviderId = providers[1].Id, Price = 550, Note = "45 dakika sürer yolda uzağım", Status = BidStatus.Pending, CreatedAt = now.AddMinutes(-20) },
                new() { Id = Guid.NewGuid(), ListingId = listings[1].Id, ProviderId = providers[3].Id, Price = 7500, Note = "Deneyimli ekipimizle hizmetinizdeyiz", Status = BidStatus.Pending, CreatedAt = now.AddHours(-5) },
                new() { Id = Guid.NewGuid(), ListingId = listings[3].Id, ProviderId = providers[0].Id, Price = 250, Note = "Hemen geliyorum", Status = BidStatus.Accepted, RespondedAt = now.AddDays(-2), CreatedAt = now.AddDays(-2) },
            };
            context.Bids.AddRange(bids);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} bids.", bids.Count);

            // ── 11. Service Histories ──
            var serviceHistories = new List<ServiceHistory>
            {
                new() { Id = Guid.NewGuid(), CustomerId = customers[2].user.Id, ProviderId = providers[0].Id, CategoryId = lastikciCat.Id, InteractionType = InteractionType.ListingBidAccepted, ListingId = listings[3].Id, BidId = bids[3].Id, Status = ServiceHistoryStatus.Completed, ServiceDate = now.AddDays(-2), CompletedAt = now.AddDays(-2).AddHours(1), Notes = "Lastik değişimi yapıldı", CreatedAt = now.AddDays(-2) },
                new() { Id = Guid.NewGuid(), CustomerId = customers[0].user.Id, ProviderId = providers[0].Id, CategoryId = cekiciCat.Id, InteractionType = InteractionType.DirectCall, Status = ServiceHistoryStatus.Completed, ServiceDate = now.AddDays(-15), CompletedAt = now.AddDays(-15).AddHours(2), Notes = "Araç kurtarma tamamlandı", CreatedAt = now.AddDays(-15) },
                new() { Id = Guid.NewGuid(), CustomerId = customers[1].user.Id, ProviderId = providers[1].Id, CategoryId = cekiciCat.Id, InteractionType = InteractionType.DirectCall, Status = ServiceHistoryStatus.Completed, ServiceDate = now.AddDays(-10), CompletedAt = now.AddDays(-10).AddHours(3), CreatedAt = now.AddDays(-10) },
                new() { Id = Guid.NewGuid(), CustomerId = customers[0].user.Id, ProviderId = providers[3].Id, CategoryId = nakliyatCat.Id, InteractionType = InteractionType.ListingBidAccepted, Status = ServiceHistoryStatus.Cancelled, ServiceDate = now.AddDays(-20), CreatedAt = now.AddDays(-20) },
            };
            context.ServiceHistories.AddRange(serviceHistories);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} service histories.", serviceHistories.Count);

            // ── 12. Reviews ──
            var reviews = new List<Review>
            {
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[0].Id, ReviewerUserId = customers[2].user.Id, TargetUserId = providerUsers[0].user.Id, ReviewerRole = ReviewerRole.Customer, Rating = 5, Comment = "Çok hızlı ve profesyonel hizmet, teşekkürler!", CreatedAt = now.AddDays(-1) },
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[0].Id, ReviewerUserId = providerUsers[0].user.Id, TargetUserId = customers[2].user.Id, ReviewerRole = ReviewerRole.ServiceProvider, Rating = 5, Comment = "Nazik ve anlayışlı müşteri", CreatedAt = now.AddDays(-1) },
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[1].Id, ReviewerUserId = customers[0].user.Id, TargetUserId = providerUsers[0].user.Id, ReviewerRole = ReviewerRole.Customer, Rating = 4, Comment = "İyi hizmet ama biraz geç geldi", CreatedAt = now.AddDays(-14) },
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[2].Id, ReviewerUserId = customers[1].user.Id, TargetUserId = providerUsers[1].user.Id, ReviewerRole = ReviewerRole.Customer, Rating = 3, Comment = "Fiyat biraz yüksekti ama iş kaliteli", CreatedAt = now.AddDays(-9) },
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[2].Id, ReviewerUserId = providerUsers[1].user.Id, TargetUserId = customers[1].user.Id, ReviewerRole = ReviewerRole.ServiceProvider, Rating = 4, Comment = "İyi müşteri", CreatedAt = now.AddDays(-9) },
            };
            context.Reviews.AddRange(reviews);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} reviews.", reviews.Count);

            // ── 13. Complaints ──
            var complaints = new List<Complaint>
            {
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[3].Id, ComplainantUserId = customers[0].user.Id, TargetProviderId = providers[3].Id, Subject = "Hizmet İptali", Description = "Randevu saatinde gelmedi, telefona çıkmıyor", Status = ComplaintStatus.Pending, TicketNumber = "TKT-2026-0001", CreatedAt = now.AddDays(-18) },
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[1].Id, ComplainantUserId = customers[0].user.Id, TargetProviderId = providers[0].Id, Subject = "Geç Kalma", Description = "30 dakika geç geldi, bilgilendirme yapmadı", Status = ComplaintStatus.UnderReview, TicketNumber = "TKT-2026-0002", CreatedAt = now.AddDays(-14) },
                new() { Id = Guid.NewGuid(), ServiceHistoryId = serviceHistories[2].Id, ComplainantUserId = customers[1].user.Id, TargetProviderId = providers[1].Id, Subject = "Fiyat Uyuşmazlığı", Description = "Anlaşılan fiyattan farklı ücret talep edildi", Status = ComplaintStatus.Resolved, TicketNumber = "TKT-2026-0003", Resolution = "Sağlayıcı ile görüşüldü, fark iade edildi", ResolvedAt = now.AddDays(-7), CreatedAt = now.AddDays(-10) },
            };
            context.Complaints.AddRange(complaints);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} complaints.", complaints.Count);

            // ── 14. Call Center Dispatches ──
            var adminUser = await userManager.Users.FirstAsync(u => u.Email == "admin@enyakin360.com");
            var dispatches = new List<CallCenterDispatch>
            {
                new() { Id = Guid.NewGuid(), OperatorUserId = adminUser.Id, CustomerPhoneNumber = "+905559990001", CustomerName = "Recep Bey", CustomerUserId = customers[0].user.Id, CategoryId = cekiciCat.Id, CityId = istanbul.Id, DistrictId = istanbulDistrict.Id, Latitude = 41.0082, Longitude = 28.9784, Status = DispatchStatus.Pending, Notes = "Araç yolun ortasında kalmış, acil müdahale gerekiyor", CreatedAt = now.AddHours(-2) },
                new() { Id = Guid.NewGuid(), OperatorUserId = adminUser.Id, CustomerPhoneNumber = "+905559990002", CustomerName = "Zeynep Hanım", CategoryId = lastikciCat.Id, CityId = ankara.Id, DistrictId = ankaraDistrict.Id, Latitude = 39.9334, Longitude = 32.8597, AssignedProviderId = providers[1].Id, Status = DispatchStatus.Assigned, EstimatedArrivalMinutes = 25, AssignedAt = now.AddHours(-1), Notes = "Arka lastik patlak", CreatedAt = now.AddHours(-1).AddMinutes(-30) },
                new() { Id = Guid.NewGuid(), OperatorUserId = adminUser.Id, CustomerPhoneNumber = "+905559990003", CustomerName = "Emre Bey", CategoryId = cekiciCat.Id, CityId = istanbul.Id, Status = DispatchStatus.Completed, AssignedProviderId = providers[0].Id, AssignedAt = now.AddDays(-1), CompletedAt = now.AddDays(-1).AddHours(1), Notes = "Motor arızası, servise çekildi", CreatedAt = now.AddDays(-1) },
                new() { Id = Guid.NewGuid(), OperatorUserId = adminUser.Id, CustomerPhoneNumber = "+905559990004", CustomerName = "Selin Hanım", CategoryId = vincCat.Id, CityId = istanbul.Id, Status = DispatchStatus.Cancelled, Notes = "Müşteri iptal etti", CreatedAt = now.AddDays(-3) },
            };
            context.CallCenterDispatches.AddRange(dispatches);
            await context.SaveChangesAsync();
            logger.LogInformation("Seeded {Count} call center dispatches.", dispatches.Count);

            logger.LogInformation("Demo data seeding completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding demo data.");
            throw;
        }
    }
}
