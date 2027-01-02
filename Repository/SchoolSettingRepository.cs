using HSMS.API.BO;
using HSMS.API.Database;
using System.Data;
using System.Globalization;

namespace HSMS.API.Repository
{
    // What the admin has switched on or off for the school, and the academic year
    public class SchoolSettingRepository
    {
        // "1" is on and "0" is off. A switch that was never saved is on.
        public static readonly string[] Switches =
        {
            "TeacherLogin", "TeacherAttendance", "TeacherMarks",
            "ParentLogin", "OnlinePayment", "ReceiptEmail",
            "PrincipalLogin"
        };

        private static readonly TimeSpan KeepFor = TimeSpan.FromSeconds(30);
        private static Dictionary<string, string>? _saved;
        private static DateTime _savedAt;

        public IDatabaseManager manager;

        public SchoolSettingRepository(IDatabaseManager databaseManager)
        {
            manager = databaseManager;
        }

        // IS ON - asked on every request, so the answer is kept for a few seconds
        public bool IsOn(string key)
        {
            if (_saved == null || DateTime.UtcNow - _savedAt > KeepFor)
            {
                try
                {
                    GetSettings();
                }
                catch (ApplicationException exception)
                {
                    // the school must keep working when the settings can't be read
                    Console.WriteLine($"School settings could not be read: {exception.Message}");
                    _saved ??= new Dictionary<string, string>();
                    _savedAt = DateTime.UtcNow;
                }
            }

            return !_saved!.TryGetValue(key, out string? value) || value != "0";
        }

        // GET SETTINGS
        public Dictionary<string, string> GetSettings()
        {
            try
            {
                Dictionary<string, string> settings = new Dictionary<string, string>();

                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "dbo.s_GetSchoolSettings"))
                {
                    while (reader.Read())
                    {
                        settings[reader["settingkey"].ToString()!] = reader["settingvalue"].ToString()!;
                    }
                }

                _saved = settings;
                _savedAt = DateTime.UtcNow;
                return settings;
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

        // GET SETTING LOG - the latest changes, newest first
        public List<SchoolSettingLogBO> GetSettingLog()
        {
            try
            {
                List<SchoolSettingLogBO> list = new List<SchoolSettingLogBO>();

                manager.CreateParameters(0);
                manager.OpenConnection();

                using (IDataReader reader = manager.ExecuteReader(CommandType.StoredProcedure, "dbo.s_GetSchoolSettingLog"))
                {
                    while (reader.Read())
                    {
                        list.Add(new SchoolSettingLogBO
                        {
                            SettingKey = reader["settingkey"].ToString(),
                            SettingValue = reader["settingvalue"].ToString(),
                            ChangedBy = reader["changedby"].ToString(),
                            ChangedOn = reader["changedon"] == DBNull.Value ? null : Convert.ToDateTime(reader["changedon"])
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

        // SAVE SETTINGS - the procedure skips a value that has not changed
        public void SaveSettings(Dictionary<string, string> settings, string? loginID)
        {
            try
            {
                foreach (var setting in settings)
                {
                    ProcedureHelper.ExecuteCommand(
                        manager, this.GetType().Name, "dbo.s_SaveSchoolSetting",
                        ("@SettingKey", setting.Key),
                        ("@SettingValue", setting.Value),
                        ("@LmodBy", loginID));
                }
            }
            finally
            {
                _saved = null; // read again on the next request
            }
        }

        // CHECK - a message for the admin when something can't be saved, otherwise null
        public static string? Check(Dictionary<string, string>? settings)
        {
            if (settings == null || settings.Count == 0) return "There is nothing to save.";

            foreach (var setting in settings)
            {
                if (Switches.Contains(setting.Key))
                {
                    if (setting.Value is not ("0" or "1")) return $"{setting.Key} can only be on or off.";
                }
                else if (setting.Key == "YearName")
                {
                    if (string.IsNullOrWhiteSpace(setting.Value) || setting.Value.Length > 20)
                        return "Enter the academic year, like 2026-2027.";
                }
                else if (setting.Key is "YearStart" or "YearEnd")
                {
                    if (!IsDate(setting.Value)) return "Enter the first and last day of the year.";
                }
                else
                {
                    return $"{setting.Key} is not a school setting.";
                }
            }

            if (settings.TryGetValue("YearStart", out string? start) &&
                settings.TryGetValue("YearEnd", out string? end) &&
                string.CompareOrdinal(start, end) >= 0)
            {
                return "The last day must be after the first day.";
            }

            return null;
        }

        private static bool IsDate(string? value) =>
            DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
    }
}
