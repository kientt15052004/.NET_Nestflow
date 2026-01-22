using Microsoft.AspNetCore.Mvc;

namespace Nestflow.Web.Controllers;

public class RoomController : Controller
{
    public IActionResult Detail(int id)
    {
        ViewData["Title"] = "Chi tiết phòng trọ";
        ViewBag.RoomId = id;
        return View();
    }

    public IActionResult Contact(int id)
    {
        ViewData["Title"] = "Liên hệ chủ trọ";
        ViewBag.RoomId = id;
        return View();
    }
}