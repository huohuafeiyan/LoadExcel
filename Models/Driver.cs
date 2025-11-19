using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Models
{
    public class Driver
    {
        public string Id { get; set; }
        public DateTime CreateTime { get; set; }
        public string CreateBy { get; set; }
        public string CreatorId { get; set; }
        public DateTime UpdateTime { get; set; }
        public string UpdateBy { get; set; }
        public string PlateNumber { get; set; }
        public string Organization { get; set; }
        public string TransportCorpId { get; set; }
        public string PlateColor { get; set; }
        public string DriverIdNumber { get; set; }
        public string DriverName { get; set; }
        public string SafetyOfficerIdNumber { get; set; }
        public string SafetyOfficerName { get; set; }
        public int TransportType { get; set; }
        public double Tonnage { get; set; }
        public double AllowableLoad { get; set; }
        public double MaxTareWeight { get; set; }
        public double MinTareWeight { get; set; }
        public double MaxGrossWeight { get; set; }
        public string Qualification { get; set; }
        public DateTime AnInsTime { get; set; }
        public int AnInsValidTime { get; set; }
        public bool AnInsIsLong { get; set; }
        public string ImageUrl { get; set; }
        public string HangPlateNumber { get; set; }
        public string Remark { get; set; }
        public int TruckType { get; set; }
        public string Manager { get; set; }
        public int AuditStatus { get; set; }
        public string AuditorId { get; set; }
        public string AuditUserName { get; set; }
        public string AuditDesc { get; set; }
        public DateTime AuditTime { get; set; }        
    }
    public class SqDriver
    {
        public string Name { get; set; }
        public string Contact { get; set; }
        public string IdNumber { get; set; }
        public DateTime IdValidTime { get; set; }
        public int Status { get; set; }
        public string CorpId { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime UpdataTime { get; set; }
        public string UpdateBy { get; set; }
        public int IsDeleted { get; set; }
        public string QuasiDrivingType { get; set; }
        public DateTime DateOfFirst { get; set; }
        public DateTime ValidTime { get; set; }
        public int DriverType { get; set; }
        public int CorpType { get; set; }
        public int AuditStatus { get; set; }
        public string AuditId { get; set; }
        public string AuditUserName { get; set; }
        public string AuditDesc { get; set; }
        public DateTime AuditTime { get; set; }
        public string CreatorId { get; set; }
        public int CertTemplateGroupId { get; set; }
        public string TankAllowedCargo { get; set; }
        }
}
