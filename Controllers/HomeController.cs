using Microsoft.AspNetCore.Mvc;

namespace ExamWeb.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // TODO: Thêm logic lấy products từ database sau
        return View();
    }

    public IActionResult ProductsByColor(string colorCode)
    {
        // TODO: Thêm logic lọc products theo màu sau
        return PartialView("_ProductListPartial");
    }

    [HttpPost]
    public IActionResult DeleteProduct(string maSp)
    {
        // TODO: Thêm logic xóa product sau
        return Json(new { success = false, message = "Chức năng tạm thời chưa kết nối database." });
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }
}
