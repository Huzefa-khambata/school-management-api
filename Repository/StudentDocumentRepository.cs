using HSMS.API.BO;
using HSMS.API.Database;
using System.Data;

namespace HSMS.API.Repository
{
    // The files are kept in the school's own database, so a database backup holds them too
    public class StudentDocumentRepository
    {
        public IDatabaseManager manager;

        public StudentDocumentRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET DOCUMENT LIST - without the files themselves
        public List<StudentDocumentBO> GetDocumentList(int studentId)
        {
            try
            {
                List<StudentDocumentBO> list = new List<StudentDocumentBO>();

                manager.CreateParameters(1);
                manager.AddParameter("@StudentId", studentId);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "dbo.s_GetStudentDocumentList"))
                {
                    while (reader.Read()) list.Add(ReadDocument(reader));
                }

                return list;
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}", exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // GET DOCUMENT - one file, to open it
        public StudentDocumentBO? GetDocument(int documentId)
        {
            try
            {
                manager.CreateParameters(1);
                manager.AddParameter("@DocumentId", documentId);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "dbo.s_GetStudentDocument"))
                {
                    if (!reader.Read()) return null;

                    StudentDocumentBO document = ReadDocument(reader);
                    document.FileData = (byte[])reader["filedata"];
                    return document;
                }
            }
            catch (Exception exception)
            {
                throw new ApplicationException(
                    $"Exception while {this.GetType().Name} - {exception.Message}", exception);
            }
            finally
            {
                manager.CloseConnection();
            }
        }

        // ADD DOCUMENT
        public int AddDocument(StudentDocumentBO document)
        {
            return ProcedureHelper.ExecuteInsert(
                manager, this.GetType().Name, "dbo.s_AddStudentDocument",
                ("@StudentId", document.StudentId),
                ("@DocumentName", document.DocumentName),
                ("@FileName", document.FileName),
                ("@ContentType", document.ContentType),
                ("@FileSize", document.FileSize),
                ("@FileData", document.FileData),
                ("@CreatedBy", document.CreatedBy));
        }

        // DELETE DOCUMENT - the file is really removed
        public void DeleteDocument(int documentId)
        {
            ProcedureHelper.ExecuteCommand(
                manager, this.GetType().Name, "dbo.s_DeleteStudentDocument",
                ("@DocumentId", documentId));
        }

        private static StudentDocumentBO ReadDocument(IDataReader reader) => new StudentDocumentBO
        {
            DocumentId = Convert.ToInt32(reader["documentid"]),
            StudentId = Convert.ToInt32(reader["studentid"]),
            DocumentName = reader["documentname"].ToString(),
            FileName = reader["filename"].ToString(),
            ContentType = reader["contenttype"].ToString(),
            FileSize = Convert.ToInt32(reader["filesize"]),
            CreatedBy = reader["createdby"].ToString(),
            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"])
        };
    }
}
