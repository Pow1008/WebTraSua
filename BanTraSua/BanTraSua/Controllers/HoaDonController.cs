using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using BanTraSua.Models;

namespace BanTraSua.Controllers
{
    public class HoaDonController : Controller
    {
        private Entities1 db = new Entities1();

        // Màn hình hóa đơn sau khi thanh toán
        public ActionResult HoaDon(int? id)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            if (id == null)
                return RedirectToAction("DanhSach", "SanPham");

            int userId = (int)Session["UserId"];
            var hoaDon = db.Orders.FirstOrDefault(o => o.OrderId == id.Value && o.UserId == userId);
            if (hoaDon == null)
                return HttpNotFound();

            var chiTietHoaDon = db.OrderDetails
                .Include(d => d.Product)
                .Where(d => d.OrderId == hoaDon.OrderId)
                .ToList();

            ViewBag.HoaDon = hoaDon;
            return View(chiTietHoaDon);
        }
    }
}