using System.Data;
using HSMS.API.Database;
using HSMS.API.BO;

namespace HSMS.API.Repository
{
    public class NotificationRepository
    {
        private readonly IDatabaseManager _db;

        public NotificationRepository(IDatabaseManager db)
        {
            _db = db;
        }

        public int AddNotificationLog(NotificationBO data)
        {
            try
            {
                _db.CreateParameters(8);
                _db.AddParameter("@StudentId", data.StudentId);
                _db.AddParameter("@Channel", data.Channel);
                _db.AddParameter("@NotificationType", data.NotificationType);
                _db.AddParameter("@Recipient", data.Recipient);
                _db.AddParameter("@Status", data.Status);
                _db.AddParameter("@ProviderMessageId", data.ProviderMessageId);
                _db.AddParameter("@ErrorMessage", data.ErrorMessage);
                _db.AddParameter("@CreatedBy", data.CreatedBy);
                _db.OpenConnection();

                using (IDataReader reader = _db.ExecuteReader(CommandType.StoredProcedure, "dbo.s_AddNotificationLog"))
                {
                    if (reader.Read())
                        return reader["NotificationId"] == DBNull.Value ? 0 : Convert.ToInt32(reader["NotificationId"]);
                }
                return 0;
            }
            finally
            {
                _db.CloseConnection();
            }
        }

        public List<NotificationBO> GetNotificationLogList(int? studentId)
        {
            var list = new List<NotificationBO>();
            try
            {
                _db.CreateParameters(1);
                _db.AddParameter("@StudentId", studentId);
                _db.OpenConnection();

                using (IDataReader reader = _db.ExecuteReader(CommandType.StoredProcedure, "dbo.s_GetNotificationLogList"))
                {
                    while (reader.Read())
                    {
                        list.Add(new NotificationBO
                        {
                            NotificationId = Convert.ToInt32(reader["notificationid"]),
                            StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]),
                            Channel = reader["channel"].ToString(),
                            NotificationType = reader["notificationtype"].ToString(),
                            Recipient = reader["recipient"].ToString(),
                            Status = reader["status"].ToString(),
                            ProviderMessageId = reader["providermessageid"] == DBNull.Value ? null : reader["providermessageid"].ToString(),
                            ErrorMessage = reader["errormessage"] == DBNull.Value ? null : reader["errormessage"].ToString(),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : reader["createdby"].ToString(),
                            CreatedOn = Convert.ToDateTime(reader["createdon"])
                        });
                    }
                }
                return list;
            }
            finally
            {
                _db.CloseConnection();
            }
        }
    }
}