using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using BanTraSua.Models;

namespace BanTraSua.Controllers
{
    public class GioHangController : Controller
    {
        private Entities1 db = new Entities1();

        // Màn hình giỏ hàng
        public ActionResult GioHang()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            var gioHang = Session["GioHang"] as List<GioHang> ?? new List<GioHang>();
            ViewBag.TongTien = gioHang.Sum(m => m.ThanhTien);
            return View(gioHang);
        }

        // Thêm sản phẩm vào giỏ hàng
        public ActionResult ThemVaoGio(int? id)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            if (id == null)
                return RedirectToAction("DanhSach", "SanPham");

            var sanPham = db.Products.Find(id);
            if (sanPham == null)
                return HttpNotFound();

            var gioHang = Session["GioHang"] as List<GioHang> ?? new List<GioHang>();
            var mon = gioHang.FirstOrDefault(m => m.ProductId == sanPham.ProductId);

            if (mon != null)
            {
                mon.Quantity++;
            }
            else
            {
                gioHang.Add(new GioHang
                {
                    ProductId = sanPham.ProductId,
                    ProductName = sanPham.ProductName,
                    Price = sanPham.Price,
                    Quantity = 1
                });
            }

            Session["GioHang"] = gioHang;
            return RedirectToAction("GioHang");
        }

        // Gỡ bỏ từng sản phẩm ra khỏi giỏ hàng
        public ActionResult XoaKhoiGio(int? id)
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            if (id != null)
            {
                var gioHang = Session["GioHang"] as List<GioHang>;
                if (gioHang != null)
                {
                    var mon = gioHang.FirstOrDefault(m => m.ProductId == id.Value);
                    if (mon != null)
                    {
                        gioHang.Remove(mon);
                    }
                    Session["GioHang"] = gioHang;
                }
            }

            return RedirectToAction("GioHang");
        }

        // Thanh toán và lưu hóa đơn xuống SQL Server
        [HttpPost]
        public ActionResult ThanhToan()
        {
            if (Session["UserId"] == null)
                return RedirectToAction("DangNhap", "DangNhap");

            var gioHang = Session["GioHang"] as List<GioHang>;
            if (gioHang == null || !gioHang.Any())
                return RedirectToAction("GioHang");

            var hoaDon = new Order
            {
                UserId = (int)Session["UserId"],
                OrderDate = DateTime.Now,
                TotalAmount = gioHang.Sum(m => m.ThanhTien)
            };
            db.Orders.Add(hoaDon);
            db.SaveChanges();

            foreach (var mon in gioHang)
            {
                var chiTiet = new OrderDetail
                {
                    OrderId = hoaDon.OrderId,
                    ProductId = mon.ProductId,
                    Quantity = mon.Quantity,
                    Price = mon.Price
                };
                db.OrderDetails.Add(chiTiet);
            }
            db.SaveChanges();

            Session["GioHang"] = null;

            return RedirectToAction("HoaDon", "HoaDon", new { id = hoaDon.OrderId });
        }
    }
}