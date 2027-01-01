using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.Api.Interfaces;
using AgriConnect.Api.ViewModels;
using AgriConnect.Api.Enums;
using AgriConnect.Api.Middleware;

namespace AgriConnect.Api.Controllers;

// Small base class so every member's controller handles errors the same way
public abstract class AppController : Controller
{
    protected async Task<IActionResult> Run(Func<Task> work, string success, IActionResult next)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            return next;
        }
        try
        {
            await work();
            TempData["Success"] = success;
        }
        catch (AppException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (DbUpdateException)
        {
            TempData["Error"] = "The change could not be saved. Please try again.";
        }
        return next;
    }

    protected IActionResult ToAdminDashboard() => RedirectToAction("Dashboard", "AdminPortal");
    protected IActionResult ToFarmerDashboard() => RedirectToAction("Dashboard", "FarmerPortal");
}
