
using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class ClassSectionRepository
    {
        public IDatabaseManager manager;

        public ClassSectionRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET CLASS SECTION LIST
        public List<ClassSectionBO> GetClassSectionList()
        {
            List<ClassSectionBO> list = new List<ClassSectionBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_ClassManagementlist"))
                {
                    while (reader.Read())
                    {
                        ClassSectionBO classSection = new ClassSectionBO();

                        classSection.ClassSectionId = reader["classsectionid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["classsectionid"]);
                        classSection.ClassCode = reader["classcode"] == DBNull.Value ? string.Empty : reader["classcode"].ToString();
                        classSection.ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString();
                        classSection.SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString();
                        classSection.Strength = reader["strength"] == DBNull.Value ? null : Convert.ToInt32(reader["strength"]);
                        classSection.ClassTeacher = reader["classteacher"] == DBNull.Value ? string.Empty : reader["classteacher"].ToString();
                        classSection.CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]);
                        classSection.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        classSection.LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]);
                        classSection.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        classSection.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(classSection);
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

        // EDIT CLASS SECTION
        public int EditClassSection(
            string oldClassName,
            string oldSectionName,
            ClassSectionBO classSection)
        {
            try
            {
                manager.CreateParameters(5);

                manager.AddParameter("@OldClassName", oldClassName);
                manager.AddParameter("@OldSectionName", oldSectionName);
                manager.AddParameter("@NewClassName", classSection.ClassName);
                manager.AddParameter("@NewSectionName", classSection.SectionName);
                manager.AddParameter("@LModBy", classSection.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_EditClassManagement"))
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

        // DELETE CLASS SECTION
        public int DeleteClassSection(
            string className,
            string sectionName,
            int? lmodBy)
        {
            try
            {
                manager.CreateParameters(3);

                manager.AddParameter("@ClassName", className);
                manager.AddParameter("@SectionName", sectionName);
                manager.AddParameter("@LModBy", lmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_DeleteClassManagement"))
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
