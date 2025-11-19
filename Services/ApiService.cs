using LoadExcel.Models;
using LoadExcel.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Newtonsoft.Json;
using LoadExcel.Models.comm;


namespace LoadExcel.Services
{
    public class ApiService : IApiService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private ApiConfig _config;

        public ApiService()
        {
            _httpClient = new HttpClient();
        }

        public void Configure(ApiConfig config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));

            if (string.IsNullOrWhiteSpace(AppSettings.ServerUrl))
                throw new ArgumentException("Server URL 未配置。请在 AppSettings 或 ApiConfig 中设置 BaseUrl/ServerUrl。");

            var baseUrl = AppSettings.ServerUrl;
            if (!baseUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                baseUrl = "http://" + baseUrl;

            //_httpClient.BaseAddress = new Uri(baseUrl);
            //_httpClient.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds);
           
                // 如果 AppSettings 中有用户名密码，尝试同步获取 token
                if (!string.IsNullOrWhiteSpace(AppSettings.UserName) && !string.IsNullOrWhiteSpace(AppSettings.Password))
                {
                    try
                    {
                        var token = GetAuthTokenAsync().GetAwaiter().GetResult();
                        if (!string.IsNullOrWhiteSpace(token))
                        {
                            _httpClient.DefaultRequestHeaders.Authorization =
                                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                            _config.AuthToken = token;
                        }
                    }
                    catch
                    {
                        // 忽略获取 token 的错误，后续请求会因 401/403 失败并返回错误信息
                    }
                }
        }

        // 从 /portal/auth/login 获取通行令牌（data 字段为 token 字符串）
        public async Task<string> GetAuthTokenAsync()
        {
            try
            {
                //var loginUser = new
                //{
                //    userName = AppSettings.UserName ?? string.Empty,
                //    password = AppSettings.Password ?? string.Empty,
                //    remember = true,
                //    locationType = "pc"
                //};
                var client = new HttpClient();
                HttpContent content = new StringContent("{\"userName\":\"admin\",\"password\":\"admin123\",\"remember\":true,\"locationType\":\"pc\"}", Encoding.UTF8, "application/json");

                var resp = await client.PostAsync("http://192.168.3.17:6100/portal/auth/login", content);
                var body = resp.Content.ReadAsStringAsync().Result;
                if (resp != null && resp.IsSuccessStatusCode)
                {
                    var responseString = await resp.Content.ReadAsStringAsync();
                    try
                    {
                        var res = JsonConvert.DeserializeObject<ApiResponse<string>>(responseString);
                        if (res != null)
                        {
                            return res.Data ?? string.Empty;
                        }
                    }
                    catch (Exception)
                    {
                        // ignore parse errors
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"获取token失败: {ex.Message}");
            }

            return string.Empty;
        }

       
        // 新增：通过 API 创建单个司机
        public async Task<bool> CreateDriverAsync(SqDriver driver)
        {
            if (driver == null)
                throw new ArgumentNullException(nameof(driver));

            // 目标接口路径
            var url = "/tms/driver";

            // 使用 camelCase 序列化
            var json = System.Text.Json.JsonSerializer.Serialize(driver, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var resp = await _httpClient.PostAsync(url, content);
                return resp.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 新增：批量通过 API 创建司机
        public async Task<ImportResult> ImportDriversAsync(List<SqDriver> drivers)
        {
            var result = new ImportResult();
            if (drivers == null || drivers.Count == 0)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的司机数据";
                return result;
            }

            int success = 0, failed = 0;
            foreach (var d in drivers)
            {
                try
                {
                    var ok = await CreateDriverAsync(d);
                    if (ok) success++; else failed++;
                }
                catch
                {
                    failed++;
                }
            }

            result.SuccessCount = success;
            result.FailedCount = failed;
            result.IsSuccess = failed == 0;
            return result;
        }

        public async Task<bool> TestConnectionAsync()
        {
            if (_config == null)
                return false;

            try
            {
                var response = await _httpClient.GetAsync(_config.BaseUrl);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }
    }
}
