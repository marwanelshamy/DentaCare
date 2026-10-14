using DentaCare.Web.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentaCare.Web.Areas.DoctorPortal.Controllers;

[Area("Doctor")]
[Authorize(Policy = Policies.DoctorOnly)]

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}