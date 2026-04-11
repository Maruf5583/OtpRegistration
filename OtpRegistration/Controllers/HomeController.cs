using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace OtpRegistration.Web.Controllers;

public class HomeController : Controller
{
    [Authorize]
    public IActionResult Dashboard()
    {
        ViewBag.UserName = User.FindFirst(ClaimTypes.Name)?.Value;
        ViewBag.Email = User.FindFirst(ClaimTypes.Email)?.Value;
        ViewBag.Phone = User.FindFirst(ClaimTypes.MobilePhone)?.Value;
        return View();
    }
}