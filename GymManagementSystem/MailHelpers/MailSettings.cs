namespace GymManagementSystem.MailHelpers;

public class MailSettings
{
    public string Host { get; set; } = "smtp.gmail.com";
    public int Port { get; set; } = 587;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = "Gym Management";
    public string PublicBaseUrl { get; set; } = string.Empty;
    public bool UseDevelopmentPickup { get; set; } = true;
}
