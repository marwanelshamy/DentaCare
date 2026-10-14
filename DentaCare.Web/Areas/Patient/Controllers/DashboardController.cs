using DentaCare.Web.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentaCare.Web.Areas.PatientPortal.Controllers;

[Area("Patient")]
[Authorize(Policy = Policies.PatientOnly)]
public class DashboardController : Controller
{
    public IActionResult Index() => View();
}