using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Models
{
    public class TransportCorp
    {
        public string Id { get; set; }
        public DateTime CreateTime { get; set; }
        public string CreateBy { get; set; }
        public string CreatorId { get; set; }
        public DateTime UpdateTime { get; set; }
        public string UpdateBy { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string SimpleName { get; set; }
        public string Address { get; set; }
        public string LegalPersonName { get; set; }
        public DateTime LegalPersonEndTime { get; set; }
        public string Uscc { get; set; }
        public DateTime LicenseEndTime { get; set; }
        public string LicenseRange { get; set; }
        public string TransportAllowRange { get; set; }
        public DateTime TransportAllowEndTime { get; set; }
        public DateTime SecurityResponsibleEndTime { get; set; }
        public DateTime SecurityManagerEndTime { get; set; }
        public DateTime HandlerEndTime { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string Email { get; set; }
        public string DriverCount { get; set; }
        public string TruckCount { get; set; }
        public string TransportCapacity { get; set; }
        public string Remark { get; set; }
        public int CorpType { get; set; }
        public string MaterialTypeId { get; set; }
        public string MaterialTypeName { get; set; }
        public int AuditStatus { get; set; }
        public DateTime AuditTime { get; set; }
        public string AuditBy { get; set; }
        public bool Enable { get; set; }
        public int CorpCertTemplateGroupId { get; set; }
        public int TruckCertTemplateGroupId { get; set; }
        public int DriverCertTemplateGroupId { get; set; }
        public int Driver2CertTemplateGroupId { get; set; }
        public bool AddUser { get; set; }
    
        

    }
    public class SqTransportCorp
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int CorpType { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public string DriverCount { get; set; }
        public string TruckCount { get; set; }
        public string TransportCapacity { get; set; }
        public string Remark { get; set; }
        public DateTime CreateTime { get; set; }
        public string CreateBy { get; set; }
        public DateTime UpdateTime { get; set; }
        public string UpdateBy { get; set; }
        public int IsDeleted { get; set; }
        public int AuditStatus { get; set; }
        public string ParentId { get; set; }
        public int IsVirtual { get; set; }
        public int HasSubCorp { get; set; }
        public int LogisticsType { get; set; }
        public string MaterialTypeId { get; set; }
        public string MaterialTypeName { get; set; }
        public string Code { get; set; }
        public string SimpleName { get; set; }
        public string LegalPersonName { get; set; }
        public DateTime LegalPersonEndTime { get; set; }
        public string Uscc { get; set; }
        public DateTime LicenseEndTime { get; set; }
        public string LicenseRange { get; set; }
        public string TransportAllowRange{ get; set; }
        public DateTime TransportAllowEndTime { get; set; }
        public DateTime SecurityResponsibleEndTime { get; set; }
        public DateTime SecurityManagerEndTime { get; set; }
        public DateTime HandlerEndTime { get; set; }
        public string Email { get; set; }
        public DateTime AuditTime { get; set; }
        public int Enable { get; set; }
        public int CorpCertTemplateGroupid { get; set; }
        public string CreatorId { get; set; }
        public int TruckCertTemplateGroupid { get; set; }
        public int DriverCertTemplateGroupid { get; set; }
        public int Driver2CertTemplateGroupid { get; set; }
        public int CustomerType { get; set; }
        public string AuditBy { get; set; }

    }
}
