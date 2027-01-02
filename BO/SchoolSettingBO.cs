namespace HSMS.API.BO
{
    // One line in the history on the settings page
    public class SchoolSettingLogBO
    {
        public string? SettingKey { get; set; }
        public string? SettingValue { get; set; }
        public string? ChangedBy { get; set; }
        public DateTime? ChangedOn { get; set; }
    }

    // The settings that are being saved, by name
    public class SaveSettingsBO
    {
        public Dictionary<string, string>? Settings { get; set; }
    }
}
