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
        void Configure(ApiConfig config);

        // 新增：通过 API 创建单个司机
        Task<bool> CreateDriverAsync(SqDriver driver);
        // 新增：批量通过 API 创建司机，返回 ImportResult
        Task<ImportResult> ImportDriversAsync(List<SqDriver> drivers);
    }
}
