using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Shop.Models
{
    public class GioHang
    {
        MyDataDataContext data = new MyDataDataContext();
        public int maGiay { get; set; }
        [Display(Name = "Tên Giay")]
        public string tenGiay { get; set; }

        [Display(Name = "Ảnh bìa")]
        public string hinh { get; set; }

        [Display(Name = "Giá bán")]
        public Double giaban { get; set; }

        [Display(Name = "Số lượng")]
        public int iSoluong { get; set; }
        [Display(Name = "Thành tiền")]
        public Double dThanhTien// trả về thành viên của 1 món hàng theo số lượng, giá
        {
            get { return iSoluong * giaban; }
        }

        public GioHang(int id)// hàm khởi tạo giỏ hàng
        {
            maGiay = id;
            Giay Giay = data.ShopLaptops.Single(n => n.maGiay == maGiay);
            tenGiay = Giay.tenGiay;
            hinh = Giay.hinh;
            giaban = double.Parse(Giay.giaban.ToString());
            iSoluong = 1;

        }
    }
}