namespace TastyCoffee.Services
{
    public static class ApiConfiguration
    {
        private const string PublicApiUrl = "http://201.51.7.108:5000/";

        private static readonly string[] DevelopmentApiUrls =
        {
            PublicApiUrl
        };

        public static string[] BaseUrls
        {
            get
            {
#if DEBUG
                return DevelopmentApiUrls;
#else
                return new[] { PublicApiUrl };
#endif
            }
        }
    }
}
