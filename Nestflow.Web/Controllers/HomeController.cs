using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Nestflow.Web.Models;

namespace Nestflow.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Saved()
    {
        // Kiểm tra phân quyền - chỉ tenant mới được truy cập
        ViewBag.RequireTenantRole = true;
        ViewData["Title"] = "Tin đã lưu";
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
