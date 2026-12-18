using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TalentCasting.Core;
using TalentCasting.Helpers;
using TalentCasting.Services;
using TalentCasting.Shared;
using TalentCasting.Shared.Models;
using TalentCasting.Shared.ViewModels;
using BCrypt.Net;

namespace TalentCasting.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ActivityLogService _logService;
        private readonly IConfiguration _configuration;

        public AccountController(AppDbContext context, ActivityLogService logService, IConfiguration configuration)
        {
            _context = context;
            _logService = logService;
            _configuration = configuration;
        }
        private static bool ContainsControlChars(string input)
        {
            return !string.IsNullOrEmpty(input) && input.Any(char.IsControl);
        }

        #region Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe)
        {
            // 🔒 HPP CHECK (taruh di sini)
            if (Request.HasFormContentType)
            {
                if (Request.Form["email"].Count > 1 ||
                    Request.Form["password"].Count > 1 ||
                    Request.Form["rememberMe"].Count > 1)
                {
                    ViewBag.Error = "Request tidak valid.";
                    return View();
                }
            }

            // Null byte / control character check
            if (ContainsControlChars(email) || ContainsControlChars(password))
            {
                ViewBag.Error = "Input tidak valid.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email dan password wajib diisi.";
                return View();
            }

            var user = await _context.MstUser
                .Include(x => x.Group)
                .FirstOrDefaultAsync(x => x.UserEmail == email && x.IsActive && x.IsDelete == false);

            if (user == null)
            {
                ViewBag.Error = "Email tidak terdaftar.";
                return View();
            }

            var groupName = user.Group?.GroupName ?? "-";

            var attempt = _context.LoginSecurity.FirstOrDefault(x => x.Username == email);
            if (attempt != null && attempt.LockedUntil > DateTime.Now)
            {
                ViewBag.Error = $"Akun terkunci. Coba lagi pada {attempt.LockedUntil.Value:HH:mm:ss}.";
                return View();
            }

            bool loginSuccess = false;

            if (user.IsLdap)
            {
                loginSuccess = LdapHelper.IsAuthenticated(user.UserEmail ?? "", password, _configuration);

                if (!loginSuccess)
                    ViewBag.Error = "Email atau password LDAP salah.";
            }
            else
            {
                loginSuccess = BCrypt.Net.BCrypt.Verify(password, user.UserPassword);

                if (!loginSuccess)
                    ViewBag.Error = "Email atau password salah.";
            }

            if (!loginSuccess)
            {
                if (attempt == null)
                {
                    attempt = new LoginSecurityModels
                    {
                        Username = email,
                        FailedCount = 1,
                        LastFailedAttempt = DateTime.Now
                    };
                    _context.LoginSecurity.Add(attempt);
                }
                else
                {
                    attempt.FailedCount++;
                    attempt.LastFailedAttempt = DateTime.Now;

                    if (attempt.FailedCount >= 3)
                    {
                        attempt.LockedUntil = DateTime.Now.AddMinutes(5);
                        attempt.FailedCount = 0;
                    }
                }

                _context.SaveChanges();
                return View();
            }

            if (attempt != null)
            {
                attempt.FailedCount = 0;
                attempt.LockedUntil = null;
                _context.SaveChanges();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.UserEmail ?? ""),
                new Claim("GroupId", user.GroupId.ToString() ?? ""),
                new Claim("UserId", user.UserId.ToString() ?? ""),
                new Claim("FullName", user.UserFullName ?? ""),
                new Claim("GroupName", groupName)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProps = new AuthenticationProperties
            {
                IsPersistent = rememberMe,
                ExpiresUtc = rememberMe ? DateTime.UtcNow.AddDays(14) : null
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                authProps
            );

            await _logService.InsertAsync(
                "Login",
                "User",
                $"{user.UserEmail} berhasil login",
                user.UserId ?? Guid.Empty
            );

            return RedirectToAction("Home", "Home");
        }
        #endregion

        #region Profile User
        public IActionResult Profile()
        {
            var userId = User.FindFirst("UserId")?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            var user = _context.MstUser
                .Where(x => x.UserId == Guid.Parse(userId))
                .FirstOrDefault();

            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }
        #endregion

        public IActionResult LogActivityUser()
        {
            return View();
        }

        #region Logout
        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();

            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            return RedirectToAction("Login", "Account");
        }
        #endregion
    }
}
