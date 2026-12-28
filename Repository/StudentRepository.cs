using HSMS.API.BO;
using HSMS.API.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace HSMS.API.Repository
{
    public class StudentRepository
    {
        public IDatabaseManager manager;

        public StudentRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // GET STUDENT LIST
        public List<StudentBO> GetStudentList()
        {
            List<StudentBO> list = new List<StudentBO>();

            try
            {
                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_GetStudentList"))
                {
                    while (reader.Read())
                    {
                        StudentBO student = new StudentBO();

                        student.StudentId = reader["studentid"] == DBNull.Value ? 0 : Convert.ToInt32(reader["studentid"]);
                        student.StudentName = reader["studentname"] == DBNull.Value ? string.Empty : reader["studentname"].ToString();
                        student.AdmissionNumber = reader["admissionnumber"] == DBNull.Value ? string.Empty : reader["admissionnumber"].ToString();
                        student.Gender = reader["gender"] == DBNull.Value ? string.Empty : reader["gender"].ToString();
                        student.DateOfBirth = reader["dateofbirth"] == DBNull.Value ? null : Convert.ToDateTime(reader["dateofbirth"]);
                        student.BloodGroup = reader["bloodgroup"] == DBNull.Value ? string.Empty : reader["bloodgroup"].ToString();
                        student.Nationality = reader["nationality"] == DBNull.Value ? string.Empty : reader["nationality"].ToString();
                        student.Religion = reader["religion"] == DBNull.Value ? string.Empty : reader["religion"].ToString();
                        student.Category = reader["category"] == DBNull.Value ? string.Empty : reader["category"].ToString();
                        student.MotherTongue = reader["mothertongue"] == DBNull.Value ? string.Empty : reader["mothertongue"].ToString();
                        student.AadhaarNumber = reader["aadhaarnumber"] == DBNull.Value ? string.Empty : reader["aadhaarnumber"].ToString();
                        student.AdmissionDate = reader["admissiondate"] == DBNull.Value ? null : Convert.ToDateTime(reader["admissiondate"]);
                        student.AcademicYear = reader["academicyear"] == DBNull.Value ? string.Empty : reader["academicyear"].ToString();
                        student.AdmissionType = reader["admissiontype"] == DBNull.Value ? string.Empty : reader["admissiontype"].ToString();
                        student.ClassName = reader["classname"] == DBNull.Value ? string.Empty : reader["classname"].ToString();
                        student.SectionName = reader["sectionname"] == DBNull.Value ? string.Empty : reader["sectionname"].ToString();
                        student.RollNumber = reader["rollnumber"] == DBNull.Value ? string.Empty : reader["rollnumber"].ToString();
                        student.PreviousSchool = reader["previousschool"] == DBNull.Value ? string.Empty : reader["previousschool"].ToString();
                        student.TransportRequired = reader["transportrequired"] == DBNull.Value ? string.Empty : reader["transportrequired"].ToString();
                        student.HostelRequired = reader["hostelrequired"] == DBNull.Value ? string.Empty : reader["hostelrequired"].ToString();
                        student.FatherGuardianName = reader["fatherguardianname"] == DBNull.Value ? string.Empty : reader["fatherguardianname"].ToString();
                        student.ParentContact = reader["parentcontact"] == DBNull.Value ? string.Empty : reader["parentcontact"].ToString();
                        student.ParentEmail = reader["parentemail"] == DBNull.Value ? string.Empty : reader["parentemail"].ToString();
                        student.FatherOccupation = reader["fatheroccupation"] == DBNull.Value ? string.Empty : reader["fatheroccupation"].ToString();
                        student.MotherName = reader["mothername"] == DBNull.Value ? string.Empty : reader["mothername"].ToString();
                        student.MotherContact = reader["mothercontact"] == DBNull.Value ? string.Empty : reader["mothercontact"].ToString();
                        student.MotherOccupation = reader["motheroccupation"] == DBNull.Value ? string.Empty : reader["motheroccupation"].ToString();
                        student.LocalGuardianName = reader["localguardianname"] == DBNull.Value ? string.Empty : reader["localguardianname"].ToString();
                        student.RelationWithStudent = reader["relationwithstudent"] == DBNull.Value ? string.Empty : reader["relationwithstudent"].ToString();
                        student.GuardianContact = reader["guardiancontact"] == DBNull.Value ? string.Empty : reader["guardiancontact"].ToString();
                        student.CurrentAddress = reader["currentaddress"] == DBNull.Value ? string.Empty : reader["currentaddress"].ToString();
                        student.City = reader["city"] == DBNull.Value ? string.Empty : reader["city"].ToString();
                        student.State = reader["state"] == DBNull.Value ? string.Empty : reader["state"].ToString();
                        student.Pincode = reader["pincode"] == DBNull.Value ? string.Empty : reader["pincode"].ToString();
                        student.PermanentAddress = reader["permanentaddress"] == DBNull.Value ? string.Empty : reader["permanentaddress"].ToString();
                        student.EmergencyContactName = reader["emergencycontactname"] == DBNull.Value ? string.Empty : reader["emergencycontactname"].ToString();
                        student.EmergencyContactNumber = reader["emergencycontactnumber"] == DBNull.Value ? string.Empty : reader["emergencycontactnumber"].ToString();
                        student.MedicalConditions = reader["medicalconditions"] == DBNull.Value ? string.Empty : reader["medicalconditions"].ToString();
                        student.Allergies = reader["allergies"] == DBNull.Value ? string.Empty : reader["allergies"].ToString();
                        student.BirthCertificate = reader["birthcertificate"] == DBNull.Value ? string.Empty : reader["birthcertificate"].ToString();
                        student.TransferCertificate = reader["transfercertificate"] == DBNull.Value ? string.Empty : reader["transfercertificate"].ToString();
                        student.PreviousMarksheet = reader["previousmarksheet"] == DBNull.Value ? string.Empty : reader["previousmarksheet"].ToString();
                        student.AadhaarCard = reader["aadhaarcard"] == DBNull.Value ? string.Empty : reader["aadhaarcard"].ToString();
                        student.PassportSizePhoto = reader["passportsizephoto"] == DBNull.Value ? string.Empty : reader["passportsizephoto"].ToString();
                        student.AddressProof = reader["addressproof"] == DBNull.Value ? string.Empty : reader["addressproof"].ToString();
                        student.CreatedBy = reader["createdby"] == DBNull.Value ? null : reader["createdby"].ToString();
                        student.CreatedOn = reader["createdon"] == DBNull.Value ? null : Convert.ToDateTime(reader["createdon"]);
                        student.LmodBy = reader["lmodby"] == DBNull.Value ? null : reader["lmodby"].ToString();
                        student.LmodOn = reader["lmodon"] == DBNull.Value ? null : Convert.ToDateTime(reader["lmodon"]);
                        student.IsActive = reader["isactive"] == DBNull.Value ? null : Convert.ToInt32(reader["isactive"]);

                        list.Add(student);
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

        // ADD STUDENT
        public int AddStudent(StudentBO student)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(student.StudentName))
                    throw new ArgumentException("StudentName is required.");

                if (string.IsNullOrWhiteSpace(student.AdmissionNumber))
                    throw new ArgumentException("AdmissionNumber is required.");

                manager.CreateParameters(45);

                manager.AddParameter("@StudentName", student.StudentName);
                manager.AddParameter("@AdmissionNumber", student.AdmissionNumber);
                manager.AddParameter("@Gender", student.Gender);
                manager.AddParameter("@DateOfBirth", student.DateOfBirth?.Date);
                manager.AddParameter("@BloodGroup", student.BloodGroup);
                manager.AddParameter("@Nationality", student.Nationality);
                manager.AddParameter("@Religion", student.Religion);
                manager.AddParameter("@Category", student.Category);
                manager.AddParameter("@MotherTongue", student.MotherTongue);
                manager.AddParameter("@AadhaarNumber", student.AadhaarNumber);
                manager.AddParameter("@AdmissionDate", student.AdmissionDate?.Date);
                manager.AddParameter("@AcademicYear", student.AcademicYear);
                manager.AddParameter("@AdmissionType", student.AdmissionType);
                manager.AddParameter("@ClassName", student.ClassName);
                manager.AddParameter("@SectionName", student.SectionName);
                manager.AddParameter("@RollNumber", student.RollNumber);
                manager.AddParameter("@PreviousSchool", student.PreviousSchool);
                manager.AddParameter("@TransportRequired", student.TransportRequired);
                manager.AddParameter("@HostelRequired", student.HostelRequired);
                manager.AddParameter("@FatherGuardianName", student.FatherGuardianName);
                manager.AddParameter("@ParentContact", student.ParentContact);
                manager.AddParameter("@ParentEmail", student.ParentEmail);
                manager.AddParameter("@FatherOccupation", student.FatherOccupation);
                manager.AddParameter("@MotherName", student.MotherName);
                manager.AddParameter("@MotherContact", student.MotherContact);
                manager.AddParameter("@MotherOccupation", student.MotherOccupation);
                manager.AddParameter("@LocalGuardianName", student.LocalGuardianName);
                manager.AddParameter("@RelationWithStudent", student.RelationWithStudent);
                manager.AddParameter("@GuardianContact", student.GuardianContact);
                manager.AddParameter("@CurrentAddress", student.CurrentAddress);
                manager.AddParameter("@City", student.City);
                manager.AddParameter("@State", student.State);
                manager.AddParameter("@Pincode", student.Pincode);
                manager.AddParameter("@PermanentAddress", student.PermanentAddress);
                manager.AddParameter("@EmergencyContactName", student.EmergencyContactName);
                manager.AddParameter("@EmergencyContactNumber", student.EmergencyContactNumber);
                manager.AddParameter("@MedicalConditions", student.MedicalConditions);
                manager.AddParameter("@Allergies", student.Allergies);
                manager.AddParameter("@BirthCertificate", student.BirthCertificate);
                manager.AddParameter("@TransferCertificate", student.TransferCertificate);
                manager.AddParameter("@PreviousMarksheet", student.PreviousMarksheet);
                manager.AddParameter("@AadhaarCard", student.AadhaarCard);
                manager.AddParameter("@PassportSizePhoto", student.PassportSizePhoto);
                manager.AddParameter("@AddressProof", student.AddressProof);
                manager.AddParameter("@LoginID", student.CreatedBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_AddStudent"))
                {
                    if (reader.Read())
                    {
                        int status = reader["status"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["status"]);

                        if (status != 1)
                        {
                            throw new ApplicationException(
                                reader["msg"] == DBNull.Value
                                    ? "Unable to add student."
                                    : reader["msg"].ToString());
                        }

                        // Return the new StudentId
                        return reader["StudentId"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["StudentId"]);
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

        // UPDATE STUDENT
        public void UpdateStudent(StudentBO student)
        {
            try
            {
                if (student.StudentId <= 0)
                    throw new ArgumentException("A valid StudentId is required.");

                if (string.IsNullOrWhiteSpace(student.StudentName))
                    throw new ArgumentException("StudentName is required.");

                if (string.IsNullOrWhiteSpace(student.AdmissionNumber))
                    throw new ArgumentException("AdmissionNumber is required.");

                manager.CreateParameters(46);

                manager.AddParameter("@StudentId", student.StudentId);
                manager.AddParameter("@StudentName", student.StudentName);
                manager.AddParameter("@AdmissionNumber", student.AdmissionNumber);
                manager.AddParameter("@Gender", student.Gender);
                manager.AddParameter("@DateOfBirth", student.DateOfBirth?.Date);
                manager.AddParameter("@BloodGroup", student.BloodGroup);
                manager.AddParameter("@Nationality", student.Nationality);
                manager.AddParameter("@Religion", student.Religion);
                manager.AddParameter("@Category", student.Category);
                manager.AddParameter("@MotherTongue", student.MotherTongue);
                manager.AddParameter("@AadhaarNumber", student.AadhaarNumber);
                manager.AddParameter("@AdmissionDate", student.AdmissionDate?.Date);
                manager.AddParameter("@AcademicYear", student.AcademicYear);
                manager.AddParameter("@AdmissionType", student.AdmissionType);
                manager.AddParameter("@ClassName", student.ClassName);
                manager.AddParameter("@SectionName", student.SectionName);
                manager.AddParameter("@RollNumber", student.RollNumber);
                manager.AddParameter("@PreviousSchool", student.PreviousSchool);
                manager.AddParameter("@TransportRequired", student.TransportRequired);
                manager.AddParameter("@HostelRequired", student.HostelRequired);
                manager.AddParameter("@FatherGuardianName", student.FatherGuardianName);
                manager.AddParameter("@ParentContact", student.ParentContact);
                manager.AddParameter("@ParentEmail", student.ParentEmail);
                manager.AddParameter("@FatherOccupation", student.FatherOccupation);
                manager.AddParameter("@MotherName", student.MotherName);
                manager.AddParameter("@MotherContact", student.MotherContact);
                manager.AddParameter("@MotherOccupation", student.MotherOccupation);
                manager.AddParameter("@LocalGuardianName", student.LocalGuardianName);
                manager.AddParameter("@RelationWithStudent", student.RelationWithStudent);
                manager.AddParameter("@GuardianContact", student.GuardianContact);
                manager.AddParameter("@CurrentAddress", student.CurrentAddress);
                manager.AddParameter("@City", student.City);
                manager.AddParameter("@State", student.State);
                manager.AddParameter("@Pincode", student.Pincode);
                manager.AddParameter("@PermanentAddress", student.PermanentAddress);
                manager.AddParameter("@EmergencyContactName", student.EmergencyContactName);
                manager.AddParameter("@EmergencyContactNumber", student.EmergencyContactNumber);
                manager.AddParameter("@MedicalConditions", student.MedicalConditions);
                manager.AddParameter("@Allergies", student.Allergies);
                manager.AddParameter("@BirthCertificate", student.BirthCertificate);
                manager.AddParameter("@TransferCertificate", student.TransferCertificate);
                manager.AddParameter("@PreviousMarksheet", student.PreviousMarksheet);
                manager.AddParameter("@AadhaarCard", student.AadhaarCard);
                manager.AddParameter("@PassportSizePhoto", student.PassportSizePhoto);
                manager.AddParameter("@AddressProof", student.AddressProof);
                manager.AddParameter("@LoginID", student.LmodBy);

                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_UpdateStudent"))
                {
                    if (reader.Read())
                    {
                        int rowsAffected = reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }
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

        // DELETE STUDENT
        public void DeleteStudent(int studentId, string loginID)
        {
            try
            {
                if (studentId <= 0)
                    throw new ArgumentException("A valid StudentId is required.");

                manager.CreateParameters(2);

                manager.AddParameter("@StudentId", studentId);
                manager.AddParameter("LmodBy", loginID);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "s_DeleteStudent"))
                {
                    if (reader.Read())
                    {
                        int rowsAffected = reader["RowsAffected"] == DBNull.Value
                            ? 0
                            : Convert.ToInt32(reader["RowsAffected"]);
                    }
                }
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

        // GET STUDENT LOGIN - null when the student has no login yet
        public StudentLoginBO? GetStudentLogin(int studentId)
        {
            try
            {
                manager.CreateParameters(1);
                manager.AddParameter("@StudentId", studentId);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetStudentLogin"))
                {
                    if (!reader.Read()) return null;

                    return new StudentLoginBO
                    {
                        StudentId = studentId,
                        UserId = reader["userid"].ToString(),
                        Status = reader["status"] == DBNull.Value ? string.Empty : reader["status"].ToString(),
                        LastLogin = reader["lastlogin"] == DBNull.Value ? null : Convert.ToDateTime(reader["lastlogin"])
                    };
                }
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

        // SAVE STUDENT LOGIN - returns a message for the user when it could not be saved
        public string? SaveStudentLogin(StudentLoginBO login)
        {
            try
            {
                manager.CreateParameters(4);
                manager.AddParameter("@StudentId", login.StudentId);
                manager.AddParameter("@UserId", login.UserId);
                manager.AddParameter("@Password", string.IsNullOrWhiteSpace(login.Password)
                    ? null
                    : BCrypt.Net.BCrypt.HashPassword(login.Password));
                manager.AddParameter("@LmodBy", login.LmodBy);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_SaveStudentLogin"))
                {
                    if (!reader.Read()) return "The login was not saved.";
                    return reader["message"] == DBNull.Value ? null : reader["message"].ToString();
                }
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

        // ADD STUDENT FEE - the fees set for the class of a new student
        public void AddStudentFee(int studentId)
        {
            ProcedureHelper.ExecuteCommand(
                manager,
                GetType().Name,
                "dbo.s_AddStudentFee",
                ("@StudentId", studentId));
        }

        // GET MY DETAILS - everything the student page shows, null when no student is linked
        public Dictionary<string, object?>? GetMyDetails(string admissionNumber)
        {
            // the order in which the procedure returns them
            string[] names =
            {
                "student", "attendance", "fees", "structures", "payments",
                "receipts", "discounts", "exams", "results", "notices"
            };

            try
            {
                manager.CreateParameters(1);
                manager.AddParameter("@AdmissionNumber", admissionNumber);
                manager.OpenConnection();

                Dictionary<string, object?> details = new Dictionary<string, object?>();

                using (IDataReader reader = manager.ExecuteReader(
                    CommandType.StoredProcedure,
                    "dbo.s_GetMyDetails"))
                {
                    foreach (string name in names)
                    {
                        List<Dictionary<string, object?>> rows = new List<Dictionary<string, object?>>();

                        while (reader.Read())
                        {
                            Dictionary<string, object?> row = new Dictionary<string, object?>();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }

                            rows.Add(row);
                        }

                        if (name == "student")
                        {
                            if (rows.Count == 0) return null;
                            details[name] = rows[0];
                        }
                        else
                        {
                            details[name] = rows;
                        }

                        reader.NextResult();
                    }
                }

                return details;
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
