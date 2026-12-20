using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.Json;

namespace HSMS.API.Repository
{
    public class MarksRepository
    {
        public IDatabaseManager manager;

        public MarksRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET MARKS LIST
        public List<MarksBO> GetMarksList(string? examCode, string? subject)
        {
            List<MarksBO> list = new List<MarksBO>();

            try
            {
                manager.CreateParameters(2);

                manager.AddParameter("@ExamCode", examCode);
                manager.AddParameter("@Subject", subject);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetMarksList"))
                {
                    while (reader.Read())
                    {
                        MarksBO marks = new MarksBO();

                        marks.MarksId = reader["marksid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["marksid"]);
                        marks.StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]);
                        marks.AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString();
                        marks.StudentName = reader["studentname"] == DBNull.Value ? string.Empty : reader["studentname"].ToString();
                        marks.ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString();
                        marks.SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString();
                        marks.ExamCode = reader["examcode"] == DBNull.Value ? string.Empty : reader["examcode"].ToString();
                        marks.Subject = reader["subject"] == DBNull.Value ? string.Empty : reader["subject"].ToString();
                        marks.MarksObtained = reader["marksobtained"] == DBNull.Value ? null : Convert.ToDecimal(reader["marksobtained"]);
                        marks.MaxMarks = reader["maxmarks"] == DBNull.Value ? null : Convert.ToInt32(reader["maxmarks"]);
                        marks.TeacherId = reader["teacherid"] == DBNull.Value ? null : Convert.ToInt32(reader["teacherid"]);
                        marks.CreatedBy = reader["createdby"] == DBNull.Value ? string.Empty : reader["createdby"].ToString();
                        marks.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        marks.LmodBy = reader["lmodby"] == DBNull.Value ? string.Empty : reader["lmodby"].ToString();
                        marks.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        marks.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(marks);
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

        // ADD MARKS (saves marks for a whole class; saving again updates)
        public int AddMarks(MarksBO marks)
        {
            try
            {
                if (marks.Marks == null || marks.Marks.Count == 0)
                    throw new ArgumentException("No marks to save.");

                // The stored procedure reads this JSON: [{"studentId":1,"marksObtained":42}, ...]
                string marksJson = JsonSerializer.Serialize(
                    marks.Marks.Select(m => new
                    {
                        studentId = m.StudentId,
                        marksObtained = m.MarksObtained
                    }));

                manager.CreateParameters(5);

                manager.AddParameter("@ExamCode", marks.ExamCode);
                manager.AddParameter("@Subject", marks.Subject);
                manager.AddParameter("@MarksJson", marksJson);
                manager.AddParameter("@TeacherId", marks.TeacherId);
                manager.AddParameter("@CreatedBy", marks.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_AddMarks"))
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

        // EDIT MARKS
        public int EditMarks(MarksBO marks)
        {
            try
            {
                manager.CreateParameters(3);

                manager.AddParameter("@MarksId", marks.MarksId);
                manager.AddParameter("@MarksObtained", marks.MarksObtained);
                manager.AddParameter("@LmodBy", marks.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_EditMarks"))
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

        // DELETE MARKS
        public int DeleteMarks(int marksId, string LoginID)
        {
            try
            {
                manager.CreateParameters(2);

                manager.AddParameter("@MarksId", marksId);
                manager.AddParameter("@LmodBy", LoginID);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_DeleteMarks"))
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