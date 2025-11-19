using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Models
{
    public class Truck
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
        public int AxleNo { get; set; }
        public DateTime TankInspectionDeadline { get; set; }
        public string TankMaterial { get; set; }

       

    }
    public class SqTruck
    {
        public string PlateNumber { get; set; }
        public string DriverId { get; set; }
        public int TransportType { get; set; }
        public float Tonnage { get; set; }
        public string Qualification { get; set; }
        public DateTime AnInsTime { get; set; }
        public int AnInsvalidTime { get; set; }
        public string ImageUrl { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime UpdateTime { get; set; }
        public string UpdateBy { get; set; }
        public int IsDeleted { get; set; }
        public string TransportCorpId { get; set; }
        public string SafetyOfficerId { get; set; }
        public string PlateColor { get; set; }
        public string DriverName { get; set; }
        public string SafetyOfficerName { get; set; }
        public string HangPlateNumber { get; set; }
        public int AnInsIsLong { get; set; }
        public float MaxGrossWeight { get; set; }
        public float MaxTareWeight { get; set; }
        public int TruckType { get; set; }
        public float AllowableLoad { get; set; }
        public float MinTareWeight { get; set; }
        public int AuditStatus { get; set; }
        public string AuditorId { get; set; }
        public string AuditUserName { get; set; }
        public string AuditDesc { get; set; }
        public DateTime AuditTime { get; set; }
        public string CorpName { get; set; }
        public string CreatorId { get; set; }
        public string Organization { get; set; }
        public int AxleNo { get; set; }
        public DateTime TankInspectionDeadline { get; set; }
        public string TankMaterial { get; set; }
        public string TankFillingMedium { get; set; }
        public string TankAllowedCargo { get; set; }
        public string Manager { get; set; }
        public string ManagerContact { get; set; }
        public string Creator { get; set; }
        public DateTime EditTime { get; set; }
        public int CertTemplateGroupId { get; set; }
        public string DriverIdNumber { get; set; }
        public string SafetyOfficerIdNumber { get; set; }

    }
}
