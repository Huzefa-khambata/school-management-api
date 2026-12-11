
using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Data;

namespace HSMS.API.Repository
{
    public class AuthRepository
    {
        public IDatabaseManager manager;

        public AuthRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET USER DETAILS FOR LOGIN
        public AuthUserBO? GetUserForLogin(string userId)
        {
            try
            {
                AuthUserBO? user = null;

                manager.CreateParameters(1);
                manager.AddParameter("@UserId", userId);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_VerifyUser"))
                {
                    if (reader.Read())
                    {
                        user = new AuthUserBO();

                        user.UserId = reader["userid"] == DBNull.Value ? string.Empty : reader["userid"].ToString();
                        user.PasswordHash = reader["password"] == DBNull.Value ? string.Empty : reader["password"].ToString();
                        user.EmployeeId = reader["employeeid"] == DBNull.Value ? string.Empty : reader["employeeid"].ToString();
                        user.RoleId = reader["roleid"] == DBNull.Value ? null : Convert.ToInt32(reader["roleid"]);
                        user.RoleName = reader["rolename"] == DBNull.Value ? string.Empty : reader["rolename"].ToString();
                        user.Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString();
                        user.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);
                    }
                }

                return user;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}",
                    exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // GET USER ROLE
        public AuthUserBO? GetUserRole(string userId)
        {
            try
            {
                AuthUserBO? user = null;

                manager.CreateParameters(1);
                manager.AddParameter("@UserId", userId);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetUserRole"))
                {
                    if (reader.Read())
                    {
                        user = new AuthUserBO();

                        user.UserId = reader["userid"] == DBNull.Value ? string.Empty : reader["userid"].ToString();
                        user.RoleId = reader["roleid"] == DBNull.Value ? null : Convert.ToInt32(reader["roleid"]);
                        user.RoleName = reader["rolename"] == DBNull.Value ? string.Empty : reader["rolename"].ToString();
                    }
                }

                return user;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}",
                    exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // UPDATE LAST LOGIN
        public int UpdateLastLogin(string userId)
        {
            try
            {
                manager.CreateParameters(1);
                manager.AddParameter("@UserId", userId);
                manager.OpenConnection();

                return manager.ExecuteNonQuery(
                    CommandType.StoredProcedure,
                    "dbo.s_UpdateLastLogin");
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}",
                    exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }
    }
}
