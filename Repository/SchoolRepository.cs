using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Data;

namespace HSMS.API.Repository
{
    public class SchoolRepository
    {
        public IDatabaseManager manager;

        public SchoolRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // FOR EMAILS - a receipt without the school's address is better than no receipt
        public SchoolBO GetSchoolOrEmpty()
        {
            try
            {
                return GetSchool();
            }
            catch (ApplicationException exception)
            {
                Console.WriteLine($"School details are missing on the receipt: {exception.Message}");
                return new SchoolBO();
            }
        }

        // GET SCHOOL - each school has its own database, so there is one record
        public SchoolBO GetSchool()
        {
            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "dbo.s_GetSchool"))
                {
                    if (!reader.Read()) return new SchoolBO();

                    return new SchoolBO
                    {
                        SchoolName = reader["schoolname"].ToString(),
                        AffiliationCode = reader["affiliationcode"].ToString(),
                        ContactEmail = reader["contactemail"].ToString(),
                        Phone = reader["phone"].ToString(),
                        Address = reader["address"].ToString(),
                        City = reader["city"].ToString(),
                        State = reader["state"].ToString(),
                        PinCode = reader["pincode"].ToString(),
                        LogoUrl = reader["logourl"].ToString()
                    };
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}", exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // UPDATE SCHOOL
        public void UpdateSchool(SchoolBO school, string? loginID)
        {
            ProcedureHelper.ExecuteCommand(
                manager, this.GetType().Name, "dbo.s_UpdateSchool",
                ("@SchoolName", school.SchoolName?.Trim()),
                ("@AffiliationCode", school.AffiliationCode?.Trim()),
                ("@ContactEmail", school.ContactEmail?.Trim()),
                ("@Phone", school.Phone?.Trim()),
                ("@Address", school.Address?.Trim()),
                ("@City", school.City?.Trim()),
                ("@State", school.State?.Trim()),
                ("@PinCode", school.PinCode?.Trim()),
                ("@LogoUrl", string.IsNullOrWhiteSpace(school.LogoUrl) ? null : school.LogoUrl),
                ("@LmodBy", loginID));
        }
    }
}
