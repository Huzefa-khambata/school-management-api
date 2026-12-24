using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class ExaminationRepository
    {
        public IDatabaseManager manager;

        public ExaminationRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET EXAMINATION LIST
        public List<ExaminationBO> GetExaminationList()
        {
            List<ExaminationBO> list = new List<ExaminationBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_ExaminationList"))
                {
                    while (reader.Read())
                    {
                        ExaminationBO examination = new ExaminationBO();

                        examination.ExaminationId = reader["examinationid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["examinationid"]);
                        examination.ExamCode = reader["examcode"] == DBNull.Value ? string.Empty : reader["examcode"].ToString();
                        examination.ExamName = reader["examname"] == DBNull.Value ? string.Empty : reader["examname"].ToString();
                        examination.ExamType = reader["examtype"] == DBNull.Value ? string.Empty : reader["examtype"].ToString();
                        examination.ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString();
                        examination.StartDate = reader["startdate"] == DBNull.Value ? null : Convert.ToDateTime(reader["startdate"]);
                        examination.EndDate = reader["enddate"] == DBNull.Value ? null : Convert.ToDateTime(reader["enddate"]);
                        examination.MaxMarks = reader["maxmarks"] == DBNull.Value ? null : Convert.ToInt32(reader["maxmarks"]);
                        examination.Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString();
                        examination.CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]);
                        examination.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        examination.LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]);
                        examination.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        examination.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(examination);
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

        // ADD EXAMINATION (returns the new ExaminationId)
        public int AddExamination(ExaminationBO examination)
        {
            if (string.IsNullOrWhiteSpace(examination.ExamName))
                throw new ArgumentException("ExamName is required.");

            try
            {
                manager.CreateParameters(9);

                manager.AddParameter("@ExamCode", examination.ExamCode);
                manager.AddParameter("@ExamName", examination.ExamName);
                manager.AddParameter("@ExamType", examination.ExamType);
                manager.AddParameter("@ClassName", examination.ClassName);
                manager.AddParameter("@StartDate", examination.StartDate?.Date);
                manager.AddParameter("@EndDate", examination.EndDate?.Date);
                manager.AddParameter("@MaxMarks", examination.MaxMarks);
                manager.AddParameter("@Status", examination.Status);
                manager.AddParameter("@CreatedBy", examination.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_AddExamination"))
                {
                    if (reader.Read())
                    {
                        return reader["ExaminationId"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["ExaminationId"]);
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

        // EDIT EXAMINATION
        public int UpdateExamination(ExaminationBO examination)
        {
            if (examination.ExaminationId <= 0)
                throw new ArgumentException("A valid ExaminationId is required.");

            if (string.IsNullOrWhiteSpace(examination.ExamName))
                throw new ArgumentException("ExamName is required.");

            try
            {
                manager.CreateParameters(10);

                manager.AddParameter("@ExaminationId", examination.ExaminationId);
                manager.AddParameter("@ExamCode", examination.ExamCode);
                manager.AddParameter("@ExamName", examination.ExamName);
                manager.AddParameter("@ExamType", examination.ExamType);
                manager.AddParameter("@ClassName", examination.ClassName);
                manager.AddParameter("@StartDate", examination.StartDate?.Date);
                manager.AddParameter("@EndDate", examination.EndDate?.Date);
                manager.AddParameter("@MaxMarks", examination.MaxMarks);
                manager.AddParameter("@Status", examination.Status);
                manager.AddParameter("@LmodBy", examination.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_EditExamination"))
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

        // DELETE EXAMINATION
        public int DeleteExamination(int examinationId, int? lmodBy)
        {
            if (examinationId <= 0)
                throw new ArgumentException("A valid ExaminationId is required.");

            try
            {
                manager.CreateParameters(2);

                manager.AddParameter("@ExaminationId", examinationId);
                manager.AddParameter("@LmodBy", lmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_DeleteExamination"))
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