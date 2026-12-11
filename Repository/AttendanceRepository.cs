using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class AttendanceRepository
    {
        public IDatabaseManager manager;

        public AttendanceRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET ATTENDANCE LIST
        public List<AttendanceBO> GetAttendanceList()
        {
            List<AttendanceBO> list = new List<AttendanceBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                                    CommandType.StoredProcedure,
                                    "s_AttendanceList"))
                {
                    while (reader.Read())
                    {
                        AttendanceBO attendance = new AttendanceBO();

                        attendance.AttendanceId = reader["attendanceid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["attendanceid"]);
                        attendance.StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]);
                        attendance.AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString();
                        attendance.ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString();
                        attendance.SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString();
                        attendance.AttendanceDate = reader["attendancedate"] == DBNull.Value ? null : Convert.ToDateTime(reader["attendancedate"]);
                        attendance.AttendanceStatus = reader["attendancestatus"] == DBNull.Value ? string.Empty : reader["attendancestatus"].ToString();
                        attendance.Remarks = reader["remarks"] == DBNull.Value ? string.Empty : reader["remarks"].ToString();
                        attendance.TeacherId = reader["teacherid"] == DBNull.Value ? null : Convert.ToInt32(reader["teacherid"]);
                        attendance.TeacherName = reader["teachername"] == DBNull.Value ? string.Empty : reader["teachername"].ToString();
                        attendance.CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]);
                        attendance.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        attendance.LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]);
                        attendance.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        attendance.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(attendance);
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

        // ADD ATTENDANCE
        public int AddAttendance(AttendanceBO attendance)
        {
            try
            {
                if (!attendance.StudentId.HasValue || attendance.StudentId.Value <= 0)
                    throw new ArgumentException("A valid StudentId is required.");

                if (!attendance.AttendanceDate.HasValue)
                    throw new ArgumentException("AttendanceDate is required.");

                if (string.IsNullOrWhiteSpace(attendance.AttendanceStatus))
                    throw new ArgumentException("AttendanceStatus is required.");

                manager.CreateParameters(6);

                manager.AddParameter("@StudentId", attendance.StudentId);
                manager.AddParameter("@AttendanceDate", attendance.AttendanceDate?.Date);
                manager.AddParameter("@AttendanceStatus", attendance.AttendanceStatus);
                manager.AddParameter("@Remarks", attendance.Remarks);
                manager.AddParameter("@TeacherId", attendance.TeacherId);
                manager.AddParameter("@CreatedBy", attendance.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                                    CommandType.StoredProcedure,
                                    "s_AddAttendance"))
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

        // UPDATE ATTENDANCE
        public void UpdateAttendance(AttendanceBO attendance)
        {
            try
            {
                if (attendance.AttendanceId <= 0)
                    throw new ArgumentException("A valid AttendanceId is required.");

                if (!attendance.StudentId.HasValue || attendance.StudentId.Value <= 0)
                    throw new ArgumentException("A valid StudentId is required.");

                if (!attendance.AttendanceDate.HasValue)
                    throw new ArgumentException("AttendanceDate is required.");

                if (string.IsNullOrWhiteSpace(attendance.AttendanceStatus))
                    throw new ArgumentException("AttendanceStatus is required.");

                manager.CreateParameters(7);

                manager.AddParameter("@AttendanceId", attendance.AttendanceId);
                manager.AddParameter("@StudentId", attendance.StudentId);
                manager.AddParameter("@AttendanceDate", attendance.AttendanceDate?.Date);
                manager.AddParameter("@AttendanceStatus", attendance.AttendanceStatus);
                manager.AddParameter("@Remarks", attendance.Remarks);
                manager.AddParameter("@TeacherId", attendance.TeacherId);
                manager.AddParameter("@LmodBy", attendance.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                                    CommandType.StoredProcedure,
                                    "s_UpdateAttendance"))
                {
                    if (reader.Read())
                    {
                        int rowsAffected = reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }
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

        // DELETE ATTENDANCE
        public void DeleteAttendance(int attendanceId, int? lmodBy)
        {
            try
            {
                if (attendanceId <= 0)
                    throw new ArgumentException("A valid AttendanceId is required.");

                manager.CreateParameters(2);

                manager.AddParameter("@AttendanceId", attendanceId);
                manager.AddParameter("@LmodBy", lmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                                    CommandType.StoredProcedure,
                                    "s_DeleteAttendance"))
                {
                    if (reader.Read())
                    {
                        int rowsAffected = reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }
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