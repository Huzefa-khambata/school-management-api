using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class ApprovalRepository
    {
        public IDatabaseManager manager;

        public ApprovalRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET APPROVAL LIST (createdBy limits it to one person's own requests)
        public List<ApprovalBO> GetApprovalList(string? requestType, string? status, string? createdBy)
        {
            List<ApprovalBO> list = new List<ApprovalBO>();

            try
            {
                manager.CreateParameters(3);

                manager.AddParameter("@RequestType", requestType);
                manager.AddParameter("@Status", status);
                manager.AddParameter("@CreatedBy", createdBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetApprovalList"))
                {
                    while (reader.Read())
                    {
                        ApprovalBO approval = new ApprovalBO();

                        approval.ApprovalId = Convert.ToInt32(reader["approvalid"]);
                        approval.RequestType = reader["requesttype"].ToString();
                        approval.Status = reader["status"].ToString();
                        approval.TeacherId = reader["teacherid"] == DBNull.Value ? null : Convert.ToInt32(reader["teacherid"]);
                        approval.TeacherName = reader["teachername"] == DBNull.Value ? string.Empty : reader["teachername"].ToString();
                        approval.EmployeeId = reader["employeeid"] == DBNull.Value ? string.Empty : reader["employeeid"].ToString();
                        approval.TeacherSubject = reader["teachersubject"] == DBNull.Value ? string.Empty : reader["teachersubject"].ToString();
                        approval.LeaveType = reader["leavetype"] == DBNull.Value ? string.Empty : reader["leavetype"].ToString();
                        approval.FromDate = reader["fromdate"] == DBNull.Value ? null : Convert.ToDateTime(reader["fromdate"]);
                        approval.ToDate = reader["todate"] == DBNull.Value ? null : Convert.ToDateTime(reader["todate"]);
                        approval.StudentId = reader["studentid"] == DBNull.Value ? null : Convert.ToInt32(reader["studentid"]);
                        approval.StudentName = reader["studentname"] == DBNull.Value ? string.Empty : reader["studentname"].ToString();
                        approval.AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString();
                        approval.ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString();
                        approval.SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString();
                        approval.FatherGuardianName = reader["fatherguardianname"] == DBNull.Value ? string.Empty : reader["fatherguardianname"].ToString();
                        approval.MotherName = reader["mothername"] == DBNull.Value ? string.Empty : reader["mothername"].ToString();
                        approval.DateOfBirth = reader["dateofbirth"] == DBNull.Value ? null : Convert.ToDateTime(reader["dateofbirth"]);
                        approval.AdmissionDate = reader["admissiondate"] == DBNull.Value ? null : Convert.ToDateTime(reader["admissiondate"]);
                        approval.Nationality = reader["nationality"] == DBNull.Value ? string.Empty : reader["nationality"].ToString();
                        approval.FeeId = reader["feeid"] == DBNull.Value ? null : Convert.ToInt32(reader["feeid"]);
                        approval.FeeHead = reader["feehead"] == DBNull.Value ? string.Empty : reader["feehead"].ToString();
                        approval.Amount = reader["amount"] == DBNull.Value ? null : Convert.ToInt32(reader["amount"]);
                        approval.ExamCode = reader["examcode"] == DBNull.Value ? string.Empty : reader["examcode"].ToString();
                        approval.ExamName = reader["examname"] == DBNull.Value ? string.Empty : reader["examname"].ToString();
                        approval.ExamType = reader["examtype"] == DBNull.Value ? string.Empty : reader["examtype"].ToString();
                        approval.MaxMarks = reader["maxmarks"] == DBNull.Value ? null : Convert.ToInt32(reader["maxmarks"]);
                        approval.Reason = reader["reason"] == DBNull.Value ? string.Empty : reader["reason"].ToString();
                        approval.DecisionNote = reader["decisionnote"] == DBNull.Value ? string.Empty : reader["decisionnote"].ToString();
                        approval.DecidedBy = reader["decidedby"] == DBNull.Value ? string.Empty : reader["decidedby"].ToString();
                        approval.DecidedOn = reader["decidedon"] == DBNull.Value ? null : Convert.ToDateTime(reader["decidedon"]);
                        approval.TcNumber = reader["tcnumber"] == DBNull.Value ? string.Empty : reader["tcnumber"].ToString();
                        approval.IssuedOn = reader["issuedon"] == DBNull.Value ? null : Convert.ToDateTime(reader["issuedon"]);
                        approval.CreatedBy = reader["createdby"].ToString();
                        approval.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);

                        list.Add(approval);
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

        // ADD APPROVAL
        public int AddApproval(ApprovalBO approval)
        {
            return Save(
                "dbo.s_AddApproval",
                ("@RequestType", approval.RequestType),
                ("@StudentId", approval.StudentId),
                ("@FeeId", approval.FeeId),
                ("@FeeHead", approval.FeeHead),
                ("@Amount", approval.Amount),
                ("@ExamCode", approval.ExamCode),
                ("@LeaveType", approval.LeaveType),
                ("@FromDate", approval.FromDate?.Date),
                ("@ToDate", approval.ToDate?.Date),
                ("@Reason", approval.Reason),
                ("@CreatedBy", approval.CreatedBy));
        }

        // APPROVE OR REJECT
        public int DecideApproval(ApprovalBO approval)
        {
            return Save(
                "dbo.s_DecideApproval",
                ("@ApprovalId", approval.ApprovalId),
                ("@Decision", approval.Status),
                ("@DecisionNote", approval.DecisionNote),
                ("@DecidedBy", approval.DecidedBy));
        }

        // WITHDRAW
        public int WithdrawApproval(int approvalId, string loginID)
        {
            return Save(
                "dbo.s_WithdrawApproval",
                ("@ApprovalId", approvalId),
                ("@LmodBy", loginID));
        }

        // ISSUE TRANSFER CERTIFICATE
        public int IssueTransferCertificate(int approvalId, string loginID)
        {
            return Save(
                "dbo.s_IssueTransferCertificate",
                ("@ApprovalId", approvalId),
                ("@LmodBy", loginID));
        }

        // RESULT STATUS OF AN EXAM (Pending or Approved means its marks are locked)
        public string GetResultStatus(string? examCode, int? marksId = null)
        {
            try
            {
                manager.CreateParameters(2);

                manager.AddParameter("@ExamCode", examCode);
                manager.AddParameter("@MarksId", marksId);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetResultStatus"))
                {
                    return reader.Read() ? reader["Status"].ToString() ?? string.Empty : string.Empty;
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

        // The procedures return ApprovalId and Message. A message means nothing was saved,
        // and is safe to show to the user, so it is thrown as an ArgumentException.
        private int Save(string procedureName, params (string Name, object? Value)[] parameters)
        {
            string? message = null;
            int approvalId = 0;

            try
            {
                manager.CreateParameters(parameters.Length);

                foreach (var parameter in parameters)
                {
                    manager.AddParameter(parameter.Name, parameter.Value);
                }

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, procedureName))
                {
                    if (reader.Read())
                    {
                        approvalId = Convert.ToInt32(reader["ApprovalId"]);
                        message = reader["Message"] == DBNull.Value ? null : reader["Message"].ToString();
                    }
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

            if (message != null) throw new ArgumentException(message);
            return approvalId;
        }
    }
}
