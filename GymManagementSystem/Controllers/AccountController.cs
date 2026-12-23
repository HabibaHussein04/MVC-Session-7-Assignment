using GymManagementSystem.Entities.Identity;
using GymManagementSystem.MailHelpers;
using GymManagementSystem.ViewModels.AccountViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace GymManagementSystem.Controllers;

[Authorize]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    IMailService mailService,
    IOptions<MailSettings> mailOptions,
    IWebHostEnvironment environment,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet, AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");
        return View(new LoginViewModel { ReturnUrl = Url.IsLocalUrl(returnUrl) ? returnUrl : null });
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is not null)
        {
            var result = await signInManager.PasswordSignInAsync(user, model.Password, model.RememberMe,
                lockoutOnFailure: true);
            if (result.Succeeded)
                return Url.IsLocalUrl(model.ReturnUrl) ? LocalRedirect(model.ReturnUrl!) : RedirectToAction("Index", "Home");
        }
        ModelState.AddModelError(string.Empty, "Invalid email or password. If your account is locked, try again later.");
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    [HttpGet, AllowAnonymous]
    public IActionResult ForgetPassword() => View();

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgetPassword(ForgetPasswordViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is not null && user.Email is not null)
        {
            try
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(user);
                var relative = Url.Action(nameof(ResetPassword), "Account", new { email = user.Email, token });
                var baseUrl = GetTrustedBaseUrl();
                var link = new Uri(baseUrl, relative!).AbsoluteUri;
                await mailService.SendEmailAsync(new Email(user.Email, "Reset your password",
                    EmailTemplates.ResetPassword(user.FirstName, link)), ct);
            }
            catch (OperationCanceledException) { throw; }
            catch (Exception ex)
            {
                // No account details or reset tokens are sent to the browser.
                logger.LogWarning("Password recovery message could not be delivered ({ErrorType}).", ex.GetType().Name);
            }
        }
        // Always show the same result, including for unknown email addresses.
        return RedirectToAction(nameof(CheckYourInbox));
    }

    [HttpGet, AllowAnonymous]
    public IActionResult CheckYourInbox() => View();

    [HttpGet, AllowAnonymous]
    public IActionResult ResetPassword(string? email, string? token)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token))
            return RedirectToAction(nameof(ForgetPassword));
        return View(new ResetPasswordViewModel { Email = email, Token = token });
    }

    [HttpPost, AllowAnonymous, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        Response.Headers["Referrer-Policy"] = "no-referrer";
        if (!ModelState.IsValid) return View(model);
        var user = await userManager.FindByEmailAsync(model.Email.Trim());
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "The password reset link is invalid or expired.");
            return View(model);
        }
        var result = await userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
        if (result.Succeeded)
        {
            TempData["SuccessMessage"] = "Password changed — please log in.";
            return RedirectToAction(nameof(Login));
        }
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
        return View(model);
    }

    // The SMTP link must not trust an arbitrary incoming Host header.
    private Uri GetTrustedBaseUrl()
    {
        if (Uri.TryCreate(mailOptions.Value.PublicBaseUrl, UriKind.Absolute, out var configured)
            && (configured.Scheme == "https" || environment.IsDevelopment() && configured.IsLoopback && configured.Scheme == "http"))
            return configured;

        if (environment.IsDevelopment() && Uri.TryCreate($"{Request.Scheme}://{Request.Host}", UriKind.Absolute, out var local)
            && local.IsLoopback)
            return local;

        throw new InvalidOperationException("Configure a trusted HTTPS MailSettings:PublicBaseUrl.");
    }
}
