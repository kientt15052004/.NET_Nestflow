using Microsoft.AspNetCore.Mvc;

namespace Nestflow.Web.Controllers;

public class LandlordController : Controller
{
    // Kiểm tra phân quyền - chỉ landlord và admin mới được truy cập
    private bool CheckLandlordAccess()
    {
        // Trong thực tế, kiểm tra từ session hoặc authentication
        // Ở đây dùng ViewBag để truyền thông tin cho JavaScript
        ViewBag.RequireLandlordRole = true;
        return true; // Tạm thời cho phép, JavaScript sẽ kiểm tra
    }

    public IActionResult Dashboard()
    {
        CheckLandlordAccess();
        ViewData["Title"] = "Quản lý trọ của bạn";
        return View();
    }

    public IActionResult Rooms()
    {
        ViewData["Title"] = "Quản lý phòng trọ";
        return View();
    }

    public IActionResult Posts()
    {
        ViewData["Title"] = "Quản lý tin đăng";
        return View();
    }

    public IActionResult Tenants()
    {
        ViewData["Title"] = "Quản lý người thuê";
        return View();
    }

    public IActionResult Contracts()
    {
        ViewData["Title"] = "Hợp đồng & thanh toán";
        return View();
    }

    public IActionResult Packages()
    {
        ViewData["Title"] = "Gói đăng tin";
        return View();
    }

    public IActionResult Notifications()
    {
        ViewData["Title"] = "Thông báo";
        return View();
    }
}