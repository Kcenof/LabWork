namespace LabWork.Configuration;

public class AppConfigOptions
{
    public const string SectionName = "AppConfig";

    public string ApplicationName { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string SupportEmail { get; set; } = string.Empty;
    public string DefaultCitationStyle { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}