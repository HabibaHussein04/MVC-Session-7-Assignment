using System.Text.Encodings.Web;

namespace GymManagementSystem.MailHelpers;

public static class EmailTemplates
{
    public static string ResetPassword(string name, string link)
    {
        var safeName = HtmlEncoder.Default.Encode(name);
        var safeLink = HtmlEncoder.Default.Encode(link);
        return $"""
            <div style="font-family:Arial,sans-serif;max-width:550px;margin:0 auto;padding:24px;color:#16213a">
              <h2 style="color:#1e3a6b">ROUTE · Gym Management</h2>
              <h3>Reset your password</h3>
              <p>Hi {safeName}, we received a request to reset your staff account password.</p>
              <p><a href="{safeLink}" style="display:inline-block;background:#1e3a6b;color:white;padding:12px 20px;border-radius:8px;text-decoration:none">Reset password</a></p>
              <p>The link expires in 24 hours and can only be used once. If you did not request a reset, ignore this message.</p>
            </div>
            """;
    }
}
