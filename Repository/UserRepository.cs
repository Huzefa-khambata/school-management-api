using HSMS.API.BO;
using HSMS.API.Database;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class UserRepository
    {
        public IDatabaseManager manager;

        public UserRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET USER LIST
        public List<UserBO> GetUserList()
        {
            List<UserBO> list = new List<UserBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetUserList"))
                {
                    while (reader.Read())
                    {
                        UserBO user = new UserBO();

                        user.UserId = reader["userid"] == DBNull.Value ? string.Empty : reader["userid"].ToString();
                        user.EmployeeId = reader["employeeid"] == DBNull.Value ? string.Empty : reader["employeeid"].ToString();
                        user.Name = reader["name"] == DBNull.Value ? string.Empty : reader["name"].ToString();
                        user.Email = reader["email"] == DBNull.Value ? string.Empty : reader["email"].ToString();
                        user.RoleId = reader["roleid"] == DBNull.Value ? null : Convert.ToInt32(reader["roleid"]);
                        user.RoleName = reader["rolename"] == DBNull.Value ? string.Empty : reader["rolename"].ToString();
                        user.LastLogin = reader["lastlogin"] == DBNull.Value ? null : Convert.ToDateTime(reader["lastlogin"]);
                        user.Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString();
                        user.CreatedBy = reader["createdby"] == DBNull.Value ? null : reader["createdby"].ToString();
                        user.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        user.LmodBy = reader["lmodby"] == DBNull.Value ? null : reader["lmodby"].ToString(); user.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        user.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(user);
                    }
                }

                return list;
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

        // ADD USER
        public int AddUser(AddUserBO user)
        {
            try
            {
                int roleId = user.Role switch
                {
                    "Admin" => 1,
                    "Teacher" => 2,
                    "HOD" => 3,
                    "Student" => 4,
                    _ => throw new ArgumentException("Invalid role selected.")
                };

                manager.CreateParameters(6);

                manager.AddParameter("@UserId", user.UserId);
                manager.AddParameter("@Password", BCrypt.Net.BCrypt.HashPassword(user.Password));
                manager.AddParameter("@EmployeeId", user.EmployeeId);
                manager.AddParameter("@RoleId", roleId);
                manager.AddParameter("@CreatedBy", user.CreatedBy);
                manager.AddParameter("@LmodBy", user.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_AddUser"))
                {
                    if (reader.Read())
                    {
                        return reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }

                return 0;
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

        // UPDATE USER
        public int UpdateUser(UserBO user)
        {
            try
            {
                manager.CreateParameters(5);

                manager.AddParameter("@UserId", user.UserId);
                manager.AddParameter("@EmployeeId", user.EmployeeId);
                manager.AddParameter("@RoleId", user.RoleId);
                manager.AddParameter("@Status", user.Status);
                manager.AddParameter("@LModBy", user.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_UpdateUser"))
                {
                    if (reader.Read())
                    {
                        return reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }

                return 0;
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

        // SET PASSWORD - saves the login hash and an encrypted copy the Admin can view
        public void SetPassword(string? userId, string? password, string? lmodBy)
        {
            if (string.IsNullOrWhiteSpace(password)) return;

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "dbo.s_SetUserPassword",
                ("@UserId", userId),
                ("@Password", BCrypt.Net.BCrypt.HashPassword(password)),
                ("@PasswordView", PasswordVault.Encrypt(password)),
                ("@LmodBy", lmodBy));
        }

        // GET PASSWORD
        public string GetPassword(string userId)
        {
            try
            {
                manager.CreateParameters(1);
                manager.AddParameter("@UserId", userId);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetUserPasswordView"))
                {
                    if (reader.Read() && reader["passwordview"] != DBNull.Value)
                        return PasswordVault.Decrypt(reader["passwordview"].ToString()!);
                }

                return string.Empty;
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // DELETE USER
        public int DeleteUser(string userId, string  lmodBy)
        {
            try
            {
                manager.CreateParameters(2);

                manager.AddParameter("@UserId", userId);
                manager.AddParameter("@LModBy", lmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_DeleteUser"))
                {
                    if (reader.Read())
                    {
                        return reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }

                return 0;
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