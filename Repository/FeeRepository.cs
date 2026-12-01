using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class FeeRepository
    {
        public IDatabaseManager manager;

        public FeeRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // =========================================================
        // FEE STRUCTURE
        // =========================================================

        public List<FeeStructureBO> GetFeeStructureList()
        {
            List<FeeStructureBO> list = new List<FeeStructureBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_GetFeeStructureList"))
                {
                    while (reader.Read())
                    {
                        FeeStructureBO fee = new FeeStructureBO
                        {
                            FeeStructureId = reader["feestructureid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["feestructureid"]),
                            AcademicYear = reader["academicyear"] == DBNull.Value ? string.Empty : reader["academicyear"].ToString(),
                            ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString(),
                            SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString(),
                            FeeHead = reader["feehead"] == DBNull.Value ? string.Empty : reader["feehead"].ToString(),
                            Amount = reader["amount"] == DBNull.Value ? null : Convert.ToInt32(reader["amount"]),
                            DueDate = reader["duedate"] == DBNull.Value ? null : Convert.ToDateTime(reader["duedate"]),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(fee);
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
        // FEE
        // =========================================================

        public List<FeeBO> GetFeeList()
        {
            List<FeeBO> list = new List<FeeBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_GetFeeList"))
                {
                    while (reader.Read())
                    {
                        FeeBO fee = new FeeBO
                        {
                            FeeId = reader["feeid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["feeid"]),
                            StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]),
                            AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString(),
                            StudentName = reader["studentname"] == DBNull.Value ? string.Empty : reader["studentname"].ToString(),
                            ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString(),
                            SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString(),
                            TotalFee = reader["totalfee"] == DBNull.Value ? null : Convert.ToInt32(reader["totalfee"]),
                            Paid = reader["paid"] == DBNull.Value ? null : Convert.ToInt32(reader["paid"]),
                            LateFee = reader["latefee"] == DBNull.Value ? null : Convert.ToInt32(reader["latefee"]),
                            Balance = reader["balance"] == DBNull.Value ? null : Convert.ToInt32(reader["balance"]),
                            DueDate = reader["duedate"] == DBNull.Value ? null : Convert.ToDateTime(reader["duedate"]),
                            Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString(),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(fee);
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
        // FEE PAYMENT
        // =========================================================

        public List<FeePaymentBO> GetFeePaymentList()
        {
            List<FeePaymentBO> list = new List<FeePaymentBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_GetFeePaymentList"))
                {
                    while (reader.Read())
                    {
                        FeePaymentBO payment = new FeePaymentBO
                        {
                            FeePaymentId = reader["feepaymentid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["feepaymentid"]),
                            FeeId = reader["feeid"] == DBNull.Value ? null : Convert.ToInt32(reader["feeid"]),
                            StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]),
                            AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString(),
                            StudentName = reader["studentname"] == DBNull.Value ? string.Empty : reader["studentname"].ToString(),
                            FeeHead = reader["feehead"] == DBNull.Value ? string.Empty : reader["feehead"].ToString(),
                            Amount = reader["amount"] == DBNull.Value ? null : Convert.ToInt32(reader["amount"]),
                            PaymentDate = reader["paymentdate"] == DBNull.Value ? null : Convert.ToDateTime(reader["paymentdate"]),
                            PaymentMode = reader["paymentmode"] == DBNull.Value ? string.Empty : reader["paymentmode"].ToString(),
                            TransactionNumber = reader["transactionnumber"] == DBNull.Value ? string.Empty : reader["transactionnumber"].ToString(),
                            Remarks = reader["remarks"] == DBNull.Value ? string.Empty : reader["remarks"].ToString(),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(payment);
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


        public int AddFeePayment(FeePaymentBO payment)
        {
            if (!payment.FeeId.HasValue || payment.FeeId.Value <= 0)
                throw new ArgumentException("A valid FeeId is required.");

            if (!payment.StudentId.HasValue || payment.StudentId.Value <= 0)
                throw new ArgumentException("A valid StudentId is required.");

            if (!payment.Amount.HasValue || payment.Amount.Value <= 0)
                throw new ArgumentException("Payment amount must be greater than zero.");

            if (!payment.PaymentDate.HasValue)
                throw new ArgumentException("PaymentDate is required.");

            if (string.IsNullOrWhiteSpace(payment.PaymentMode))
                throw new ArgumentException("PaymentMode is required.");

            try
            {
                manager.CreateParameters(11);

                manager.AddParameter("@FeeId", payment.FeeId);
                manager.AddParameter("@StudentId", payment.StudentId);
                manager.AddParameter("@AdmissionNumber", payment.AdmissionNumber);
                manager.AddParameter("@StudentName", payment.StudentName);
                manager.AddParameter("@FeeHead", payment.FeeHead);
                manager.AddParameter("@Amount", payment.Amount);
                manager.AddParameter("@PaymentDate", payment.PaymentDate.Value.Date);
                manager.AddParameter("@PaymentMode", payment.PaymentMode);
                manager.AddParameter("@TransactionNumber", payment.TransactionNumber);
                manager.AddParameter("@Remarks", payment.Remarks);
                manager.AddParameter("@CreatedBy", payment.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_AddFeePayment"))
                {
                    if (reader.Read())
                    {
                        return reader["FeePaymentId"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["FeePaymentId"]);
                    }
                }

                throw new ApplicationException("Payment was not saved or the stored procedure did not return FeePaymentId.");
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
        // FEE RECEIPT
        // =========================================================

        public List<FeeReceiptBO> GetFeeReceiptList()
        {
            List<FeeReceiptBO> list = new List<FeeReceiptBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_GetFeeReceiptList"))
                {
                    while (reader.Read())
                    {
                        FeeReceiptBO receipt = new FeeReceiptBO
                        {
                            FeeReceiptId = reader["feereceiptid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["feereceiptid"]),
                            ReceiptNumber = reader["receiptnumber"] == DBNull.Value ? string.Empty : reader["receiptnumber"].ToString(),
                            StudentName = reader["studentname"] == DBNull.Value ? string.Empty : reader["studentname"].ToString(),
                            ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString(),
                            SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString(),
                            FeeHead = reader["feehead"] == DBNull.Value ? string.Empty : reader["feehead"].ToString(),
                            Amount = reader["amount"] == DBNull.Value ? null : Convert.ToInt32(reader["amount"]),
                            PaymentMode = reader["paymentmode"] == DBNull.Value ? string.Empty : reader["paymentmode"].ToString(),
                            PaymentDate = reader["paymentdate"] == DBNull.Value ? null : Convert.ToDateTime(reader["paymentdate"]),
                            CreatedBy = reader["createdby"] == DBNull.Value ? null : Convert.ToInt32(reader["createdby"]),
                            CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]),
                            LmodBy = reader["lmodby"] == DBNull.Value ? null : Convert.ToInt32(reader["lmodby"]),
                            LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]),
                            IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"])
                        };

                        list.Add(receipt);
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
        // FEE STRUCTURE - ADD / EDIT / DELETE
        // =========================================================

        public int AddFeeStructure(FeeStructureBO feeStructure)
        {
            if (string.IsNullOrWhiteSpace(feeStructure.ClassName))
                throw new ArgumentException("ClassName is required.");

            if (string.IsNullOrWhiteSpace(feeStructure.FeeHead))
                throw new ArgumentException("FeeHead is required.");

            if (!feeStructure.Amount.HasValue || feeStructure.Amount.Value <= 0)
                throw new ArgumentException("A valid Amount is required.");

            return ProcedureHelper.ExecuteInsert(
                manager,
                GetType().Name,
                "s_AddFeeStructure",
                ("@AcademicYear", feeStructure.AcademicYear),
                ("@ClassName", feeStructure.ClassName),
                ("@SectionName", feeStructure.SectionName),
                ("@FeeHead", feeStructure.FeeHead),
                ("@Amount", feeStructure.Amount),
                ("@DueDate", feeStructure.DueDate?.Date),
                ("@CreatedBy", feeStructure.CreatedBy));
        }

        public void UpdateFeeStructure(FeeStructureBO feeStructure)
        {
            if (feeStructure.FeeStructureId <= 0)
                throw new ArgumentException("A valid FeeStructureId is required.");

            if (string.IsNullOrWhiteSpace(feeStructure.ClassName))
                throw new ArgumentException("ClassName is required.");

            if (string.IsNullOrWhiteSpace(feeStructure.FeeHead))
                throw new ArgumentException("FeeHead is required.");

            if (!feeStructure.Amount.HasValue || feeStructure.Amount.Value <= 0)
                throw new ArgumentException("A valid Amount is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_UpdateFeeStructure",
                ("@FeeStructureId", feeStructure.FeeStructureId),
                ("@AcademicYear", feeStructure.AcademicYear),
                ("@ClassName", feeStructure.ClassName),
                ("@SectionName", feeStructure.SectionName),
                ("@FeeHead", feeStructure.FeeHead),
                ("@Amount", feeStructure.Amount),
                ("@DueDate", feeStructure.DueDate?.Date),
                ("@LmodBy", feeStructure.LmodBy));
        }

        public void DeleteFeeStructure(int feeStructureId, int? lmodBy)
        {
            if (feeStructureId <= 0)
                throw new ArgumentException("A valid FeeStructureId is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_DeleteFeeStructure",
                ("@FeeStructureId", feeStructureId),
                ("@LmodBy", lmodBy));
        }

        // =========================================================
        // FEE - ADD / EDIT / DELETE
        // =========================================================

        public int AddFee(FeeBO fee)
        {
            if (!fee.StudentId.HasValue || fee.StudentId.Value <= 0)
                throw new ArgumentException("A valid StudentId is required.");

            if (!fee.TotalFee.HasValue || fee.TotalFee.Value <= 0)
                throw new ArgumentException("A valid TotalFee is required.");

            return ProcedureHelper.ExecuteInsert(
                manager,
                GetType().Name,
                "s_AddFee",
                ("@StudentId", fee.StudentId),
                ("@TotalFee", fee.TotalFee),
                ("@LateFee", fee.LateFee),
                ("@DueDate", fee.DueDate?.Date),
                ("@Status", fee.Status),
                ("@CreatedBy", fee.CreatedBy));
        }

        public void UpdateFee(FeeBO fee)
        {
            if (fee.FeeId <= 0)
                throw new ArgumentException("A valid FeeId is required.");

            if (!fee.StudentId.HasValue || fee.StudentId.Value <= 0)
                throw new ArgumentException("A valid StudentId is required.");

            if (!fee.TotalFee.HasValue || fee.TotalFee.Value <= 0)
                throw new ArgumentException("A valid TotalFee is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_UpdateFee",
                ("@FeeId", fee.FeeId),
                ("@StudentId", fee.StudentId),
                ("@TotalFee", fee.TotalFee),
                ("@LateFee", fee.LateFee),
                ("@DueDate", fee.DueDate?.Date),
                ("@Status", fee.Status),
                ("@LmodBy", fee.LmodBy));
        }

        public void DeleteFee(int feeId, int? lmodBy)
        {
            if (feeId <= 0)
                throw new ArgumentException("A valid FeeId is required.");

            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "s_DeleteFee",
                ("@FeeId", feeId),
                ("@LmodBy", lmodBy));
        }
    }
}