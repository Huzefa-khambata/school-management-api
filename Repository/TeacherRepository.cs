
using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class TeacherRepository
    {
        public IDatabaseManager manager;

        public TeacherRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET TEACHER LIST
        public List<TeacherBO> GetTeacherList()
        {
            List<TeacherBO> list = new List<TeacherBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetTeacherList"))
                {
                    while (reader.Read())
                    {
                        TeacherBO teacher = new TeacherBO();

                        teacher.TeacherId = reader["teacherid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["teacherid"]);
                        teacher.UserId = reader["userid"] == DBNull.Value ? string.Empty : reader["userid"].ToString();
                        teacher.TeacherName = reader["teachername"] == DBNull.Value ? string.Empty : reader["teachername"].ToString();
                        teacher.Mobile = reader["mobile"] == DBNull.Value ? string.Empty : reader["mobile"].ToString();
                        teacher.Email = reader["email"] == DBNull.Value ? string.Empty : reader["email"].ToString();
                        teacher.EmployeeId = reader["employeeid"] == DBNull.Value ? string.Empty : reader["employeeid"].ToString();
                        teacher.Qualification = reader["qualification"] == DBNull.Value ? string.Empty : reader["qualification"].ToString();
                        teacher.Department = reader["department"] == DBNull.Value ? string.Empty : reader["department"].ToString();
                        teacher.Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString();
                        teacher.Subject = reader["subject"] == DBNull.Value ? string.Empty : reader["subject"].ToString();
                        teacher.AssignedClasses = reader["assignedclasses"] == DBNull.Value ? string.Empty : reader["assignedclasses"].ToString();
                        teacher.Experience = reader["experience"] == DBNull.Value ? string.Empty : reader["experience"].ToString();
                        teacher.CreatedBy = reader["createdby"] == DBNull.Value ? string.Empty : reader["createdby"].ToString();
                        teacher.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        teacher.LmodBy = reader["lmodby"] == DBNull.Value ? string.Empty : reader["lmodby"].ToString();
                        teacher.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        teacher.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(teacher);
                    }
                }

                return list;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}");
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // ADD TEACHER
        public int AddTeacher(TeacherBO teacher)
        {
            try
            {
                manager.CreateParameters(13);

                manager.AddParameter("@userid", teacher.UserId);
                manager.AddParameter("@password",
                    string.IsNullOrWhiteSpace(teacher.Password)
                        ? null
                        : BCrypt.Net.BCrypt.HashPassword(teacher.Password));
                manager.AddParameter("@teachername", teacher.TeacherName);
                manager.AddParameter("@mobile", teacher.Mobile);
                manager.AddParameter("@email", teacher.Email);
                manager.AddParameter("@employeeid", teacher.EmployeeId);
                manager.AddParameter("@qualification", teacher.Qualification);
                manager.AddParameter("@department", teacher.Department);
                manager.AddParameter("@status", teacher.Status);
                manager.AddParameter("@subject", teacher.Subject);
                manager.AddParameter("@assignedclasses", teacher.AssignedClasses);
                manager.AddParameter("@experience", teacher.Experience);
                manager.AddParameter("@createdby", teacher.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_AddTeacher"))
                {
                    if (reader.Read())
                    {
                        return reader["teacherid"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["teacherid"]);
                    }
                }

                return 0;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}");
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // EDIT TEACHER
        public int EditTeacher(TeacherBO teacher)
        {
            try
            {
                manager.CreateParameters(14);

                manager.AddParameter("@teacherid", teacher.TeacherId);
                manager.AddParameter("@userid", teacher.UserId);
                manager.AddParameter("@password",
                    string.IsNullOrWhiteSpace(teacher.Password)
                        ? null
                        : BCrypt.Net.BCrypt.HashPassword(teacher.Password));
                manager.AddParameter("@teachername", teacher.TeacherName);
                manager.AddParameter("@mobile", teacher.Mobile);
                manager.AddParameter("@email", teacher.Email);
                manager.AddParameter("@employeeid", teacher.EmployeeId);
                manager.AddParameter("@qualification", teacher.Qualification);
                manager.AddParameter("@department", teacher.Department);
                manager.AddParameter("@status", teacher.Status);
                manager.AddParameter("@subject", teacher.Subject);
                manager.AddParameter("@assignedclasses", teacher.AssignedClasses);
                manager.AddParameter("@experience", teacher.Experience);
                manager.AddParameter("@lmodby", teacher.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_EditTeacher"))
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
                    $"Exception while {this.GetType().Name} - {exception.Message}");
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // DELETE TEACHER
        public int DeleteTeacher(int teacherId, string LoginID)
        {
            try
            {
                manager.CreateParameters(2);

                manager.AddParameter("@teacherid", teacherId);
                manager.AddParameter("@LmodBy", LoginID);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_DeleteTeacher"))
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
                    $"Exception while {this.GetType().Name} - {exception.Message}");
            }
            finally
            {
                manager.CloseConnection();
            }
        }
    }
}
