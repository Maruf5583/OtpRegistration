using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using OtpRegistration.Models.ViewModels;
using OtpRegistration.Services.Interfaces;
using OtpRegistration.Web.Models.Entities;
using OtpRegistration.Web.Models.ViewModels;
using OtpRegistration.Web.Services.Interfaces;
using System.Security.Claims;

namespace OtpRegistration.Web.Controllers;

public class AuthController : Controller
{
    private readonly IUserService _userService;
    private readonly IOtpService  _otpService;
    private readonly ISmsService  _smsService;

    public AuthController(IUserService userService, IOtpService otpService, ISmsService smsService)
    {
        _userService = userService;
        _otpService  = otpService;
        _smsService  = smsService;
    }

    // ═══════════════════════════════════════════════════════════
    //  REGISTER
    // ═══════════════════════════════════════════════════════════

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Dashboard", "Home");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, message, userId) = await _userService.RegisterAsync(
            model.FullName, model.Email, model.PhoneNumber, model.Password);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        // OTP generate করো এবং FakeSmsService দিয়ে Console এ দেখাও
        var otp = await _otpService.GenerateAndSaveOtpAsync(
            model.PhoneNumber, OtpPurpose.Registration, userId);

        await _smsService.SendSmsAsync(
            model.PhoneNumber,
            $"Your registration OTP is: {otp}. Valid for 5 minutes.");

        TempData["Phone"]   = model.PhoneNumber;
        TempData["Purpose"] = OtpPurpose.Registration.ToString();
        TempData["Info"]    = $"OTP sent to {model.PhoneNumber}. Check your console.";

        return RedirectToAction(nameof(VerifyOtp));
    }

    // ═══════════════════════════════════════════════════════════
    //  LOGIN
    // ═══════════════════════════════════════════════════════════

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Dashboard", "Home");
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, message, userId) = await _userService.ValidateLoginAsync(
            model.PhoneNumber, model.Password);

        if (!success)
        {
            ModelState.AddModelError(string.Empty, message);
            return View(model);
        }

        // OTP generate করো এবং FakeSmsService দিয়ে Console এ দেখাও
        var otp = await _otpService.GenerateAndSaveOtpAsync(
            model.PhoneNumber, OtpPurpose.Login, userId);

        await _smsService.SendSmsAsync(
            model.PhoneNumber,
            $"Your login OTP is: {otp}. Valid for 5 minutes.");

        TempData["Phone"]   = model.PhoneNumber;
        TempData["Purpose"] = OtpPurpose.Login.ToString();
        TempData["Info"]    = $"OTP sent to {model.PhoneNumber}. Check your console.";

        return RedirectToAction(nameof(VerifyOtp));
    }

    // ═══════════════════════════════════════════════════════════
    //  VERIFY OTP  (Registration + Login দুটোর জন্যই shared)
    // ═══════════════════════════════════════════════════════════

    [HttpGet]
    public IActionResult VerifyOtp()
    {
        var phone   = TempData["Phone"]?.ToString();
        var purpose = TempData["Purpose"]?.ToString();

        if (string.IsNullOrEmpty(phone))
            return RedirectToAction(nameof(Login));

        // Redirect এর পরেও TempData জীবিত রাখো
        TempData.Keep("Phone");
        TempData.Keep("Purpose");

        ViewBag.Info = TempData["Info"];

        return View(new VerifyOtpViewModel
        {
            PhoneNumber = phone,
            Purpose     = purpose ?? string.Empty
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VerifyOtp(VerifyOtpViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var purpose = Enum.TryParse<OtpPurpose>(model.Purpose, out var p)
            ? p : OtpPurpose.Login;

        var isValid = await _otpService.VerifyOtpAsync(
            model.PhoneNumber, model.OtpCode, purpose);

        if (!isValid)
        {
            ModelState.AddModelError(string.Empty,
                "Invalid or expired OTP. Please try again.");
            return View(model);
        }

        var user = await _userService.GetByPhoneAsync(model.PhoneNumber);
        if (user is null)
        {
            ModelState.AddModelError(string.Empty, "User not found.");
            return View(model);
        }

        // Registration হলে verified mark করো
        if (purpose == OtpPurpose.Registration)
            await _userService.MarkVerifiedAsync(user.Id);

        // Cookie দিয়ে sign in করো
        await SignInUserAsync(user);

        return RedirectToAction("Dashboard", "Home");
    }

    // ═══════════════════════════════════════════════════════════
    //  RESEND OTP
    // ═══════════════════════════════════════════════════════════

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResendOtp(string phoneNumber, string purpose)
    {
        var user = await _userService.GetByPhoneAsync(phoneNumber);
        if (user is null) return RedirectToAction(nameof(Login));

        var otpPurpose = Enum.TryParse<OtpPurpose>(purpose, out var p)
            ? p : OtpPurpose.Login;

        var otp = await _otpService.GenerateAndSaveOtpAsync(
            phoneNumber, otpPurpose, user.Id);

        await _smsService.SendSmsAsync(
            phoneNumber,
            $"Your new OTP is: {otp}. Valid for 5 minutes.");

        TempData["Phone"]   = phoneNumber;
        TempData["Purpose"] = purpose;
        TempData["Info"]    = "New OTP sent! Check your console.";

        return RedirectToAction(nameof(VerifyOtp));
    }

    // ═══════════════════════════════════════════════════════════
    //  LOGOUT
    // ═══════════════════════════════════════════════════════════

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    // ═══════════════════════════════════════════════════════════
    //  PRIVATE HELPER
    // ═══════════════════════════════════════════════════════════

    private async Task SignInUserAsync(Models.Entities.User user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name,           user.FullName),
            new(ClaimTypes.Email,          user.Email),
            new(ClaimTypes.MobilePhone,    user.PhoneNumber)
        };

        var identity  = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }
}