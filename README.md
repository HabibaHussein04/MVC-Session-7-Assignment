# MVC Session 7 Assignment — Gym Management System

ASP.NET Core MVC (.NET 9), EF Core 9, SQL Server, AutoMapper, ASP.NET Core Identity and MailKit. Continues the verified Session 6 project and follows the Session 07 recordings, supplied Razor templates and companion presentation (which is labeled Session 06 internally).

## Session 7 demo scope

- **Analytics:** generic repository `CountAsync` with optional predicate, AnalyticsService, AnalyticsViewModel and dashboard; total members/trainers, active memberships and plans, upcoming/ongoing/completed sessions and active-member coverage.
- **Identity:** `ApplicationUser` with FirstName and LastName, IdentityDbContext, AddIdentity, EF stores and token providers; separate AddIdentity migration creates the seven Identity tables without changing existing gym tables.
- **Staff initialization:** startup creates SuperAdmin and Admin roles and three demo staff accounts idempotently; existing passwords are not overwritten.
- **Login:** cookie authentication, LoginViewModel, email-based login, RememberMe, safe local return URL, generic login error, five failed attempts trigger five-minute lockout.
- **Authorization:** signed-in users can access dashboard, members, plans and memberships; only SuperAdmin can delete members (both GET and POST). No public registration.
- **Logout and AccessDenied:** POST logout with antiforgery; user/role indicator and AccessDenied page.
- **Forgot/reset password:** UserManager generates time-limited tokens. MailSettings options, reusable MailKit/MimeKit email service, HTML email template, generic CheckYourInbox page, password confirmation and ResetPasswordAsync. Valid tokens are single-use. Real SMTP is configurable; a local private mail pickup is enabled for Development to demonstrate the complete flow without Gmail credentials.

Session 6 plan seed, member CRUD, membership creation/renewal/cancellation and photo attachment service remain intact. The Trainer and Session entities feed analytics, but separate Trainer and Session CRUD screens are not added because their implementation is not in these recordings. Links to those screens are disabled.

## Run in Visual Studio

1. Open `GymManagementSystem.sln` with Visual Studio, the ASP.NET and web development workload and .NET 9 SDK.
2. Ensure SQL Server is running. The connection in `GymManagementSystem/appsettings.json` defaults to the local default instance, Windows authentication and a separate database named `GymDbSession07`. Change the server if necessary (e.g. LocalDB: `(localdb)\\MSSQLLocalDB` in JSON).
3. Start with F5 in the Development launch profile. Startup applies the initial and Identity migrations, seeds the four plans and seeds staff accounts. Alternatively, run `Update-Database` in Package Manager Console before launching.
4. Sign in with one of the **local training-only** accounts below. All initial demo accounts use `P@ssw0rd`.

| Email | Role |
| --- | --- |
| admin@gym.com | SuperAdmin |
| desk@gym.com | Admin |
| desk02@gym.com | Admin |

These are fictional educational accounts, not production credentials. The default password is seeded only in Development; it is not used outside Development. Production-like deployments must set a strong `IdentitySeed:Password` and real staff email addresses through secure configuration and restrict access appropriately. Set these before first launch because seeding preserves existing accounts.

Optional fictional sample data is in `SampleMembers.sql`. Launch once before running it in SSMS. Photos are stored in `GymManagementSystem/MembersPictures`; the folder is excluded from Git.

## Demonstrate password reset without an email account

1. Sign out, click **Forgot password?** and submit a seeded staff email.
2. Open the newest `.eml` file in `GymManagementSystem/DevelopmentMail` (the private local pickup directory, outside wwwroot).
3. Follow the reset link in that file. Enter and confirm the new password.
4. Log in using the new password. The previous password and used token no longer work.

This pickup directory is ignored by Git, since the messages contain one-time reset links. Do not share these files. The email pickup is active only in the Development environment.

## Optional real SMTP configuration

For real delivery, configure MailKit with a mail account you control. Set the staff email to an inbox you own before the first database startup. From the project directory, store settings in .NET user secrets (not appsettings.json):

```bash
dotnet user-secrets set "MailSettings:Email" "your-address@example.com"
dotnet user-secrets set "MailSettings:Password" "your-smtp-app-password"
dotnet user-secrets set "MailSettings:UseDevelopmentPickup" "false"
dotnet user-secrets set "MailSettings:PublicBaseUrl" "https://localhost:7176"
dotnet user-secrets set "IdentitySeed:SuperAdminEmail" "your-address@example.com"
```

The default SMTP host is smtp.gmail.com:587 using STARTTLS. Configure host, port and identity email for your own provider. For nonlocal use, set PublicBaseUrl to the trusted HTTPS origin. No SMTP credentials or email contents are included in this repository. Real delivery requires valid SMTP credentials and network access; the fictional default addresses are for local pickup only.

## Verification

The SQL Server-targeted project builds and publishes on .NET 9 with zero warnings or errors. EF Core confirms no pending model changes and generates a SQL Server migration script. A temporary SQLite relational test copy passed 138 HTTP/persistence checks, including Identity seed, password hashing, login/lockout, roles, logout, analytics, one-time reset token and local MIME email, plus Session 6 regressions. No live SQL Server or external SMTP account was available in the test environment. The repository retains SQL Server as the actual provider.

AutoMapper 15.1.4 is restored through NuGet. Review package licensing before commercial deployment.
