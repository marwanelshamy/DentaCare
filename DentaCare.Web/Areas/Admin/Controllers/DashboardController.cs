using DentaCare.Web.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DentaCare.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Policy = Policies.StaffOnly)]
public class DashboardController : Controller
{
    public IActionResult Index() => View();
}