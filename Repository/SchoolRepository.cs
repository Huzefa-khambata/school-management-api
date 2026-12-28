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

        // GET SCHOOL - each school has its own database, so there is one record
        public SchoolBO GetSchool()
        {
            try
            {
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
    }
}
