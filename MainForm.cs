using LoadExcel.Models;
using LoadExcel.Services;
using LoadExcel.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace LoadExcel
{
    public partial class MainForm : Form
    {
        private readonly IExcelService _excelService;
        private readonly IDatabaseService _databaseService;
        private readonly IApiService _apiService;
        private readonly ApiConfig _apiConfig;
        private readonly bool _enableApiIntegration;

        public MainForm()
        {
            InitializeComponent();

            // 初始化服务
            _excelService = new ExcelService();
            _databaseService = new DatabaseService();
            _apiService = new ApiService();

            // 加载 AppSettings（从 appsettings.json）
            AppSettings.LoadSettings();

            // 简化 API 配置：不通过 apiSettings 节点获取，直接使用 AppSettings.ServerUrl
            _apiConfig = new ApiConfig
            {
                BaseUrl = AppSettings.ServerUrl ?? string.Empty,
                ImportEndpoint = string.Empty,
                AuthToken = string.Empty,
                TimeoutSeconds = 30
            };

            // 若 ServerUrl 非空则启用 API 集成
            _enableApiIntegration = !string.IsNullOrWhiteSpace(AppSettings.ServerUrl);

            if (_enableApiIntegration && !string.IsNullOrWhiteSpace(_apiConfig.BaseUrl))
            {
                try
                {
                    _apiService.Configure(_apiConfig);

                    // 以是否获取到 Token 为 API 服务就绪的标志
                    if (!string.IsNullOrWhiteSpace(_apiConfig.AuthToken))
                    {
                        radioApi.Enabled = true;
                        lblApiStatus.Text = "API服务已就绪（已获取Token）";
                    }
                    else
                    {
                        radioApi.Enabled = false;
                        lblApiStatus.Text = "API服务未就绪（未获取到Token）";
                    }
                }
                catch (Exception ex)
                {
                    radioApi.Enabled = false;
                    lblApiStatus.Text = "API服务配置失败";
                    // 可选记录或显示异常信息
                    System.Diagnostics.Debug.WriteLine($"配置API失败: {ex.Message}");
                }
            }
            else
            {
                radioApi.Enabled = false;
                lblApiStatus.Text = "API服务未配置";
            }

            // 测试数据库连接
            TestDatabaseConnection();
        }

        //private ApiConfig LoadApiConfig()
        //{
        //    var apiSettings = ConfigurationManager.GetSection("apiSettings") as System.Collections.Specialized.NameValueCollection;

        //    if (apiSettings == null)
        //        return new ApiConfig();

        //    return new ApiConfig
        //    {
        //        BaseUrl = apiSettings["BaseUrl"] ?? "",
        //        ImportEndpoint = apiSettings["ImportEndpoint"] ?? "api/import",
        //        AuthToken = apiSettings["AuthToken"] ?? "",
        //        TimeoutSeconds = int.Parse(apiSettings["TimeoutSeconds"] ?? "30")
        //    };
        //}

        private async void TestDatabaseConnection()
        {
            if (_databaseService.TestConnection())
            {
                lblDbStatus.Text = $"数据库连接正常 (数据量: {_databaseService.GetCount()})";
            }
            else
            {
                lblDbStatus.Text = "数据库连接失败";
            }

            if (_enableApiIntegration && radioApi.Enabled)
            {
                if (await _apiService.TestConnectionAsync())
                {
                    lblApiStatus.Text = "API服务连接正常";
                }
                else
                {
                    lblApiStatus.Text = "API服务连接失败";
                }
            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "Excel Files|*.xlsx;*.xls";
                    openFileDialog.Title = "选择Excel文件";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        txtFilePath.Text = openFileDialog.FileName;

                        if (_excelService.ValidateExcelFile(openFileDialog.FileName))
                        {
                            var sheetNames = _excelService.GetSheetNames(openFileDialog.FileName);
                            cmbSheets.DataSource = sheetNames;
                            cmbSheets.Enabled = sheetNames.Count > 1;

                            // 预览数据
                            PreviewExcelData(openFileDialog.FileName);
                            lblStatus.Text = "文件验证通过，可以导入";
                        }
                        else
                        {
                            MessageBox.Show("请选择有效的Excel文件！", "错误",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"选择文件时发生错误: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PreviewExcelData(string filePath)
        {
            try
            {
                var dataTable = _excelService.ReadExcelForPreview(filePath);
                dataGridViewPreview.DataSource = dataTable;
                lblRecordCount.Text = $"共 {dataTable.Rows.Count} 条记录";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"预览数据失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private async void btnImport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtFilePath.Text) || !_excelService.ValidateExcelFile(txtFilePath.Text))
            {
                MessageBox.Show("请先选择有效的Excel文件！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 禁用按钮防止重复点击
            SetControlsEnabled(false);

            try
            {
                ImportResult result = null;

                switch (AppSettings.tableName)
                {
                    case "user":
                        result = await ImportGenericAsync<User>(_excelService.ReadExcelToUserList, _databaseService.ImportUsers,null);
                        break;
                    case "customer":
                        result = await ImportGenericAsync<SqCustomer>(_excelService.ReadExcelToCustomerList, _databaseService.ImportCustomers, null);
                        break;
                    case "transport_corp":
                        result = await ImportGenericAsync<SqTransportCorp>(_excelService.ReadExcelToTransportCorpList, _databaseService.ImportTransportCorps, null);
                        break;
                    case "truck":
                        result = await ImportGenericAsync<SqTruck>(_excelService.ReadExcelToTruckList, _databaseService.ImportTrucks, null);
                        break;
                    case "driver":
                        result = await ImportGenericAsync<SqDriver>(_excelService.ReadExcelToDriverList, _databaseService.ImportDrivers, null);
                        break;
                    default:
                        MessageBox.Show("未知的数据类型，无法导入。", "错误",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }

                if (result != null)
                {
                    ShowImportResult(result);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入过程发生错误: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "导入失败";
            }
            finally
            {
                SetControlsEnabled(true);
                progressBar.Value = 0;
            }
        }

        // 泛型导入通用方法：读取 -> 显示进度 -> 调用数据库或 API 导入
        private async Task<ImportResult> ImportGenericAsync<T>(Func<string, List<T>> readFunc,
            Func<List<T>, ImportResult> dbImportFunc,
            Func<List<T>, Task<ImportResult>> apiImportFunc)
        {
            var list = readFunc(txtFilePath.Text);
            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Excel文件中没有有效数据！", "提示",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }

            lblStatus.Text = $"找到 {list.Count} 条有效数据，开始导入...";
            progressBar.Maximum = list.Count;
            progressBar.Value = 0;

            if (radioDatabase.Checked)
            {
                return dbImportFunc(list);
            }

            if (radioApi.Checked && _enableApiIntegration)
            {
                if (apiImportFunc != null)
                {
                    return await apiImportFunc(list);
                }

                return new ImportResult { IsSuccess = false, ErrorMessage = "API 导入未实现" };
            }

            MessageBox.Show("请选择导入目标！", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return null;
        }

        private void SetControlsEnabled(bool enabled)
        {
            btnBrowse.Enabled = enabled;
            btnImport.Enabled = enabled;
            radioDatabase.Enabled = enabled;
            radioApi.Enabled = enabled && _enableApiIntegration;
            btnClear.Enabled = enabled;
        }

        private void ShowImportResult(ImportResult result)
        {
            if (result.IsSuccess)
            {
                lblStatus.Text = $"导入完成！成功: {result.SuccessCount} 条, 失败: {result.FailedCount} 条";

                string target = radioDatabase.Checked ? "数据库" : "API";
                MessageBox.Show(
                    $"{target}导入完成！\n成功导入: {result.SuccessCount} 条记录\n失败: {result.FailedCount} 条记录",
                    "导入完成", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 更新连接状态显示
                TestDatabaseConnection();
            }
            else
            {
                lblStatus.Text = "导入失败";
                MessageBox.Show($"导入失败: {result.ErrorMessage}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // 清空所有数据
            txtFilePath.Text = string.Empty;
            dataGridViewPreview.DataSource = null;
            progressBar.Value = 0;
            lblStatus.Text = "就绪";
            lblRecordCount.Text = "共 0 条记录";
            cmbSheets.DataSource = null;
            cmbSheets.Enabled = false;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblStatus.Text = "就绪";
            progressBar.Value = 0;
            radioDatabase.Checked = true;
        }

        private void lnkSettings_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // 可以在这里打开设置窗体来配置API参数等
            MessageBox.Show("设置功能待实现...", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
