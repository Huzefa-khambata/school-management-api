using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class OnlinePaymentRepository
    {
        public IDatabaseManager manager;

        public OnlinePaymentRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // ADD ONLINE PAYMENT (started, not paid yet)
        public void AddOnlinePayment(string orderId, string admissionNumber, int amount)
        {
            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "dbo.s_AddOnlinePayment",
                ("@OrderId", orderId),
                ("@AdmissionNumber", admissionNumber),
                ("@Amount", amount));
        }

        // GET PENDING ONLINE PAYMENTS of one student
        public List<OnlinePaymentBO> GetPendingOnlinePayments(string admissionNumber)
        {
            List<OnlinePaymentBO> list = new List<OnlinePaymentBO>();

            try
            {
                manager.CreateParameters(1);
                manager.AddParameter("@AdmissionNumber", admissionNumber);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetPendingOnlinePayments"))
                {
                    while (reader.Read())
                    {
                        list.Add(new OnlinePaymentBO
                        {
                            OrderId = reader["orderid"].ToString(),
                            Amount = Convert.ToInt32(reader["amount"])
                        });
                    }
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

        // CONFIRM ONLINE PAYMENT - returns the amount recorded, 0 when it was recorded before
        public int ConfirmOnlinePayment(string orderId, string paymentId, string paymentMode, string items)
        {
            try
            {
                manager.CreateParameters(4);
                manager.AddParameter("@OrderId", orderId);
                manager.AddParameter("@PaymentId", paymentId);
                manager.AddParameter("@PaymentMode", paymentMode);
                manager.AddParameter("@Items", items);
                manager.OpenConnection();

                int recorded = 0;

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_ConfirmOnlinePayment"))
                {
                    // every fee paid sends its own result first; ours is the last one.
                    // Reading them all also makes sure that any error is seen
                    do
                    {
                        while (reader.Read())
                        {
                            if (reader.GetName(0) == "recordedamount") recorded = Convert.ToInt32(reader[0]);
                        }
                    }
                    while (reader.NextResult());
                }

                return recorded;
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
    }
}
