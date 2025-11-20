using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace LoadExcel.Services
{
    public class AppSettings
    {
        public static string UserName = null;
        public static string Password = null;
        public static string ServerUrl = null;
        public static string ConnectionString = null;
        public static string tableName = null;

        // 新增：全局 ApiConfig，可在应用中共享
        public static Models.ApiConfig ApiConfig = null;

        public static void LoadSettings()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            string path = Directory.GetCurrentDirectory() + "\\appsettings.json";
            string content = File.ReadAllText(path);
            JObject jsonObject = JObject.Parse(content);

            if (jsonObject != null)
            {
                ConnectionString = jsonObject.GetValue("connectionString")?.ToString();
                UserName = jsonObject.GetValue("userName")?.ToString();
                Password = jsonObject.GetValue("password")?.ToString();
                ServerUrl = jsonObject.GetValue("ServerUrl")?.ToString();
                tableName = jsonObject.GetValue("tableName")?.ToString();
            }
        }
    }
}
