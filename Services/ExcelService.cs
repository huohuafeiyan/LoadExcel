using LoadExcel.Models;
using LoadExcel.Services.Interfaces;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Newtonsoft.Json;

namespace LoadExcel.Services
{
    public class ExcelService : IExcelService
    {
        private readonly DatabaseService _databaseService;

        public ExcelService()
        {
            _databaseService = new DatabaseService();
        }
        public static string ConvertToMD5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                // 将字符串转换为字节数组
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);

                // 计算哈希值
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // 将字节数组转换为十六进制字符串
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2")); // "x2"表示两位小写十六进制
                }

                return sb.ToString();
            }
        }
        public string GetCorpIdByName(string corpName)
        {
            var str = $"SELECT id FROM transport_corp WHERE name = @name";
            try
            {
                using (var conn = new SqlConnection(AppSettings.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(str, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", corpName);
                        var result = cmd.ExecuteScalar();
                        if (result != null)
                        {
                            return result.ToString();
                        }
                        else
                        {
                            return string.Empty;
                        }
                    }
                }
            }
            catch
            {
                return string.Empty;// 忽略数据库错误，返回空字符串
            }
        }
        // 方法1：从原始字符串中解析出 MaterialName 列表
        // 支持分隔符：逗号、中文逗号、斜杠、顿号、分号等

        public static List<string> ParseMaterialNamesFromString(string input)
        {
            var result = new List<string>();
            if (string.IsNullOrWhiteSpace(input))
                return result;

            // 替换常见分隔符为统一分隔符
            var unified = input.Replace("，", ",").Replace("/", ",").Replace("、", ",").Replace(";", ",").Replace("；", ",");
            // 有些单元格可能包含空格分隔
            unified = unified.Replace("\r", ",").Replace("\n", ",");

            var parts = unified.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
            {
                var name = p.Trim();
                if (!string.IsNullOrEmpty(name) && !result.Contains(name))
                    result.Add(name);
            }
            return result;
        }

        // 方法2：使用 MaterialName 查询数据库获取 MaterialCode
        // 数据表假定为 Material，字段为 MaterialName, MaterialCode
        public List<Material> GetMaterialsByNames(IEnumerable<string> names)
        {
            var list = new List<Material>();
            if (names == null) return list;

            var distinctNames = names.Where(n => !string.IsNullOrWhiteSpace(n)).Select(n => n.Trim()).Distinct();

            if (!distinctNames.Any()) return list;

            // 使用参数化查询批量获取
            var nameList = distinctNames.ToList();

            var query = $"SELECT material_name, material_code FROM material WHERE material_name IN ({string.Join(",", nameList.Select((s, i) => "@n" + i))})";

            try
            {
                using (var conn = new SqlConnection(AppSettings.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        for (int i = 0; i < nameList.Count; i++)
                        {
                            cmd.Parameters.AddWithValue("@n" + i, nameList[i]);
                        }

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var m = new Material
                                {
                                    MaterialName = reader["material_name"].ToString(),
                                    MaterialCode = reader["material_code"].ToString()
                                };
                                if (!list.Any(x => x.MaterialName == m.MaterialName))
                                    list.Add(m);
                            }
                        }
                    }
                }
            }
            catch
            {
                // 忽略数据库错误，返回已找到的或空列表
            }

            return list;
        }

        // 方法3：将 materials 列表转换成 JSON 字符串
        public static string MaterialsToJson(IEnumerable<Material> materials)
        {
            if (materials == null) return "[]";
            var list = materials.Where(m => m != null).Select(m => new { MaterialCode = m.MaterialCode, MaterialName = m.MaterialName }).ToList();
            return JsonConvert.SerializeObject(list);
        }

        public DataTable ReadExcelForPreview(string filePath)
        {
            try
            {
                if (!ValidateExcelFile(filePath))
                    throw new FileNotFoundException("Excel文件不存在或格式不正确");

                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];

                    if (worksheet.Dimension == null)
                        throw new Exception("Excel文件中没有数据");

                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = worksheet.Dimension.Columns;

                    DataTable dt = new DataTable();

                    // 读取第一行作为列头
                    for (int col = 1; col <= colCount; col++)
                    {
                        string columnName = worksheet.Cells[1, col].Value?.ToString() ?? $"Column{col}";
                        dt.Columns.Add(columnName);
                    }

                    // 从第二行开始读取数据
                    for (int row = 2; row <= rowCount; row++)
                    {
                        DataRow dataRow = dt.Rows.Add();
                        for (int col = 1; col <= colCount; col++)
                        {
                            dataRow[col - 1] = worksheet.Cells[row, col].Value?.ToString() ?? "";
                        }
                    }

                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"读取Excel文件失败: {ex.Message}", ex);
            }
        }

        public List<SqCustomer> ReadExcelToCustomerList(string filePath)
        {
            var customers = new List<SqCustomer>();
            try
            {
                if (!ValidateExcelFile(filePath))
                    throw new FileNotFoundException("Excel文件不存在或格式不正确");
                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = Math.Min(worksheet.Dimension.Columns, 30); 
                    for (int row = 2; row <= rowCount; row++)
                    {
                        // 跳过空行
                        if (worksheet.Cells[row, 1].Value == null ||
                            string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Value.ToString()))
                        {
                            continue;
                        }
                        string customerName = (worksheet.Cells[row, 4].Value?.ToString() ?? "").Trim();
                        string customerId = ConvertToMD5(customerName);
                        var customer = new SqCustomer
                        {
                            //Id = customerId,
                            Id = (worksheet.Cells[row, 10].Value?.ToString() ?? "").Trim(),
                            Code = (worksheet.Cells[row, 5].Value?.ToString() ?? "").Trim(),
                            Name = customerName,
                            Memo = (worksheet.Cells[row, 29].Value?.ToString() ?? "").Trim(),
                            Address = (worksheet.Cells[row, 7].Value?.ToString() ?? "").Trim(),
                            ContactName = (worksheet.Cells[row, 20].Value?.ToString() ?? "").Trim(),
                            ContactPhone = (worksheet.Cells[row, 21].Value?.ToString() ?? "").Trim(),
                            IsEnable = 1,
                            DestinationAddress = null,
                            Mileage = 0,
                            GroupId = null,
                            ProvinceId = 0,
                            CityId = 0,
                            DistrictId = 0,
                            CustomerType = 1,
                            IndustryId = null,
                            LocationAreaId = null,
                            TimeoutDays = 0
                        };
                        
                        customers.Add(customer);
                       
                    }
                }
                return customers;
            }
            catch (Exception ex)
            {
                throw new Exception($"解析Excel数据失败: {ex.Message}", ex);
            }
        }

        public List<SqTransportCorp> ReadExcelToTransportCorpList(string filePath)
        {
            var transportCorps = new List<SqTransportCorp>();
            try
            {
                if (!ValidateExcelFile(filePath))
                    throw new FileNotFoundException("Excel文件不存在或格式不正确");
                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = Math.Min(worksheet.Dimension.Columns, 30); 
                    for (int row = 2; row <= rowCount; row++)
                    {
                        // 跳过空行
                        if (worksheet.Cells[row, 1].Value == null ||
                            string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Value.ToString()))
                        {
                            continue;
                        }
                        var transportCorp = new SqTransportCorp
                        {
                            Id = ConvertToMD5((worksheet.Cells[row, 5].Value?.ToString() ?? "").Trim()),
                            Name = (worksheet.Cells[row, 5].Value?.ToString() ?? "").Trim(),
                            Address = (worksheet.Cells[row, 7].Value?.ToString() ?? "").Trim(),
                            CorpType = 1,
                            ContactName = (worksheet.Cells[row, 8].Value?.ToString() ?? "").Trim(),
                            ContactPhone = null,
                            DriverCount = null,
                            TruckCount = null,
                            TransportCapacity = null,
                            Remark = (worksheet.Cells[row, 19].Value?.ToString() ?? "").Trim(),
                            CreateTime = DateTime.Now,
                            CreateBy = "admin",
                            UpdateTime = DateTime.Now,
                            UpdateBy = "admin",
                            IsDeleted = 0,
                            AuditStatus = 3,
                            ParentId = null,
                            IsVirtual = 0,
                            HasSubCorp = 0,
                            LogisticsType = 0,
                            MaterialTypeId = null, 
                            MaterialTypeName = null,
                            Code = (worksheet.Cells[row, 4].Value?.ToString() ?? "").Trim(),
                            SimpleName = null,
                            LegalPersonName = (worksheet.Cells[row, 8].Value?.ToString() ?? "").Trim(),
                            LegalPersonEndTime = DateTime.TryParse((worksheet.Cells[row, 9].Value?.ToString() ?? "").Trim(), out DateTime lpEnd) ? lpEnd : DateTime.MinValue,
                            Uscc = (worksheet.Cells[row, 10].Value?.ToString() ?? "").Trim(),
                            LicenseEndTime = DateTime.TryParse((worksheet.Cells[row, 11].Value?.ToString() ?? "").Trim(), out DateTime licEnd) ? licEnd : DateTime.MinValue,
                            LicenseRange = (worksheet.Cells[row, 12].Value?.ToString() ?? "").Trim(),
                            TransportAllowRange = (worksheet.Cells[row, 13].Value?.ToString() ?? "").Trim(),
                            TransportAllowEndTime = DateTime.TryParse((worksheet.Cells[row, 14].Value?.ToString() ?? "").Trim(), out DateTime taEnd) ? taEnd : DateTime.MinValue,
                            SecurityResponsibleEndTime = DateTime.TryParse((worksheet.Cells[row, 15].Value?.ToString() ?? "").Trim(), out DateTime srEnd) ? srEnd : DateTime.MinValue,
                            HandlerEndTime = DateTime.TryParse((worksheet.Cells[row, 17].Value?.ToString() ?? "").Trim(), out DateTime hEnd) ? hEnd : DateTime.MinValue,
                            SecurityManagerEndTime = DateTime.TryParse((worksheet.Cells[row, 16].Value?.ToString() ?? "").Trim(), out DateTime smEnd) ? smEnd : DateTime.MinValue,
                            Email = (worksheet.Cells[row, 18].Value?.ToString() ?? "").Trim(),
                            AuditTime = DateTime.Now,
                            Enable = 0,
                            CorpCertTemplateGroupid = 11,
                            CreatorId = null,
                            TruckCertTemplateGroupid= 7,
                            DriverCertTemplateGroupid = 13,
                            Driver2CertTemplateGroupid = 17,
                            CustomerType = 1,
                            AuditBy = null
                        };
                        
                        transportCorps.Add(transportCorp);
                       
                    }
                }
                return transportCorps;
            }
            catch (Exception ex)
            {
                throw new Exception($"解析Excel数据失败: {ex.Message}", ex);
            }
        }
        public string GetMaterialJson(string materialNames)
        {
            var names = ParseMaterialNamesFromString(materialNames);
            var materials = GetMaterialsByNames(names);
            var json = MaterialsToJson(materials);
            return json;
        }
        public List<SqTruck> ReadExcelToTruckList(string filePath)
        {
            var trucks = new List<SqTruck>();
            try
            {
                if (!ValidateExcelFile(filePath))
                    throw new FileNotFoundException("Excel文件不存在或格式不正确");
                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = Math.Min(worksheet.Dimension.Columns, 50); 
                    for (int row = 2; row <= rowCount; row++)
                    {
                        // 跳过空行
                        if (worksheet.Cells[row, 1].Value == null ||
                            string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Value.ToString()))
                        {
                            continue;
                        }
                        string corpName = (worksheet.Cells[row, 2].Value?.ToString() ?? "").Trim();
                        string corpid = GetCorpIdByName(corpName);
                        //var rawTankFilling = (worksheet.Cells[row, 8].Value?.ToString() ?? "").Trim();

                        //// 解析 material names
                        //var materialNames = ParseMaterialNamesFromString(rawTankFilling);
                        //var materials = GetMaterialsByNames(materialNames);
                        //var tankFillingJson = MaterialsToJson(materials);

                        var truck = new SqTruck
                        {
                            PlateNumber = (worksheet.Cells[row, 3].Value?.ToString() ?? "").Trim(),
                            DriverId = null,
                            TransportType = 1,
                            Tonnage = Convert.ToSingle(worksheet.Cells[row, 14].Value ?? 0f),
                            Qualification = null,
                            AnInsTime = DateTime.Parse(DateTime.MinValue.ToString()),
                            AnInsvalidTime = 0,
                            ImageUrl = null,
                            Remark = (worksheet.Cells[row, 29].Value?.ToString() ?? "").Trim(),
                            CreateTime = DateTime.Now,
                            CreateBy = "admin",
                            UpdateTime = DateTime.Now,
                            UpdateBy = "admin",
                            IsDeleted = 0,
                            TransportCorpId = corpid,
                            SafetyOfficerId = null,
                            PlateColor = null,
                            DriverName = null,
                            SafetyOfficerName = null,
                            HangPlateNumber = (worksheet.Cells[row, 4].Value?.ToString() ?? "").Trim(),
                            AnInsIsLong = 0,
                            MaxGrossWeight = Convert.ToSingle(worksheet.Cells[row, 14].Value ?? 0f),
                            MaxTareWeight = Convert.ToSingle(worksheet.Cells[row, 12].Value ?? 0f),
                            TruckType = (worksheet.Cells[row, 5].Value?.ToString()== "Y")?1:0,
                            AllowableLoad = Convert.ToSingle(worksheet.Cells[row, 11].Value ?? 0f),
                            MinTareWeight = Convert.ToSingle(worksheet.Cells[row, 13].Value ?? 0f),
                            AuditStatus = 0,
                            AuditorId = "admin",
                            AuditUserName = "admin",
                            AuditDesc = null,
                            AuditTime = DateTime.Now,
                            CorpName = (worksheet.Cells[row, 2].Value?.ToString() ?? "").Trim(),
                            CreatorId = null,
                            Organization = null,
                            AxleNo = (int.TryParse((worksheet.Cells[row, 10].Value?.ToString() ?? "").Trim(), out int axle) ? axle : 0),
                            TankInspectionDeadline = DateTime.TryParse((worksheet.Cells[row, 6].Value?.ToString() ?? "").Trim(), out DateTime tid) ? tid : DateTime.MinValue,
                            TankMaterial = (worksheet.Cells[row, 7].Value?.ToString() ?? "").Trim(),
                            TankFillingMedium = GetMaterialJson((worksheet.Cells[row, 8].Value?.ToString() ?? "").Trim()),
                            TankAllowedCargo = GetMaterialJson((worksheet.Cells[row, 9].Value?.ToString() ?? "").Trim()),
                            Manager = null,
                            ManagerContact = (worksheet.Cells[row, 17].Value?.ToString() ?? "").Trim(),
                            Creator = "admin",
                            EditTime = DateTime.Now,
                            CertTemplateGroupId = 0,
                            DriverIdNumber = null,
                            SafetyOfficerIdNumber = null
                        };
                        
                        trucks.Add(truck);
                       
                    }
                }
                return trucks;
            }
            catch (Exception ex)
            {
                throw new Exception($"解析Excel数据失败: {ex.Message}", ex);
            }
        }

        public List<SqDriver> ReadExcelToDriverList(string filePath)
        {
            var sqdrivers = new List<SqDriver>();
            try
            {
                if (!ValidateExcelFile(filePath))
                    throw new FileNotFoundException("Excel文件不存在或格式不正确");
                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = Math.Min(worksheet.Dimension.Columns, 30); 
                    for (int row = 2; row <= rowCount; row++)
                    {
                        // 跳过空行
                        if (worksheet.Cells[row, 1].Value == null ||
                            string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Value.ToString()))
                        {
                            continue;
                        }
                        string corpName = (worksheet.Cells[row, 2].Value?.ToString() ?? "").Trim();
                        string corpid = GetCorpIdByName(corpName);
                        var sqdriver = new SqDriver
                        {
                            Name = (worksheet.Cells[row, 8].Value?.ToString() ?? "").Trim(),
                            Contact = (worksheet.Cells[row, 16].Value?.ToString() ?? "").Trim(),
                            IdNumber = (worksheet.Cells[row, 10].Value?.ToString() ?? "").Trim(),
                            IdValidTime = DateTime.TryParse((worksheet.Cells[row, 15].Value?.ToString() ?? "").Trim(), out DateTime idv) ? idv : DateTime.MinValue,
                            Status = 0,
                            CorpId = corpid,
                            Remark = (worksheet.Cells[row, 19].Value?.ToString() ?? "").Trim(),
                            CreateTime = DateTime.Now,
                            CreateBy = "admin",
                            UpdataTime = DateTime.Now,
                            UpdateBy = "admin",
                            IsDeleted = 0,
                            QuasiDrivingType = (worksheet.Cells[row, 12].Value?.ToString() ?? "").Trim().Substring(0, Math.Min(2, (worksheet.Cells[row, 12].Value?.ToString() ?? "").Trim().Length)),
                            DateOfFirst = DateTime.MinValue,
                            ValidTime = DateTime.TryParse((worksheet.Cells[row, 13].Value?.ToString() ?? "").Trim(), out DateTime vt) ? vt : DateTime.MinValue,
                            DriverType = 2,
                            CorpType = 1,
                            AuditStatus = 3,
                            AuditId = "admin",
                            AuditUserName = "admin",
                            AuditDesc = null,
                            AuditTime = DateTime.Now,
                            CreatorId = null,
                            CertTemplateGroupId = 0,
                            TankAllowedCargo = null
                        };
                        
                        sqdrivers.Add(sqdriver);
                       
                    }
                }
                return sqdrivers;
            }
            catch (Exception ex)
            {
                throw new Exception($"解析Excel数据失败: {ex.Message}", ex);
            }
        }

        public List<User> ReadExcelToUserList(string filePath)
        {
            var users = new List<User>();

            try
            {
                if (!ValidateExcelFile(filePath))
                    throw new FileNotFoundException("Excel文件不存在或格式不正确");

                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;
                    int colCount = Math.Min(worksheet.Dimension.Columns, 5); // 最多读取5列

                    for (int row = 2; row <= rowCount; row++)
                    {
                        // 跳过空行
                        if (worksheet.Cells[row, 1].Value == null ||
                            string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Value.ToString()))
                        {
                            continue;
                        }

                        var user = new User
                        {
                            Account = (worksheet.Cells[row, 1].Value?.ToString() ?? "").Trim(),
                            Password = (worksheet.Cells[row, 2].Value?.ToString() ?? "").Trim(),
                            Name = (worksheet.Cells[row, 3].Value?.ToString() ?? "").Trim(),
                            Sex = (worksheet.Cells[row, 4].Value?.ToString() ?? "").Trim(),
                            UserRole = (worksheet.Cells[row, 5].Value?.ToString() ?? "").Trim()
                        };

                        // 只添加有效用户
                        if (user.IsValid())
                        {
                            users.Add(user);
                        }
                    }
                }

                return users;
            }
            catch (Exception ex)
            {
                throw new Exception($"解析Excel数据失败: {ex.Message}", ex);
            }
        }

        public bool ValidateExcelFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                return false;

            string extension = Path.GetExtension(filePath).ToLower();
            return extension == ".xlsx" || extension == ".xls";
        }

        public List<string> GetSheetNames(string filePath)
        {
            try
            {
                if (!ValidateExcelFile(filePath))
                    return new List<string>();

                FileInfo fileInfo = new FileInfo(filePath);
                using (ExcelPackage excelPackage = new ExcelPackage(fileInfo))
                {
                    return excelPackage.Workbook.Worksheets
                        .Select(ws => ws.Name)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"获取工作表列表失败: {ex.Message}", ex);
            }
        }
    }
}
