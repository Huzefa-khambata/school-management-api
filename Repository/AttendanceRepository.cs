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

        public List<AttendanceBO> GetAttendanceList()
        {
            List<AttendanceBO> list = new List<AttendanceBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "s_AttendanceList"))
                {
                    while (reader.Read())
                    {
                        AttendanceBO attendance = new AttendanceBO
                        {
                            AttendanceId = reader["attendanceid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["attendanceid"]),
                            StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]),
                            AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString(),
                            ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString(),
                            SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString(),
                            AttendanceDate = reader["attendancedate"] == DBNull.Value ? null : Convert.ToDateTime(reader["attendancedate"]),
                            AttendanceStatus = reader["attendancestatus"] == DBNull.Value ? string.Empty : reader["attendancestatus"].ToString(),
                            Remarks = reader["remarks"] == DBNull.Value ? string.Empty : reader["remarks"].ToString(),
                            TeacherId = reader["teacherid"] == DBNull.Value ? null : Convert.ToInt32(reader["teacherid"]),
                            TeacherName = reader["teachername"] == DBNull.Value ? string.Empty : reader["teachername"].ToString(),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(attendance);
                    }
                }

                return list;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception in {this.GetType().Name} - {exception.Message}",
                    exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // =========================================================
        // ATTENDANCE - ADD / EDIT / DELETE
        // =========================================================

        public int AddAttendance(AttendanceBO attendance)
        {
            if (!attendance.StudentId.HasValue || attendance.StudentId.Value <= 0)
                throw new ArgumentException("A valid StudentId is required.");

            if (!attendance.AttendanceDate.HasValue)
                throw new ArgumentException("AttendanceDate is required.");

            if (string.IsNullOrWhiteSpace(attendance.AttendanceStatus))
                throw new ArgumentException("AttendanceStatus is required.");

            return ProcedureHelper.ExecuteInsert(
                manager,
                GetType().Name,
                "s_AddAttendance",
                ("@StudentId", attendance.StudentId),
                ("@AttendanceDate", attendance.AttendanceDate?.Date),
                ("@AttendanceStatus", attendance.AttendanceStatus),
                ("@Remarks", attendance.Remarks),
                ("@TeacherId", attendance.TeacherId),
                ("@CreatedBy", attendance.CreatedBy));
        }

        public void UpdateAttendance(AttendanceBO attendance)
        {
            if (attendance.AttendanceId <= 0)
                throw new ArgumentException("A valid AttendanceId is required.");

            if (!attendance.StudentId.HasValue || attendance.StudentId.Value <= 0)
                throw new ArgumentException("A valid StudentId is required.");

            if (!attendance.AttendanceDate.HasValue)
                throw new ArgumentException("AttendanceDate is required.");

            if (string.IsNullOrWhiteSpace(attendance.AttendanceStatus))
                throw new ArgumentException("AttendanceStatus is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_UpdateAttendance",
                ("@AttendanceId", attendance.AttendanceId),
                ("@StudentId", attendance.StudentId),
                ("@AttendanceDate", attendance.AttendanceDate?.Date),
                ("@AttendanceStatus", attendance.AttendanceStatus),
                ("@Remarks", attendance.Remarks),
                ("@TeacherId", attendance.TeacherId),
                ("@LmodBy", attendance.LmodBy));
        }

        public void DeleteAttendance(int attendanceId, int? lmodBy)
        {
            if (attendanceId <= 0)
                throw new ArgumentException("A valid AttendanceId is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_DeleteAttendance",
                ("@AttendanceId", attendanceId),
                ("@LmodBy", lmodBy));
        }
    }
}