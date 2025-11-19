using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Models
{
    public class ImportResult
    {
        public bool IsSuccess { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public string ErrorMessage { get; set; }
        public int TotalRecords => SuccessCount + FailedCount;

        public ImportResult()
        {
            IsSuccess = true;
        }
    }
}
