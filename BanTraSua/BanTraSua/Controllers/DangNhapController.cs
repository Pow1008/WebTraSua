using System.Linq;
using System.Web.Mvc;
using BanTraSua.Models;

namespace BanTraSua.Controllers
{
    public class DangNhapController : Controller
    {
        private Entities1 db = new Entities1    ();

        // Màn hình Đăng nhập
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(string username, string password)
        {
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                Session["UserId"] = user.UserId;
                Session["FullName"] = user.FullName;
                return RedirectToAction("DanhSach", "SanPham");
            }

            ViewBag.ThongBaoLoi = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        // Xử lý Đăng xuất
        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("DangNhap");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}