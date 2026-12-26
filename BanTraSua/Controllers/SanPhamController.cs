using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BanTraSua.Models;

namespace BanTraSua.Controllers
{
    public class SanPhamController : Controller
    {
        private Entities1 db = new Entities1();

        private int LaySoLuongGio()
        {
            var gioHang = Session["GioHang"] as List<GioHang>;
            return gioHang != null ? gioHang.Sum(m => m.Quantity) : 0;
        }

        // Màn hình danh sách sản phẩm
        public ActionResult DanhSach()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            var dsSanPham = db.Products.ToList();
            ViewBag.SoLuongGio = LaySoLuongGio();
            return View(dsSanPham);
        }

        // Màn hình chi tiết sản phẩm
        public ActionResult ChiTiet(int? id)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            if (id == null)
                return RedirectToAction("DanhSach");

            var sanPham = db.Products.Find(id);
            if (sanPham == null)
                return HttpNotFound();

            ViewBag.SoLuongGio = LaySoLuongGio();
            return View(sanPham);
        }
    }
}