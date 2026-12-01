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

        public List<ClassSectionBO> GetClassSectionList()
        {
            List<ClassSectionBO> list = new List<ClassSectionBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "s_class_section_list"))
                {
                    while (reader.Read())
                    {
                        ClassSectionBO classSection = new ClassSectionBO
                        {
                            ClassSectionId = reader["classsectionid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["classsectionid"]),
                            ClassCode = reader["classcode"] == DBNull.Value ? string.Empty : reader["classcode"].ToString(),
                            ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString(),
                            SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString(),
                            Strength = reader["strength"] == DBNull.Value ? null : Convert.ToInt32(reader["strength"]),
                            ClassTeacher = reader["classteacher"] == DBNull.Value ? string.Empty : reader["classteacher"].ToString(),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(classSection);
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
        // CLASS - ADD / EDIT / DELETE
        // =========================================================

        public int AddClassSection(ClassSectionBO classSection)
        {
            if (string.IsNullOrWhiteSpace(classSection.ClassName))
                throw new ArgumentException("ClassName is required.");

            if (string.IsNullOrWhiteSpace(classSection.SectionName))
                throw new ArgumentException("SectionName is required.");

            return ProcedureHelper.ExecuteInsert(
                manager,
                GetType().Name,
                "s_AddClassSection",
                ("@ClassCode", classSection.ClassCode),
                ("@ClassName", classSection.ClassName),
                ("@SectionName", classSection.SectionName),
                ("@Strength", classSection.Strength),
                ("@ClassTeacher", classSection.ClassTeacher),
                ("@CreatedBy", classSection.CreatedBy));
        }

        public void UpdateClassSection(ClassSectionBO classSection)
        {
            if (classSection.ClassSectionId <= 0)
                throw new ArgumentException("A valid ClassSectionId is required.");

            if (string.IsNullOrWhiteSpace(classSection.ClassName))
                throw new ArgumentException("ClassName is required.");

            if (string.IsNullOrWhiteSpace(classSection.SectionName))
                throw new ArgumentException("SectionName is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_UpdateClassSection",
                ("@ClassSectionId", classSection.ClassSectionId),
                ("@ClassCode", classSection.ClassCode),
                ("@ClassName", classSection.ClassName),
                ("@SectionName", classSection.SectionName),
                ("@Strength", classSection.Strength),
                ("@ClassTeacher", classSection.ClassTeacher),
                ("@LmodBy", classSection.LmodBy));
        }

        public void DeleteClassSection(int classSectionId, int? lmodBy)
        {
            if (classSectionId <= 0)
                throw new ArgumentException("A valid ClassSectionId is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_DeleteClassSection",
                ("@ClassSectionId", classSectionId),
                ("@LmodBy", lmodBy));
        }
    }
}