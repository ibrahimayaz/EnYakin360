using EnYakin360.Domain.Entities;
using EnYakin360.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EnYakin360.Infrastructure.Persistence.Seeds;

public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        try
        {
            await SeedRolesAsync(roleManager);
            await SeedAdminUserAsync(userManager, logger);
            await SeedServiceCategoriesAsync(context, logger);
            await SeedDocumentTypesAsync(context, logger);
            await SeedCitiesAndDistrictsAsync(context, logger);

            logger.LogInformation("Seed data completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    private static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
    {
        string[] roles = ["Admin", "SuperAdmin", "Customer", "ServiceProvider", "CallCenter"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new ApplicationRole(role));
            }
        }
    }

    private static async Task SeedAdminUserAsync(UserManager<ApplicationUser> userManager, ILogger logger)
    {
        const string adminPhone = "+905000000000";
        const string adminPassword = "Admin123!";
        const string adminEmail = "admin@enyakin360.com";

        var existingAdmin = await userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == adminPhone);
        if (existingAdmin != null) return;

        var admin = new ApplicationUser
        {
            UserName = adminPhone,
            PhoneNumber = adminPhone,
            PhoneNumberConfirmed = true,
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "System",
            LastName = "Admin",
            UserType = UserType.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(admin, adminPassword);
        if (result.Succeeded)
        {
            await userManager.AddToRolesAsync(admin, ["Admin", "SuperAdmin"]);
            logger.LogInformation("Admin user created. Phone: {Phone}, Password: {Password}", adminPhone, adminPassword);
        }
        else
        {
            logger.LogWarning("Failed to create admin user: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
        }
    }

    private static async Task SeedServiceCategoriesAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.ServiceCategories.AnyAsync()) return;

        var categories = new List<ServiceCategory>
        {
            new() { Name = "Çekici", Slug = "cekici", Description = "Araç çekme hizmeti", IconUrl = "fa-solid fa-truck-pickup", IsEmergency = true, IsActive = true, SortOrder = 1, CreatedAt = DateTime.UtcNow },
            new() { Name = "Çoklu Çekici", Slug = "coklu-cekici", Description = "Birden fazla araç çekme hizmeti", IconUrl = "fa-solid fa-trailer", IsEmergency = true, IsActive = true, SortOrder = 2, CreatedAt = DateTime.UtcNow },
            new() { Name = "Vinç", Slug = "vinc", Description = "Vinç hizmeti", IconUrl = "fa-solid fa-arrow-up-from-ground-water", IsEmergency = false, IsActive = true, SortOrder = 3, CreatedAt = DateTime.UtcNow },
            new() { Name = "Forklift", Slug = "forklift", Description = "Forklift hizmeti", IconUrl = "fa-solid fa-dolly", IsEmergency = false, IsActive = true, SortOrder = 4, CreatedAt = DateTime.UtcNow },
            new() { Name = "Evden Eve Nakliyat", Slug = "evden-eve-nakliyat", Description = "Evden eve taşıma hizmeti", IconUrl = "fa-solid fa-truck-moving", IsEmergency = false, IsActive = true, SortOrder = 5, CreatedAt = DateTime.UtcNow },
            new() { Name = "Lastikçi", Slug = "lastikci", Description = "Lastik değişim ve onarım hizmeti", IconUrl = "fa-solid fa-circle-dot", IsEmergency = true, IsActive = true, SortOrder = 6, CreatedAt = DateTime.UtcNow },
            new() { Name = "Nakliye", Slug = "nakliye", Description = "Yük taşıma ve nakliye hizmeti", IconUrl = "fa-solid fa-truck-fast", IsEmergency = false, IsActive = true, SortOrder = 7, CreatedAt = DateTime.UtcNow }
        };

        context.ServiceCategories.AddRange(categories);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} service categories.", categories.Count);
    }

    private static async Task SeedDocumentTypesAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.DocumentTypes.AnyAsync()) return;

        var documentTypes = new List<DocumentType>
        {
            new() { Name = "Ruhsat", Description = "Araç ruhsatı", IsRequired = true, IsActive = true, SortOrder = 1, CreatedAt = DateTime.UtcNow },
            new() { Name = "Ticari Araç Belgesi", Description = "Ticari araç kullanım belgesi", IsRequired = true, IsActive = true, SortOrder = 2, CreatedAt = DateTime.UtcNow },
            new() { Name = "Sigorta Poliçesi", Description = "Sigorta poliçesi belgesi", IsRequired = true, IsActive = true, SortOrder = 3, CreatedAt = DateTime.UtcNow },
            new() { Name = "Vergi Levhası", Description = "Vergi levhası belgesi", IsRequired = true, IsActive = true, SortOrder = 4, CreatedAt = DateTime.UtcNow }
        };

        context.DocumentTypes.AddRange(documentTypes);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {Count} document types.", documentTypes.Count);
    }

    private static async Task SeedCitiesAndDistrictsAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Cities.AnyAsync()) return;

        var cities = GetTurkishCities();
        context.Cities.AddRange(cities);
        await context.SaveChangesAsync();
        logger.LogInformation("Seeded {CityCount} cities with districts.", cities.Count);
    }

    private static List<City> GetTurkishCities()
    {
        var cities = new List<City>
        {
            CreateCity(1, "Adana", 1, 37.0, 35.3213, "Seyhan", "Çukurova", "Yüreğir", "Sarıçam", "Ceyhan", "Kozan", "İmamoğlu", "Karaisalı", "Aladağ", "Feke", "Pozantı", "Saimbeyli", "Tufanbeyli", "Yumurtalık", "Karataş"),
            CreateCity(2, "Adıyaman", 2, 37.7648, 38.2786, "Merkez", "Kahta", "Besni", "Gölbaşı", "Gerger", "Samsat", "Sincik", "Tut", "Çelikhan"),
            CreateCity(3, "Afyonkarahisar", 3, 38.7507, 30.5567, "Merkez", "Sandıklı", "Dinar", "Bolvadin", "Emirdağ", "Çay", "Sultandağı", "İhsaniye", "Sinanpaşa", "Şuhut", "İscehisar", "Başmakçı", "Bayat", "Çobanlar", "Dazkırı", "Evciler", "Hocalar", "Kızılören"),
            CreateCity(4, "Ağrı", 4, 39.7191, 43.0503, "Merkez", "Doğubayazıt", "Patnos", "Eleşkirt", "Diyadin", "Taşlıçay", "Tutak", "Hamur"),
            CreateCity(5, "Amasya", 5, 40.6499, 35.8353, "Merkez", "Merzifon", "Suluova", "Taşova", "Göynücek", "Gümüşhacıköy", "Hamamözü"),
            CreateCity(6, "Ankara", 6, 39.9334, 32.8597, "Çankaya", "Keçiören", "Mamak", "Yenimahalle", "Etimesgut", "Sincan", "Altındağ", "Pursaklar", "Gölbaşı", "Polatlı", "Çubuk", "Beypazarı", "Haymana", "Şereflikoçhisar", "Kızılcahamam", "Nallıhan", "Bala", "Elmadağ", "Kalecik", "Kazan", "Akyurt", "Ayaş", "Çamlıdere", "Evren", "Güdül"),
            CreateCity(7, "Antalya", 7, 36.8969, 30.7133, "Muratpaşa", "Kepez", "Konyaaltı", "Aksu", "Döşemealtı", "Alanya", "Manavgat", "Serik", "Kumluca", "Kaş", "Kemer", "Finike", "Gazipaşa", "Demre", "Elmalı", "Korkuteli", "Gündoğmuş", "İbradı", "Akseki"),
            CreateCity(8, "Artvin", 8, 41.1828, 41.8183, "Merkez", "Arhavi", "Hopa", "Borçka", "Şavşat", "Yusufeli", "Ardanuç", "Murgul"),
            CreateCity(9, "Aydın", 9, 37.8560, 27.8416, "Efeler", "Nazilli", "Söke", "Kuşadası", "Didim", "İncirliova", "Germencik", "Çine", "Sultanhisar", "Buharkent", "Koçarlı", "Yenipazar", "Bozdoğan", "Karacasu", "Kuyucak", "Köşk", "Karpuzlu"),
            CreateCity(10, "Balıkesir", 10, 39.6484, 27.8826, "Altıeylül", "Karesi", "Bandırma", "Edremit", "Gönen", "Burhaniye", "Ayvalık", "Bigadiç", "Susurluk", "Erdek", "Havran", "İvrindi", "Dursunbey", "Savaştepe", "Sındırgı", "Manyas", "Marmara", "Kepsut", "Balya"),
            CreateCity(11, "Bilecik", 11, 40.0567, 30.0665, "Merkez", "Bozüyük", "Söğüt", "Gölpazarı", "Osmaneli", "Pazaryeri", "İnhisar", "Yenipazar"),
            CreateCity(12, "Bingöl", 12, 38.8854, 40.4966, "Merkez", "Genç", "Solhan", "Karlıova", "Adaklı", "Kiğı", "Yayladere", "Yedisu"),
            CreateCity(13, "Bitlis", 13, 38.4006, 42.1095, "Merkez", "Tatvan", "Güroymak", "Ahlat", "Hizan", "Adilcevaz", "Mutki"),
            CreateCity(14, "Bolu", 14, 40.7355, 31.6061, "Merkez", "Gerede", "Mudurnu", "Göynük", "Mengen", "Yeniçağa", "Dörtdivan", "Seben", "Kıbrıscık"),
            CreateCity(15, "Burdur", 15, 37.7203, 30.2908, "Merkez", "Bucak", "Gölhisar", "Tefenni", "Yeşilova", "Ağlasun", "Altınyayla", "Çavdır", "Çeltikçi", "Karamanlı", "Kemer"),
            CreateCity(16, "Bursa", 16, 40.1885, 29.0610, "Osmangazi", "Yıldırım", "Nilüfer", "İnegöl", "Gemlik", "Mudanya", "Mustafakemalpaşa", "Karacabey", "Gürsu", "Kestel", "Orhangazi", "İznik", "Yenişehir", "Keles", "Orhaneli", "Büyükorhan", "Harmancık"),
            CreateCity(17, "Çanakkale", 17, 40.1553, 26.4142, "Merkez", "Biga", "Çan", "Bayramiç", "Lapseki", "Gelibolu", "Ayvacık", "Eceabat", "Ezine", "Gökçeada", "Bozcaada", "Yenice"),
            CreateCity(18, "Çankırı", 18, 40.6013, 33.6134, "Merkez", "Çerkeş", "Ilgaz", "Kurşunlu", "Şabanözü", "Yapraklı", "Atkaracalar", "Bayramören", "Eldivan", "Kızılırmak", "Korgun", "Orta"),
            CreateCity(19, "Çorum", 19, 40.5506, 34.9556, "Merkez", "Sungurlu", "Osmancık", "Alaca", "İskilip", "Bayat", "Kargı", "Mecitözü", "Ortaköy", "Boğazkale", "Dodurga", "Laçin", "Oğuzlar", "Uğurludağ"),
            CreateCity(20, "Denizli", 20, 37.7765, 29.0864, "Merkezefendi", "Pamukkale", "Çivril", "Acıpayam", "Tavas", "Buldan", "Çal", "Honaz", "Sarayköy", "Çameli", "Güney", "Kale", "Serinhisar", "Babadağ", "Baklan", "Bekilli", "Beyağaç", "Bozkurt"),
            CreateCity(21, "Diyarbakır", 21, 37.9144, 40.2306, "Bağlar", "Kayapınar", "Sur", "Yenişehir", "Bismil", "Ergani", "Silvan", "Çermik", "Çınar", "Dicle", "Eğil", "Hani", "Hazro", "Kocaköy", "Kulp", "Lice", "Çüngüş"),
            CreateCity(22, "Edirne", 22, 41.6818, 26.5623, "Merkez", "Keşan", "Uzunköprü", "İpsala", "Havsa", "Enez", "Meriç", "Lalapaşa", "Süloğlu"),
            CreateCity(23, "Elazığ", 23, 38.6810, 39.2264, "Merkez", "Kovancılar", "Karakoçan", "Palu", "Maden", "Baskil", "Sivrice", "Arıcak", "Keban", "Ağın", "Alacakaya"),
            CreateCity(24, "Erzincan", 24, 39.7500, 39.5000, "Merkez", "Tercan", "Üzümlü", "Refahiye", "Çayırlı", "Kemah", "İliç", "Kemaliye", "Otlukbeli"),
            CreateCity(25, "Erzurum", 25, 39.9054, 41.2658, "Yakutiye", "Palandöken", "Aziziye", "Oltu", "Horasan", "Pasinler", "İspir", "Hınıs", "Karayazı", "Tekman", "Tortum", "Aşkale", "Çat", "Karaçoban", "Köprüköy", "Narman", "Olur", "Pazaryolu", "Şenkaya", "Uzundere"),
            CreateCity(26, "Eskişehir", 26, 39.7767, 30.5206, "Odunpazarı", "Tepebaşı", "Çifteler", "Sivrihisar", "Mahmudiye", "Alpu", "Beylikova", "Günyüzü", "Han", "İnönü", "Mihalgazi", "Mihalıççık", "Sarıcakaya", "Seyitgazi"),
            CreateCity(27, "Gaziantep", 27, 37.0662, 37.3833, "Şahinbey", "Şehitkamil", "Nizip", "İslahiye", "Nurdağı", "Oğuzeli", "Araban", "Yavuzeli", "Karkamış"),
            CreateCity(28, "Giresun", 28, 40.9128, 38.3895, "Merkez", "Bulancak", "Espiye", "Görele", "Tirebolu", "Dereli", "Şebinkarahisar", "Keşap", "Piraziz", "Güce", "Yağlıdere", "Alucra", "Çamoluk", "Çanakçı", "Doğankent"),
            CreateCity(29, "Gümüşhane", 29, 40.4386, 39.5086, "Merkez", "Kelkit", "Şiran", "Torul", "Köse", "Kürtün"),
            CreateCity(30, "Hakkari", 30, 37.5833, 43.7408, "Merkez", "Yüksekova", "Çukurca", "Şemdinli", "Derecik"),
            CreateCity(31, "Hatay", 31, 36.4018, 36.3498, "Antakya", "İskenderun", "Defne", "Arsuz", "Payas", "Dörtyol", "Kırıkhan", "Reyhanlı", "Samandağ", "Altınözü", "Belen", "Erzin", "Hassa", "Kumlu", "Yayladağı"),
            CreateCity(32, "Isparta", 32, 37.7648, 30.5566, "Merkez", "Yalvaç", "Eğirdir", "Şarkikaraağaç", "Gelendost", "Senirkent", "Keçiborlu", "Aksu", "Atabey", "Gönen", "Sütçüler", "Uluborlu", "Yenişarbademli"),
            CreateCity(33, "Mersin", 33, 36.8121, 34.6415, "Akdeniz", "Mezitli", "Toroslar", "Yenişehir", "Tarsus", "Silifke", "Erdemli", "Anamur", "Mut", "Gülnar", "Aydıncık", "Bozyazı", "Çamlıyayla"),
            CreateCity(34, "İstanbul", 34, 41.0082, 28.9784, "Fatih", "Beyoğlu", "Beşiktaş", "Şişli", "Bakırköy", "Kadıköy", "Üsküdar", "Ümraniye", "Maltepe", "Kartal", "Pendik", "Sultanbeyli", "Tuzla", "Ataşehir", "Sarıyer", "Eyüpsultan", "Gaziosmanpaşa", "Bayrampaşa", "Zeytinburnu", "Güngören", "Bahçelievler", "Bağcılar", "Esenler", "Küçükçekmece", "Avcılar", "Başakşehir", "Esenyurt", "Beylikdüzü", "Büyükçekmece", "Arnavutköy", "Çatalca", "Silivri", "Sultangazı", "Beykoz", "Çekmeköy", "Sancaktepe", "Şile", "Adalar"),
            CreateCity(35, "İzmir", 35, 38.4192, 27.1287, "Konak", "Karşıyaka", "Bornova", "Buca", "Bayraklı", "Çiğli", "Gaziemir", "Karabağlar", "Balçova", "Narlıdere", "Menemen", "Torbalı", "Kemalpaşa", "Aliağa", "Çeşme", "Seferihisar", "Urla", "Bergama", "Ödemiş", "Tire", "Foça", "Menderes", "Dikili", "Selçuk", "Kiraz", "Bayındır", "Beydağ", "Güzelbahçe", "Karaburun", "Kınık"),
            CreateCity(36, "Kars", 36, 40.6013, 43.0975, "Merkez", "Sarıkamış", "Kağızman", "Selim", "Akyaka", "Arpaçay", "Digor", "Susuz"),
            CreateCity(37, "Kastamonu", 37, 41.3887, 33.7827, "Merkez", "Tosya", "Taşköprü", "İnebolu", "Araç", "Daday", "Cide", "Küre", "Abana", "Azdavay", "Bozkurt", "Çatalzeytin", "Devrekani", "Doğanyurt", "Hanönü", "İhsangazi", "Pınarbaşı", "Seydiler", "Şenpazar", "Ağlı"),
            CreateCity(38, "Kayseri", 38, 38.7312, 35.4787, "Kocasinan", "Melikgazi", "Talas", "Hacılar", "İncesu", "Develi", "Yahyalı", "Bünyan", "Pınarbaşı", "Sarıoğlan", "Sarız", "Tomarza", "Yeşilhisar", "Akkışla", "Felahiye", "Özvatan"),
            CreateCity(39, "Kırklareli", 39, 41.7353, 27.2252, "Merkez", "Lüleburgaz", "Babaeski", "Vize", "Pınarhisar", "Demirköy", "Kofçaz", "Pehlivanköy"),
            CreateCity(40, "Kırşehir", 40, 39.1425, 34.1709, "Merkez", "Kaman", "Mucur", "Çiçekdağı", "Akpınar", "Akçakent", "Boztepe"),
            CreateCity(41, "Kocaeli", 41, 40.8533, 29.8815, "İzmit", "Gebze", "Darıca", "Çayırova", "Dilovası", "Körfez", "Derince", "Gölcük", "Kandıra", "Karamürsel", "Kartepe", "Başiskele"),
            CreateCity(42, "Konya", 42, 37.8746, 32.4932, "Selçuklu", "Meram", "Karatay", "Ereğli", "Akşehir", "Beyşehir", "Seydişehir", "Cihanbeyli", "Kulu", "Çumra", "Ilgın", "Karapınar", "Bozkır", "Sarayönü", "Hadim", "Doğanhisar", "Hüyük", "Yunak", "Tuzlukçu", "Altınekin", "Ahırlı", "Çeltik", "Derbent", "Derebucak", "Emirgazi", "Güneysınır", "Halkapınar", "Taşkent", "Yalıhüyük"),
            CreateCity(43, "Kütahya", 43, 39.4167, 29.9833, "Merkez", "Tavşanlı", "Simav", "Gediz", "Emet", "Domaniç", "Altıntaş", "Aslanapa", "Çavdarhisar", "Dumlupınar", "Hisarcık", "Pazarlar", "Şaphane"),
            CreateCity(44, "Malatya", 44, 38.3552, 38.3095, "Battalgazi", "Yeşilyurt", "Darende", "Akçadağ", "Doğanşehir", "Hekimhan", "Arapgir", "Arguvan", "Doğanyol", "Kale", "Kuluncak", "Pütürge", "Yazıhan"),
            CreateCity(45, "Manisa", 45, 38.6191, 27.4289, "Şehzadeler", "Yunusemre", "Akhisar", "Turgutlu", "Salihli", "Alaşehir", "Soma", "Demirci", "Kula", "Gördes", "Sarıgöl", "Saruhanlı", "Kırkağaç", "Selendi", "Gölmarmara", "Ahmetli", "Köprübaşı"),
            CreateCity(46, "Kahramanmaraş", 46, 37.5858, 36.9371, "Onikişubat", "Dulkadiroğlu", "Elbistan", "Afşin", "Göksun", "Türkoğlu", "Pazarcık", "Andırın", "Çağlayancerit", "Ekinözü", "Nurhak"),
            CreateCity(47, "Mardin", 47, 37.3212, 40.7245, "Artuklu", "Kızıltepe", "Nusaybin", "Midyat", "Derik", "Mazıdağı", "Savur", "Ömerli", "Dargeçit", "Yeşilli"),
            CreateCity(48, "Muğla", 48, 37.2153, 28.3636, "Menteşe", "Bodrum", "Fethiye", "Marmaris", "Milas", "Dalaman", "Ortaca", "Köyceğiz", "Datça", "Yatağan", "Seydikemer", "Ula", "Kavaklıdere"),
            CreateCity(49, "Muş", 49, 38.9462, 41.7539, "Merkez", "Bulanık", "Malazgirt", "Varto", "Hasköy", "Korkut"),
            CreateCity(50, "Nevşehir", 50, 38.6939, 34.6857, "Merkez", "Ürgüp", "Avanos", "Gülşehir", "Hacıbektaş", "Acıgöl", "Derinkuyu", "Kozaklı"),
            CreateCity(51, "Niğde", 51, 37.9667, 34.6833, "Merkez", "Bor", "Ulukışla", "Çamardı", "Çiftlik", "Altunhisar"),
            CreateCity(52, "Ordu", 52, 40.9839, 37.8764, "Altınordu", "Ünye", "Fatsa", "Perşembe", "Korgan", "Kumru", "Akkuş", "Aybastı", "Çamaş", "Çatalpınar", "Çaybaşı", "Gölköy", "Gülyalı", "Gürgentepe", "İkizce", "Kabadüz", "Kabataş", "Mesudiye", "Ulubey"),
            CreateCity(53, "Rize", 53, 41.0201, 40.5234, "Merkez", "Çamlıhemşin", "Ardeşen", "Pazar", "Fındıklı", "Çayeli", "Derepazarı", "Güneysu", "Hemşin", "İkizdere", "İyidere", "Kalkandere"),
            CreateCity(54, "Sakarya", 54, 40.6940, 30.4358, "Adapazarı", "Serdivan", "Erenler", "Arifiye", "Sapanca", "Karasu", "Hendek", "Geyve", "Akyazı", "Pamukova", "Ferizli", "Kaynarca", "Söğütlü", "Taraklı", "Kocaali", "Karapürçek"),
            CreateCity(55, "Samsun", 55, 41.2928, 36.3313, "Atakum", "İlkadım", "Canik", "Tekkeköy", "Bafra", "Çarşamba", "Vezirköprü", "Havza", "Terme", "Kavak", "Alaçam", "Ondokuzmayıs", "Salıpazarı", "Asarcık", "Ayvacık", "Ladik", "Yakakent"),
            CreateCity(56, "Siirt", 56, 37.9333, 41.9500, "Merkez", "Kurtalan", "Baykan", "Eruh", "Pervari", "Şirvan", "Tillo"),
            CreateCity(57, "Sinop", 57, 42.0231, 35.1531, "Merkez", "Boyabat", "Gerze", "Türkeli", "Ayancık", "Durağan", "Erfelek", "Dikmen", "Saraydüzü"),
            CreateCity(58, "Sivas", 58, 39.7477, 37.0179, "Merkez", "Şarkışla", "Zara", "Gemerek", "Suşehri", "Kangal", "Divriği", "Gürün", "Yıldızeli", "Hafik", "İmranlı", "Koyulhisar", "Akıncılar", "Altınyayla", "Doğanşar", "Gölova", "Ulaş"),
            CreateCity(59, "Tekirdağ", 59, 40.9781, 27.5126, "Süleymanpaşa", "Çorlu", "Çerkezköy", "Ergene", "Kapaklı", "Malkara", "Hayrabolu", "Muratlı", "Şarköy", "Saray", "Marmaraereğlisi"),
            CreateCity(60, "Tokat", 60, 40.3167, 36.5500, "Merkez", "Erbaa", "Turhal", "Niksar", "Zile", "Almus", "Artova", "Başçiftlik", "Pazar", "Reşadiye", "Sulusaray", "Yeşilyurt"),
            CreateCity(61, "Trabzon", 61, 41.0027, 39.7168, "Ortahisar", "Akçaabat", "Araklı", "Yomra", "Of", "Sürmene", "Arsin", "Beşikdüzü", "Çarşıbaşı", "Çaykara", "Dernekpazarı", "Düzköy", "Hayrat", "Köprübaşı", "Maçka", "Şalpazarı", "Tonya", "Vakfıkebir"),
            CreateCity(62, "Tunceli", 62, 39.1079, 39.5401, "Merkez", "Pertek", "Çemişgezek", "Hozat", "Mazgirt", "Nazımiye", "Ovacık", "Pülümür"),
            CreateCity(63, "Şanlıurfa", 63, 37.1591, 38.7969, "Eyyübiye", "Haliliye", "Karaköprü", "Siverek", "Viranşehir", "Suruç", "Akçakale", "Birecik", "Bozova", "Ceylanpınar", "Harran", "Hilvan", "Halfeti"),
            CreateCity(64, "Uşak", 64, 38.6823, 29.4082, "Merkez", "Eşme", "Banaz", "Sivaslı", "Karahallı", "Ulubey"),
            CreateCity(65, "Van", 65, 38.4946, 43.3832, "İpekyolu", "Tuşba", "Edremit", "Erciş", "Başkale", "Çaldıran", "Gevaş", "Gürpınar", "Muradiye", "Özalp", "Saray", "Çatak"),
            CreateCity(66, "Yozgat", 66, 39.8181, 34.8147, "Merkez", "Sorgun", "Boğazlıyan", "Akdağmadeni", "Yerköy", "Sarıkaya", "Çayıralan", "Çandır", "Çekerek", "Kadışehri", "Saraykent", "Şefaatli", "Aydıncık", "Yenifakılı"),
            CreateCity(67, "Zonguldak", 67, 41.4564, 31.7987, "Merkez", "Ereğli", "Çaycuma", "Devrek", "Alaplı", "Gökçebey", "Kilimli", "Kozlu"),
            CreateCity(68, "Aksaray", 68, 38.3687, 34.0370, "Merkez", "Ortaköy", "Güzelyurt", "Ağaçören", "Eskil", "Gülağaç", "Sarıyahşi", "Sultanhanı"),
            CreateCity(69, "Bayburt", 69, 40.2552, 40.2249, "Merkez", "Aydıntepe", "Demirözü"),
            CreateCity(70, "Karaman", 70, 37.1759, 33.2287, "Merkez", "Ermenek", "Ayrancı", "Başyayla", "Kazımkarabekir", "Sarıveliler"),
            CreateCity(71, "Kırıkkale", 71, 39.8468, 33.5153, "Merkez", "Yahşihan", "Keskin", "Delice", "Sulakyurt", "Balışeyh", "Bahşili", "Karakeçili", "Çelebi"),
            CreateCity(72, "Batman", 72, 37.8812, 41.1351, "Merkez", "Kozluk", "Sason", "Beşiri", "Gercüş", "Hasankeyf"),
            CreateCity(73, "Şırnak", 73, 37.4187, 42.4918, "Merkez", "Cizre", "Silopi", "İdil", "Uludere", "Beytüşşebap", "Güçlükonak"),
            CreateCity(74, "Bartın", 74, 41.6344, 32.3375, "Merkez", "Ulus", "Kurucaşile", "Amasra"),
            CreateCity(75, "Ardahan", 75, 41.1105, 42.7022, "Merkez", "Göle", "Çıldır", "Hanak", "Posof", "Damal"),
            CreateCity(76, "Iğdır", 76, 39.9167, 44.0500, "Merkez", "Tuzluca", "Aralık", "Karakoyunlu"),
            CreateCity(77, "Yalova", 77, 40.6500, 29.2667, "Merkez", "Çınarcık", "Altınova", "Armutlu", "Çiftlikköy", "Termal"),
            CreateCity(78, "Karabük", 78, 41.2061, 32.6204, "Merkez", "Safranbolu", "Yenice", "Eflani", "Eskipazar", "Ovacık"),
            CreateCity(79, "Kilis", 79, 36.7184, 37.1212, "Merkez", "Musabeyli", "Elbeyli", "Polateli"),
            CreateCity(80, "Osmaniye", 80, 37.0746, 36.2464, "Merkez", "Kadirli", "Düziçi", "Bahçe", "Toprakkale", "Hasanbeyli", "Sumbas"),
            CreateCity(81, "Düzce", 81, 40.8438, 31.1565, "Merkez", "Akçakoca", "Gölyaka", "Cumayeri", "Çilimli", "Gümüşova", "Kaynaşlı", "Yığılca")
        };

        return cities;
    }

    private static City CreateCity(int id, string name, int plateCode, double lat, double lng, params string[] districtNames)
    {
        var city = new City
        {
            Name = name,
            PlateCode = plateCode,
            Latitude = lat,
            Longitude = lng
        };

        for (int i = 0; i < districtNames.Length; i++)
        {
            city.Districts.Add(new District
            {
                Name = districtNames[i],
                Latitude = lat + (i * 0.01),
                Longitude = lng + (i * 0.01)
            });
        }

        return city;
    }
}
