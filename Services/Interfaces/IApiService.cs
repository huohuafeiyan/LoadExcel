using LoadExcel.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Services.Interfaces
{
    public interface IApiService
    {
        Task<bool> TestConnectionAsync();
        Task<bool> ConfigureAsync(ApiConfig config);

        // 新增：通过 API 创建单个司机
        Task<bool> CreateDriverAsync(SqDriver driver);
        // 新增：批量通过 API 创建司机，返回 ImportResult
        Task<ImportResult> ImportDriversAsync(List<SqDriver> drivers);

        // 新增：通过 API 创建单个运输公司
        Task<bool> CreateTransportCorpAsync(SqTransportCorp transportCorp);
        // 新增：批量通过 API 创建运输公司
        Task<ImportResult> ImportTransportCorpsAsync(List<SqTransportCorp> transportCorps);

        // 新增：通过 API 创建单个卡车
        Task<bool> CreateTruckAsync(SqTruck truck);
        // 新增：批量通过 API 创建卡车
        Task<ImportResult> ImportTrucksAsync(List<SqTruck> trucks);
    }
}
