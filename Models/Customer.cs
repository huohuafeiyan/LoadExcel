using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Models
{
    public class Customer
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public bool IsEnable { get; set; }
        public string Memo { get; set; }
        public string DestinationAddress { get; set; }
        public double Mileage { get; set; }
        public string GroupId { get; set; }
        public int ProvinceId { get; set; }
        public int CityId { get; set; }
        public int DistrictId { get; set; }
        public int CustomerType { get; set; }
        public string IndustryId { get; set; }
        public string LocationAreaId { get; set; }
        public int TimeOutDays { get; set; }


    }
    public class SqCustomer
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Memo { get; set; }
        public string Address { get; set; }
        public string ContactName { get; set; }
        public string ContactPhone { get; set; }
        public int IsEnable { get; set; }
        public string DestinationAddress { get; set; }
        public double Mileage { get; set; }
        public string GroupId { get; set; }
        public int ProvinceId { get; set; }
        public int CityId { get; set; }
        public int DistrictId { get; set; }
        public int CustomerType { get; set; }
        public string IndustryId { get; set; }
        public string LocationAreaId { get; set; }
        public int TimeoutDays { get; set; }
    }
}
