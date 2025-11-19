using LoadExcel.Models;
using LoadExcel.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoadExcel.Services
{
    public class DatabaseService : IDatabaseService
    {
        private readonly string _connectionString = AppSettings.ConnectionString;
        public string tableName = AppSettings.tableName;

        // Helper to convert CLR values to DBNull where appropriate
        private object ToDbValue(object value)
        {
            if (value == null)
                return DBNull.Value;

            if (value is DateTime dt)
            {
                // Treat default DateTime (MinValue) as null
                if (dt == default(DateTime) || dt == DateTime.MinValue)
                    return DBNull.Value;
                return dt;
            }

            return value;
        }

        public ImportResult ImportUsers(List<User> users)
        {
            var result = new ImportResult();

            if (users == null || !users.Any())
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的用户数据";
                return result;
            }

            string sql = @"INSERT INTO Users (Account, Password, Name, Sex, UserRole, CreateTime) 
                           VALUES (@Account, @Password, @Name, @Sex, @UserRole, @CreateTime)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var user in users)
                        {
                            try
                            {
                                if (!user.IsValid())
                                {
                                    result.FailedCount++;
                                    continue;
                                }

                                using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@Account", ToDbValue(user.Account));
                                    command.Parameters.AddWithValue("@Password", ToDbValue(user.Password));
                                    command.Parameters.AddWithValue("@Name", ToDbValue(user.Name));
                                    command.Parameters.AddWithValue("@Sex", ToDbValue(user.Sex));
                                    command.Parameters.AddWithValue("@UserRole", ToDbValue(user.UserRole));
                                    command.Parameters.AddWithValue("@CreateTime", ToDbValue(user.CreateTime));

                                    int affectedRows = command.ExecuteNonQuery();
                                    if (affectedRows > 0)
                                    {
                                        result.SuccessCount++;
                                    }
                                    else
                                    {
                                        result.FailedCount++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                // 记录单个用户导入失败，但不停止整个流程
                                result.FailedCount++;
                                // 在实际应用中，可以记录更详细的错误日志
                                System.Diagnostics.Debug.WriteLine($"导入用户失败 {user.Account}: {ex.Message}");
                            }
                        }

                        transaction.Commit();
                        result.IsSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.IsSuccess = false;
                        result.ErrorMessage = $"数据库导入失败: {ex.Message}";
                    }
                }
            }

            return result;
        }
        public ImportResult ImportDrivers(List<SqDriver> drivers)
        {
            var result = new ImportResult();
            if (drivers == null || !drivers.Any())
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的司机数据";
                return result;
            }
            var sql = $@"INSERT INTO {tableName} (name, contact, id_number, id_valid_time, status, corp_id, remark, create_time, create_by, update_time, update_by, is_deleted, quasi_driving_type, date_of_first, valid_time, driver_type, corp_type, audit_status, auditor_id, audit_user_name, audit_desc, audit_time, creator_id, cert_template_group_id, TankAllowedCargo) 
                          VALUES (@Name, @Contact, @IdNumber, @IdValidTime, @Status, @CorpId, @Remark, @CreateTime, @CreateBy, @UpdataTime, @UpdateBy, @IsDeleted, @QuasiDrivingType, @DateOfFirst, @ValidTime, @DriverType, @CorpType, @AuditStatus, @AuditId, @AuditUserName, @AuditDesc, @AuditTime, @CreatorId, @CertTemplateGroupId, @TankAllowedCargo)";
            var conn = new SqlConnection(_connectionString);
            
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var driver in drivers)
                        {
                            try
                            {
                                using (SqlCommand command = new SqlCommand(sql, conn, transaction))
                                {
                                    command.Parameters.AddWithValue("@Name", ToDbValue(driver.Name));
                                    command.Parameters.AddWithValue("@Contact", ToDbValue(driver.Contact));
                                    command.Parameters.AddWithValue("@IdNumber", ToDbValue(driver.IdNumber));
                                    command.Parameters.AddWithValue("@IdValidTime", ToDbValue(driver.IdValidTime)); 
                                    command.Parameters.AddWithValue("@Status", ToDbValue(driver.Status));
                                    command.Parameters.AddWithValue("@CorpId", ToDbValue(driver.CorpId));
                                    command.Parameters.AddWithValue("@Remark", ToDbValue(driver.Remark));
                                    command.Parameters.AddWithValue("@CreateTime", ToDbValue(driver.CreateTime));
                                    command.Parameters.AddWithValue("@CreateBy", ToDbValue(driver.CreateBy));
                                    command.Parameters.AddWithValue("@UpdataTime", ToDbValue(driver.UpdataTime));
                                    command.Parameters.AddWithValue("@UpdateBy", ToDbValue(driver.UpdateBy));
                                    command.Parameters.AddWithValue("@IsDeleted", ToDbValue(driver.IsDeleted));
                                    command.Parameters.AddWithValue("@QuasiDrivingType", ToDbValue(driver.QuasiDrivingType));
                                    command.Parameters.AddWithValue("@DateOfFirst", ToDbValue(driver.DateOfFirst));
                                    command.Parameters.AddWithValue("@ValidTime", ToDbValue(driver.ValidTime));
                                    command.Parameters.AddWithValue("@DriverType", ToDbValue(driver.DriverType));
                                    command.Parameters.AddWithValue("@CorpType", ToDbValue(driver.CorpType));
                                    command.Parameters.AddWithValue("@AuditStatus", ToDbValue(driver.AuditStatus));
                                    command.Parameters.AddWithValue("@AuditId", ToDbValue(driver.AuditId));
                                    command.Parameters.AddWithValue("@AuditUserName", ToDbValue(driver.AuditUserName));
                                    command.Parameters.AddWithValue("@AuditDesc", ToDbValue(driver.AuditDesc));
                                    command.Parameters.AddWithValue("@AuditTime", ToDbValue(driver.AuditTime));
                                    command.Parameters.AddWithValue("@CreatorId", ToDbValue(driver.CreatorId));
                                    command.Parameters.AddWithValue("@CertTemplateGroupId", ToDbValue(driver.CertTemplateGroupId));
                                    command.Parameters.AddWithValue("@TankAllowedCargo", ToDbValue(driver.TankAllowedCargo));
                                    var affectedRows = command.ExecuteNonQuery();
                                    if (affectedRows > 0)
                                    {
                                        result.SuccessCount++;
                                    }
                                    else
                                    {
                                        result.FailedCount++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                result.FailedCount++;
                                System.Diagnostics.Debug.WriteLine($"导入司机失败 {driver.Name}: {ex.Message}");

                            }
                        }
                        transaction.Commit();
                        result.IsSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.IsSuccess = false;
                        result.ErrorMessage = $"数据库导入失败: {ex.Message}";
                    }
                }

            return result;
        }

        // Implement ImportCustomers
        public ImportResult ImportCustomers(List<SqCustomer> customers)
        {
            var result = new ImportResult();
            if (customers == null || !customers.Any())
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的客户数据";
                return result;
            }

            string sql = $@"INSERT INTO {tableName} (id, code, name, memo, address, contact_name, contact_phone, is_enable, destination_address, mileage, group_id, province_id, city_id, district_id, customer_type, industry_id, location_area_id, timeout_days)
                           VALUES (@Id, @Code, @Name, @Memo, @Address, @ContactName, @ContactPhone, @IsEnable, @DestinationAddress, @Mileage, @GroupId, @ProvinceId, @CityId, @DistrictId, @CustomerType, @IndustryId, @LocationAreaId, @TimeoutDays)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var customer in customers)
                        {
                            try
                            {
                                using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@Id", ToDbValue(customer.Id));
                                    command.Parameters.AddWithValue("@Code", ToDbValue(customer.Code));
                                    command.Parameters.AddWithValue("@Name", ToDbValue(customer.Name));
                                    command.Parameters.AddWithValue("@Memo", ToDbValue(customer.Memo));
                                    command.Parameters.AddWithValue("@Address", ToDbValue(customer.Address));
                                    command.Parameters.AddWithValue("@ContactName", ToDbValue(customer.ContactName));
                                    command.Parameters.AddWithValue("@ContactPhone", ToDbValue(customer.ContactPhone));
                                    command.Parameters.AddWithValue("@IsEnable", ToDbValue(customer.IsEnable));
                                    command.Parameters.AddWithValue("@DestinationAddress", ToDbValue(customer.DestinationAddress));
                                    command.Parameters.AddWithValue("@Mileage", ToDbValue(customer.Mileage));
                                    command.Parameters.AddWithValue("@GroupId", ToDbValue(customer.GroupId));
                                    command.Parameters.AddWithValue("@ProvinceId", ToDbValue(customer.ProvinceId));
                                    command.Parameters.AddWithValue("@CityId", ToDbValue(customer.CityId));
                                    command.Parameters.AddWithValue("@DistrictId", ToDbValue(customer.DistrictId));
                                    command.Parameters.AddWithValue("@CustomerType", ToDbValue(customer.CustomerType));
                                    command.Parameters.AddWithValue("@IndustryId", ToDbValue(customer.IndustryId));
                                    command.Parameters.AddWithValue("@LocationAreaId", ToDbValue(customer.LocationAreaId));
                                    command.Parameters.AddWithValue("@TimeoutDays", ToDbValue(customer.TimeoutDays));

                                    int affectedRows = command.ExecuteNonQuery();
                                    if (affectedRows > 0)
                                    {
                                        result.SuccessCount++;
                                    }
                                    else
                                    {
                                        result.FailedCount++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                result.FailedCount++;
                                System.Diagnostics.Debug.WriteLine($"导入客户失败 {customer.Name}: {ex.Message}");
                            }
                        }

                        transaction.Commit();
                        result.IsSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.IsSuccess = false;
                        result.ErrorMessage = $"数据库导入失败: {ex.Message}";
                    }
                }
            }

            return result;
        }

        // Implement ImportTrucks
        public ImportResult ImportTrucks(List<SqTruck> trucks)
        {
            var result = new ImportResult();
            if (trucks == null || !trucks.Any())
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的卡车数据";
                return result;
            }

            string sql = $@"INSERT INTO {tableName} (plate_number, driver_id, transport_type, tonnage, qualification, an_ins_time, an_insvalid_time, image_url, remark, create_time, create_by, update_time, update_by, is_deleted, transport_corp_id, safety_officer_id, plate_color, driver_name, safety_officer_name, hang_plate_number, an_ins_is_long, max_gross_weight, max_tare_weight, truck_type, allowable_load, min_tare_weight, audit_status, auditor_id, audit_user_name, audit_desc, audit_time, corp_name, creator_id, organization, axle_no, tank_inspection_deadline, tank_material, tank_filling_medium, tank_allowed_cargo, manager, manager_contact, creator, edit_time, cert_template_group_id, driver_id_number, safety_officer_id_number)
                           VALUES (@PlateNumber, @DriverId, @TransportType, @Tonnage, @Qualification, @AnInsTime, @AnInsvalidTime, @ImageUrl, @Remark, @CreateTime, @CreateBy, @UpdateTime, @UpdateBy, @IsDeleted, @TransportCorpId, @SafetyOfficerId, @PlateColor, @DriverName, @SafetyOfficerName, @HangPlateNumber, @AnInsIsLong, @MaxGrossWeight, @MaxTareWeight, @TruckType, @AllowableLoad, @MinTareWeight, @AuditStatus, @AuditorId, @AuditUserName, @AuditDesc, @AuditTime, @CorpName, @CreatorId, @Organization, @AxleNo, @TankInspectionDeadline, @TankMaterial, @TankFillingMedium, @TankAllowedCargo, @Manager, @ManagerContact, @Creator, @EditTime, @CertTemplateGroupId, @DriverIdNumber, @SafetyOfficerIdNumber)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var truck in trucks)
                        {
                            try
                            {
                                using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@PlateNumber", ToDbValue(truck.PlateNumber));
                                    command.Parameters.AddWithValue("@DriverId", ToDbValue(truck.DriverId));
                                    command.Parameters.AddWithValue("@TransportType", ToDbValue(truck.TransportType));
                                    command.Parameters.AddWithValue("@Tonnage", ToDbValue(truck.Tonnage));
                                    command.Parameters.AddWithValue("@Qualification", ToDbValue(truck.Qualification));
                                    command.Parameters.AddWithValue("@AnInsTime", ToDbValue(truck.AnInsTime));
                                    command.Parameters.AddWithValue("@AnInsvalidTime", ToDbValue(truck.AnInsvalidTime));
                                    command.Parameters.AddWithValue("@ImageUrl", ToDbValue(truck.ImageUrl));
                                    command.Parameters.AddWithValue("@Remark", ToDbValue(truck.Remark));
                                    command.Parameters.AddWithValue("@CreateTime", ToDbValue(truck.CreateTime));
                                    command.Parameters.AddWithValue("@CreateBy", ToDbValue(truck.CreateBy));
                                    command.Parameters.AddWithValue("@UpdateTime", ToDbValue(truck.UpdateTime));
                                    command.Parameters.AddWithValue("@UpdateBy", ToDbValue(truck.UpdateBy));
                                    command.Parameters.AddWithValue("@IsDeleted", ToDbValue(truck.IsDeleted));
                                    command.Parameters.AddWithValue("@TransportCorpId", ToDbValue(truck.TransportCorpId));
                                    command.Parameters.AddWithValue("@SafetyOfficerId", ToDbValue(truck.SafetyOfficerId));
                                    command.Parameters.AddWithValue("@PlateColor", ToDbValue(truck.PlateColor));
                                    command.Parameters.AddWithValue("@DriverName", ToDbValue(truck.DriverName));
                                    command.Parameters.AddWithValue("@SafetyOfficerName", ToDbValue(truck.SafetyOfficerName));
                                    command.Parameters.AddWithValue("@HangPlateNumber", ToDbValue(truck.HangPlateNumber));
                                    command.Parameters.AddWithValue("@AnInsIsLong", ToDbValue(truck.AnInsIsLong));
                                    command.Parameters.AddWithValue("@MaxGrossWeight", ToDbValue(truck.MaxGrossWeight));
                                    command.Parameters.AddWithValue("@MaxTareWeight", ToDbValue(truck.MaxTareWeight));
                                    command.Parameters.AddWithValue("@TruckType", ToDbValue(truck.TruckType));
                                    command.Parameters.AddWithValue("@AllowableLoad", ToDbValue(truck.AllowableLoad));
                                    command.Parameters.AddWithValue("@MinTareWeight", ToDbValue(truck.MinTareWeight));
                                    command.Parameters.AddWithValue("@AuditStatus", ToDbValue(truck.AuditStatus));
                                    command.Parameters.AddWithValue("@AuditorId", ToDbValue(truck.AuditorId));
                                    command.Parameters.AddWithValue("@AuditUserName", ToDbValue(truck.AuditUserName));
                                    command.Parameters.AddWithValue("@AuditDesc", ToDbValue(truck.AuditDesc));
                                    command.Parameters.AddWithValue("@AuditTime", ToDbValue(truck.AuditTime));
                                    command.Parameters.AddWithValue("@CorpName", ToDbValue(truck.CorpName));
                                    command.Parameters.AddWithValue("@CreatorId", ToDbValue(truck.CreatorId));
                                    command.Parameters.AddWithValue("@Organization", ToDbValue(truck.Organization));
                                    command.Parameters.AddWithValue("@AxleNo", ToDbValue(truck.AxleNo));
                                    command.Parameters.AddWithValue("@TankInspectionDeadline", ToDbValue(truck.TankInspectionDeadline));
                                    command.Parameters.AddWithValue("@TankMaterial", ToDbValue(truck.TankMaterial));
                                    command.Parameters.AddWithValue("@TankFillingMedium", ToDbValue(truck.TankFillingMedium));
                                    command.Parameters.AddWithValue("@TankAllowedCargo", ToDbValue(truck.TankAllowedCargo));
                                    command.Parameters.AddWithValue("@Manager", ToDbValue(truck.Manager));
                                    command.Parameters.AddWithValue("@ManagerContact", ToDbValue(truck.ManagerContact));
                                    command.Parameters.AddWithValue("@Creator", ToDbValue(truck.Creator));
                                    command.Parameters.AddWithValue("@EditTime", ToDbValue(truck.EditTime));
                                    command.Parameters.AddWithValue("@CertTemplateGroupId", ToDbValue(truck.CertTemplateGroupId));
                                    command.Parameters.AddWithValue("@DriverIdNumber", ToDbValue(truck.DriverIdNumber));
                                    command.Parameters.AddWithValue("@SafetyOfficerIdNumber", ToDbValue(truck.SafetyOfficerIdNumber));

                                    int affectedRows = command.ExecuteNonQuery();
                                    if (affectedRows > 0)
                                    {
                                        result.SuccessCount++;
                                    }
                                    else
                                    {
                                        result.FailedCount++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                result.FailedCount++;
                                System.Diagnostics.Debug.WriteLine($"导入卡车失败 {truck.PlateNumber}: {ex.Message}");

                            }
                        }
                        transaction.Commit();
                        result.IsSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.IsSuccess = false;
                        result.ErrorMessage = $"数据库导入失败: {ex.Message}";
                    }
                }
            }

            return result;
        }

        // Implement ImportTransportCorps
        public ImportResult ImportTransportCorps(List<SqTransportCorp> transportCorps)
        {
            var result = new ImportResult();
            if (transportCorps == null || !transportCorps.Any())
            {
                result.IsSuccess = false;
                result.ErrorMessage = "没有要导入的运输公司数据";
                return result;
            }

            string sql = $@"INSERT INTO {tableName} (id, name, address, corp_type, contact_name, contact_phone, driver_count, truck_count, transport_capacity, remark, create_time, create_by, update_time, update_by, is_deleted, audit_status, parent_id, is_virtual, has_sub_corp, logistics_type, material_type_id, material_type_name, code, simple_name, legal_person_name, legal_person_end_time, uscc, license_end_time, license_range, transport_allow_range, transport_allow_end_time, security_responsible_end_time, security_manager_end_time, handler_end_time, email, audit_time, enable, corp_cert_template_groupid, creator_id, truck_cert_template_groupid, driver_cert_template_groupid, driver2_cert_template_groupid, customer_type, audit_by)
                           VALUES (@Id, @Name, @Address, @CorpType, @ContactName, @ContactPhone, @DriverCount, @TruckCount, @TransportCapacity, @Remark, @CreateTime, @CreateBy, @UpdateTime, @UpdateBy, @IsDeleted, @AuditStatus, @ParentId, @IsVirtual, @HasSubCorp, @LogisticsType, @MaterialTypeId, @MaterialTypeName, @Code, @SimpleName, @LegalPersonName, @LegalPersonEndTime, @Uscc, @LicenseEndTime, @LicenseRange, @TransportAllowRange, @TransportAllowEndTime, @SecurityResponsibleEndTime, @SecurityManagerEndTime, @HandlerEndTime, @Email, @AuditTime, @Enable, @CorpCertTemplateGroupid, @CreatorId, @TruckCertTemplateGroupid, @DriverCertTemplateGroupid, @Driver2CertTemplateGroupid, @CustomerType, @AuditBy)";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var corp in transportCorps)
                        {
                            try
                            {
                                using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                                {
                                    command.Parameters.AddWithValue("@Id", ToDbValue(corp.Id));
                                    command.Parameters.AddWithValue("@Name", ToDbValue(corp.Name));
                                    command.Parameters.AddWithValue("@Address", ToDbValue(corp.Address));
                                    command.Parameters.AddWithValue("@CorpType", ToDbValue(corp.CorpType));
                                    command.Parameters.AddWithValue("@ContactName", ToDbValue(corp.ContactName));
                                    command.Parameters.AddWithValue("@ContactPhone", ToDbValue(corp.ContactPhone));
                                    command.Parameters.AddWithValue("@DriverCount", ToDbValue(corp.DriverCount));
                                    command.Parameters.AddWithValue("@TruckCount", ToDbValue(corp.TruckCount));
                                    command.Parameters.AddWithValue("@TransportCapacity", ToDbValue(corp.TransportCapacity));
                                    command.Parameters.AddWithValue("@Remark", ToDbValue(corp.Remark));
                                    command.Parameters.AddWithValue("@CreateTime", ToDbValue(corp.CreateTime));
                                    command.Parameters.AddWithValue("@CreateBy", ToDbValue(corp.CreateBy));
                                    command.Parameters.AddWithValue("@UpdateTime", ToDbValue(corp.UpdateTime));
                                    command.Parameters.AddWithValue("@UpdateBy", ToDbValue(corp.UpdateBy));
                                    command.Parameters.AddWithValue("@IsDeleted", ToDbValue(corp.IsDeleted));
                                    command.Parameters.AddWithValue("@AuditStatus", ToDbValue(corp.AuditStatus));
                                    command.Parameters.AddWithValue("@ParentId", ToDbValue(corp.ParentId));
                                    command.Parameters.AddWithValue("@IsVirtual", ToDbValue(corp.IsVirtual));
                                    command.Parameters.AddWithValue("@HasSubCorp", ToDbValue(corp.HasSubCorp));
                                    command.Parameters.AddWithValue("@LogisticsType", ToDbValue(corp.LogisticsType));
                                    command.Parameters.AddWithValue("@MaterialTypeId", ToDbValue(corp.MaterialTypeId));
                                    command.Parameters.AddWithValue("@MaterialTypeName", ToDbValue(corp.MaterialTypeName));
                                    command.Parameters.AddWithValue("@Code", ToDbValue(corp.Code));
                                    command.Parameters.AddWithValue("@SimpleName", ToDbValue(corp.SimpleName));
                                    command.Parameters.AddWithValue("@LegalPersonName", ToDbValue(corp.LegalPersonName));
                                    command.Parameters.AddWithValue("@LegalPersonEndTime", ToDbValue(corp.LegalPersonEndTime));
                                    command.Parameters.AddWithValue("@Uscc", ToDbValue(corp.Uscc));
                                    command.Parameters.AddWithValue("@LicenseEndTime", ToDbValue(corp.LicenseEndTime));
                                    command.Parameters.AddWithValue("@LicenseRange", ToDbValue(corp.LicenseRange));
                                    command.Parameters.AddWithValue("@TransportAllowRange", ToDbValue(corp.TransportAllowRange));
                                    command.Parameters.AddWithValue("@TransportAllowEndTime", ToDbValue(corp.TransportAllowEndTime));
                                    command.Parameters.AddWithValue("@SecurityResponsibleEndTime", ToDbValue(corp.SecurityResponsibleEndTime));
                                    command.Parameters.AddWithValue("@SecurityManagerEndTime", ToDbValue(corp.SecurityManagerEndTime));
                                    command.Parameters.AddWithValue("@HandlerEndTime", ToDbValue(corp.HandlerEndTime));
                                    command.Parameters.AddWithValue("@Email", ToDbValue(corp.Email));
                                    command.Parameters.AddWithValue("@AuditTime", ToDbValue(corp.AuditTime));
                                    command.Parameters.AddWithValue("@Enable", ToDbValue(corp.Enable));
                                    command.Parameters.AddWithValue("@CorpCertTemplateGroupid", ToDbValue(corp.CorpCertTemplateGroupid));
                                    command.Parameters.AddWithValue("@CreatorId", ToDbValue(corp.CreatorId));
                                    command.Parameters.AddWithValue("@TruckCertTemplateGroupid", ToDbValue(corp.TruckCertTemplateGroupid));
                                    command.Parameters.AddWithValue("@DriverCertTemplateGroupid", ToDbValue(corp.DriverCertTemplateGroupid));
                                    command.Parameters.AddWithValue("@Driver2CertTemplateGroupid", ToDbValue(corp.Driver2CertTemplateGroupid));
                                    command.Parameters.AddWithValue("@CustomerType", ToDbValue(corp.CustomerType));
                                    command.Parameters.AddWithValue("@AuditBy", ToDbValue(corp.AuditBy));

                                    int affectedRows = command.ExecuteNonQuery();
                                    if (affectedRows > 0)
                                    {
                                        result.SuccessCount++;
                                    }
                                    else
                                    {
                                        result.FailedCount++;
                                    }
                                }
                            }
                            catch (Exception ex)
                            {
                                result.FailedCount++;
                                System.Diagnostics.Debug.WriteLine($"导入运输公司失败 {corp.Name}: {ex.Message}");

                            }
                        }
                        transaction.Commit();
                        result.IsSuccess = true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.IsSuccess = false;
                        result.ErrorMessage = $"数据库导入失败: {ex.Message}";
                    }
                }
            }

            return result;
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public int GetCount()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {   
                    connection.Open();
                    using (SqlCommand command = new SqlCommand($"SELECT COUNT(*) FROM {tableName}", connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch
            {
                return -1;
            }
        }
    }
}