using LoadExcel.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Services.Interfaces
{
    public interface IDatabaseService
    {
        ImportResult ImportUsers(List<User> users);
        ImportResult ImportCustomers(List<SqCustomer> customers);
        ImportResult ImportDrivers(List<SqDriver> drivers);
        ImportResult ImportTrucks(List<SqTruck> trucks);
        ImportResult ImportTransportCorps(List<SqTransportCorp> transportCorps);

        bool TestConnection();
        int GetCount();
    }
}