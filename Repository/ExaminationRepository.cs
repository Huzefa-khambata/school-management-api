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

        public List<ExaminationBO> GetExaminationList()
        {
            List<ExaminationBO> list = new List<ExaminationBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "dbo.s_ExaminationList"))
                {
                    while (reader.Read())
                    {
                        ExaminationBO examination = new ExaminationBO
                        {
                            ExaminationId = reader["examinationid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["examinationid"]),
                            ExamCode = reader["examcode"] == DBNull.Value ? string.Empty : reader["examcode"].ToString(),
                            ExamName = reader["examname"] == DBNull.Value ? string.Empty : reader["examname"].ToString(),
                            ExamType = reader["examtype"] == DBNull.Value ? string.Empty : reader["examtype"].ToString(),
                            ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString(),
                            StartDate = reader["startdate"] == DBNull.Value ? null : Convert.ToDateTime(reader["startdate"]),
                            EndDate = reader["enddate"] == DBNull.Value ? null : Convert.ToDateTime(reader["enddate"]),
                            MaxMarks = reader["maxmarks"] == DBNull.Value ? null : Convert.ToInt32(reader["maxmarks"]),
                            Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString(),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(examination);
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
        // EXAMINATION - ADD / EDIT / DELETE
        // =========================================================

        public int AddExamination(ExaminationBO examination)
        {
            if (string.IsNullOrWhiteSpace(examination.ExamName))
                throw new ArgumentException("ExamName is required.");

            return ProcedureHelper.ExecuteInsert(
                manager,
                GetType().Name,
                "s_AddExamination",
                ("@ExamCode", examination.ExamCode),
                ("@ExamName", examination.ExamName),
                ("@ExamType", examination.ExamType),
                ("@ClassName", examination.ClassName),
                ("@StartDate", examination.StartDate?.Date),
                ("@EndDate", examination.EndDate?.Date),
                ("@MaxMarks", examination.MaxMarks),
                ("@Status", examination.Status),
                ("@CreatedBy", examination.CreatedBy));
        }

        public void UpdateExamination(ExaminationBO examination)
        {
            if (examination.ExaminationId <= 0)
                throw new ArgumentException("A valid ExaminationId is required.");

            if (string.IsNullOrWhiteSpace(examination.ExamName))
                throw new ArgumentException("ExamName is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_UpdateExamination",
                ("@ExaminationId", examination.ExaminationId),
                ("@ExamCode", examination.ExamCode),
                ("@ExamName", examination.ExamName),
                ("@ExamType", examination.ExamType),
                ("@ClassName", examination.ClassName),
                ("@StartDate", examination.StartDate?.Date),
                ("@EndDate", examination.EndDate?.Date),
                ("@MaxMarks", examination.MaxMarks),
                ("@Status", examination.Status),
                ("@LmodBy", examination.LmodBy));
        }

        public void DeleteExamination(int examinationId, int? lmodBy)
        {
            if (examinationId <= 0)
                throw new ArgumentException("A valid ExaminationId is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_DeleteExamination",
                ("@ExaminationId", examinationId),
                ("@LmodBy", lmodBy));
        }
    }
}