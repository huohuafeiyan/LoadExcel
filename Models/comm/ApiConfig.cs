namespace LoadExcel.Models
{
    public class ApiConfig
    {
        public string BaseUrl { get; set; }
        public string ImportEndpoint { get; set; }
        public string AuthToken { get; set; }
        public int TimeoutSeconds { get; set; } = 30;

        public string GetImportUrl() => $"{BaseUrl}/{ImportEndpoint}";
    }
}