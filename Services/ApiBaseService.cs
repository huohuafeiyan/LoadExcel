using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoadExcel.Services
{
    public class ApiBaseService
    {
        protected HttpClient _httpClient { get; set; }
        protected string hardwareId { get; set; }
        protected string userName { get; set; }
        protected string password { get; set; }

        public ApiBaseService(HttpClient httpClient, string hardwareId)
        {
            this._httpClient = httpClient;
            this.hardwareId = hardwareId;
        }

        public ApiBaseService(HttpClient httpClient,
                              string userName,
                              string password)
        {
            this._httpClient = httpClient;
            this.userName = userName;
            this.password = password;
        }

        //public async Task<string> GetTokenAsync()
        //{
        //    return await GetOpenApiToken();
        //}

        //public async Task<string> GetOpenApiToken()
        //{
        //    var loginUser = new
        //    {
        //        userName,
        //        password,
        //        remember = true,
        //        locationType = "pc"
        //    };
        //    var jsonContent = new StringContent(JsonConvert.SerializeObject(loginUser), Encoding.UTF8, "application/json");
        //    try
        //    {
        //        var httpClient = _httpClient.BaseAddress = new Uri(AppSettings.ServerUrl);
        //        var response = await httpClient.PostAsync("/portal/auth/login", jsonContent);
        //        if (response != null && response.IsSuccessStatusCode)
        //        {
        //            var responseStream = await response.Content.ReadAsStringAsync();
        //            var res = JsonConvert.DeserializeObject<ApiResponse<string>>(responseStream);
        //            if (res != null)
        //            {
        //                return res.Data;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("获取Token失败");
        //    }

        //    return string.Empty;
        //}
    }
}
