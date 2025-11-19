using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LoadExcel.Models;
namespace LoadExcel.Services.Interfaces
{
    public interface IExcelService
    {
        DataTable ReadExcelForPreview(string filePath);
        List<User> ReadExcelToUserList(string filePath);
        List<SqCustomer> ReadExcelToCustomerList(string filePath);
        List<SqTransportCorp> ReadExcelToTransportCorpList(string filePath);
        List<SqDriver> ReadExcelToDriverList(string filePath);
        List<SqTruck> ReadExcelToTruckList(string filePath);
        bool ValidateExcelFile(string filePath);
        List<string> GetSheetNames(string filePath);
    }
}
