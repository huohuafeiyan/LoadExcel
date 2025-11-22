using LoadExcel.Models;
using LoadExcel.Models.comm;
using LoadExcel.Services.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;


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

        public async Task<bool> ConfigureAsync(ApiConfig config)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            // 保存传入的 config，使方法可以修改并返回给调用方
            _config = config;

            // 优先使用传入 config 的 BaseUrl，否则回退到 AppSettings
            var baseUrl = !string.IsNullOrWhiteSpace(_config.BaseUrl) ? _config.BaseUrl : AppSettings.ServerUrl;
            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("Server URL 未配置。请在 AppSettings 或 ApiConfig 中设置 BaseUrl/ServerUrl。");

            // 确保 BaseUrl 以 '/' 结尾，以便相对路径拼接正确
            if (!baseUrl.EndsWith("/")) baseUrl += "/";

            _httpClient.BaseAddress = new Uri(baseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(Math.Max(1, _config.TimeoutSeconds));

            bool tokenObtained = false;

            // 如果 AppSettings 中有用户名密码，尝试同步获取 token
            if (!string.IsNullOrWhiteSpace(AppSettings.UserName) && !string.IsNullOrWhiteSpace(AppSettings.Password))
            {
                try
                {
                    var token = await GetTokenAsync();
                    if (!string.IsNullOrWhiteSpace(token))
                    {
                        _httpClient.DefaultRequestHeaders.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                        // 修改传入的 config（通过 _config 引用），让调用者能看到 token
                        _config.AuthToken = token;
                        tokenObtained = true;
                    }
                }
                catch
                {
                    // 忽略获取 token 的错误，后续请求会因 401/403 失败并返回错误信息
                    tokenObtained = false;
                }
            }

            return tokenObtained;
        }

        public async Task<string> GetTokenAsync()
        {
            return await GetAuthTokenAsync();
        }

        // 从 /portal/auth/login 获取通行令牌（data 字段为 token 字符串）
        public async Task<string> GetAuthTokenAsync()
        {
            try
            {
                var loginUser = new
                {
                    userName = AppSettings.UserName ?? string.Empty,
                    password = AppSettings.Password ?? string.Empty,
                    remember = true,
                    locationType = "pc"
                };

                var jsonContent = new StringContent(JsonConvert.SerializeObject(loginUser), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("/portal/auth/login", jsonContent);
                if (response != null && response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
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

            // 如果全局 ApiConfig 中有 token，设置到请求头
            if (!string.IsNullOrWhiteSpace(AppSettings.ApiConfig?.AuthToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppSettings.ApiConfig.AuthToken);
            }

            // 构造只包含必要字段的请求体，不修改传入对象
            var regbody = new
            {
                corpid = driver.CorpId,
                driverType = driver.DriverType,
                name = driver.Name,
                idNumber = driver.IdNumber,
                contact = driver.Contact,
                quasiDrivingType = driver.QuasiDrivingType,
                dateOfFirist = DateTime.MinValue,
                remark = driver.Remark
            };

            var regJson = JsonConvert.SerializeObject(regbody);
            var content = new StringContent(regJson, Encoding.UTF8, "application/json");

            try
            {
                var resp = await _httpClient.PostAsync("/tms/driver", content);
                return resp.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 新增：通过 API 创建单个运输公司
        public async Task<bool> CreateTransportCorpAsync(SqTransportCorp transportCorp)
        {
            if (transportCorp == null)
                throw new ArgumentNullException(nameof(transportCorp));

            // 如果全局 ApiConfig 中有 token，设置到请求头
            if (!string.IsNullOrWhiteSpace(AppSettings.ApiConfig?.AuthToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppSettings.ApiConfig.AuthToken);
            }

            // 构造只包含必要字段的请求体，不修改传入对象
            var regbody = new
            {
                corpType = 1,
                corpCertTemplateGroupId = 11,
                truckCertTemplateGroupId = 7,
                driverCertTemplateGroupId = 13,
                driver2CertTemplateGroupId = 17, 
                name = transportCorp.Name,
                address = "null",
                contactName = transportCorp.ContactName,
                roleIds = new string[] { "9" }
            };
            var regJson = JsonConvert.SerializeObject(regbody);
            var content = new StringContent(regJson, Encoding.UTF8, "application/json");

            try
            {
                var resp = await _httpClient.PostAsync("/tms/transportcorp", content);
                return resp.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // 新增：通过 API 创建单个卡车
        public async Task<bool> CreateTruckAsync(SqTruck truck)
        {
            if (truck == null)
                throw new ArgumentNullException(nameof(truck));

            // 如果全局 ApiConfig 中有 token，设置到请求头
            if (!string.IsNullOrWhiteSpace(AppSettings.ApiConfig?.AuthToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppSettings.ApiConfig.AuthToken);
            }

            // 将 TankInspectionDeadline 转为 UTC（DeadlineUTC）
            DateTime? deadlineUtc = null;
            if (truck.TankInspectionDeadline != default(DateTime) && truck.TankInspectionDeadline != DateTime.MinValue)
            {
                // 如果 Kind 未指定，按本地时间处理再转换为 UTC
                var dt = truck.TankInspectionDeadline;
                if (dt.Kind == DateTimeKind.Unspecified)
                {
                    dt = DateTime.SpecifyKind(dt, DateTimeKind.Local);
                }
                deadlineUtc = dt.ToUniversalTime();
            }

            // 构造只包含必要字段的请求体，不修改传入对象
            var regbody = new
            {
                allowableLoad = truck.AllowableLoad,
                tonnage = truck.Tonnage,
                axleNo = truck.AxleNo,
                transportCorpId = truck.TransportCorpId,
                truckType = truck.TruckType,
                plateNumber = truck.PlateNumber,
                hangPlateNumber = truck.HangPlateNumber,
                maxTareWeight = truck.MaxTareWeight,
                tankInspectionDeadline = deadlineUtc,
                tankMaterial = truck.TankMaterial,
                tankFillingMedium = JsonConvert.DeserializeObject<string[]>(truck.TankFillingMedium),
                tankAllowedCargo = JsonConvert.DeserializeObject<string[]>(truck.TankAllowedCargo),
                remark = truck.Remark,
                maxGrossWeight = truck.MaxGrossWeight,
                auditStatus = truck.AuditStatus
            };
            var regJson = JsonConvert.SerializeObject(regbody);
            var content = new StringContent(regJson, Encoding.UTF8, "application/json");

            try
            {
                var resp = await _httpClient.PostAsync("/tms/truck", content);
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
            result.IsSuccess = true;
            return result;
        }

        // 新增：批量通过 API 创建卡车
        public async Task<ImportResult> ImportTrucksAsync(List<SqTruck> trucks)
        {
            var result = new ImportResult();
            if (trucks == null || trucks.Count == 0)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的卡车数据";
                return result;
            }

            int success = 0, failed = 0;
            foreach (var t in trucks)
            {
                try
                {
                    var ok = await CreateTruckAsync(t);
                    if (ok) success++; else failed++;
                }
                catch
                {
                    failed++;
                }
            }

            result.SuccessCount = success;
            result.FailedCount = failed;
            result.IsSuccess = true;
            return result;
        }

        // 新增：批量通过 API 创建运输公司
        public async Task<ImportResult> ImportTransportCorpsAsync(List<SqTransportCorp> transportCorps)
        {
            var result = new ImportResult();
            if (transportCorps == null || transportCorps.Count == 0)
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的运输公司数据";
                return result;
            }

            int success = 0, failed = 0;
            foreach (var c in transportCorps)
            {
                try
                {
                    var ok = await CreateTransportCorpAsync(c);
                    if (ok) success++; else failed++;
                }
                catch
                {
                    failed++;
                }
            }

            result.SuccessCount = success;
            result.FailedCount = failed;
            result.IsSuccess = true;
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
