namespace EnYakin360.SharedKernel.Constants;

public static class AppConstants
{
    public static class Roles
    {
        public const string Customer = "Customer";
        public const string ServiceProvider = "ServiceProvider";
        public const string Admin = "Admin";
    }

    public static class Cache
    {
        public const string ProviderLocationPrefix = "provider:location:";
        public const string GeoProvidersPrefix = "geo:providers:";
        public const string SearchProvidersPrefix = "search:providers:";
        public const string CitiesKey = "ref:cities";
        public const string DistrictsPrefix = "ref:districts:";
        public const string CategoriesKey = "ref:categories";
        public const string PlansKey = "ref:plans";
        public const string DocTypesKey = "ref:doctypes";
        public const string SessionPrefix = "session:";
        public const string RateLimitPrefix = "ratelimit:";
        public const string OtpPrefix = "otp:";
    }

    public static class Policies
    {
        public const string CustomerOnly = "CustomerOnly";
        public const string ProviderOnly = "ProviderOnly";
        public const string AdminOnly = "AdminOnly";
        public const string ProviderActive = "ProviderActive";
        public const string Authenticated = "Authenticated";
    }

    public static class FileUpload
    {
        public const long MaxDocumentSizeBytes = 10 * 1024 * 1024; // 10 MB
        public const long MaxPhotoSizeBytes = 5 * 1024 * 1024; // 5 MB
        public static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".pdf", ".webp"];
        public static readonly string[] AllowedImageExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    }
}
