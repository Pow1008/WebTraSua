using System;

namespace BanTraSua.Models
{
    public class GioHang
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public decimal ThanhTien
        {
            get { return Price * Quantity; }
        }
    }
}