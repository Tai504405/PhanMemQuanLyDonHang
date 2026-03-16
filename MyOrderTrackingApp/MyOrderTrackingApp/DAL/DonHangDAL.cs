using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.DataAcsess
{
    public class DonHangDAL
    {
       BanQuanAoEntities db=new BanQuanAoEntities();
        KhoHangDAL dal = new KhoHangDAL();
        public List<DonHang> GetDonHangs ()
        {
            return db.DonHang.ToList<DonHang>();
        }
        public bool KiemTraKhoaNgoai(string maDH)
        {
            bool KetQua = db.ChiTietDonHang.Any(o => o.MaDH == maDH);
            return KetQua;
        }
        public DonHang GetThongTin1Donhang(string MaDH)
        {
            DonHang DHTG = db.DonHang.FirstOrDefault(s => s.MaDH == MaDH);
            return DHTG;
        }

        public void AddDH(DonHang dh)
        {
            dh.TrangThai = 0;
            dh.GhiChu = "Đơn hàng đang chờ xử lý";
            db.DonHang.Add(dh);
            db.SaveChanges();
        }
        public void DeleteDH(DonHang dh)
        {            
            db.DonHang.Remove(dh);
            db.SaveChanges();
        }

        
        //Thao tác với Chitietdonhang
        public void AddCTDH(ChiTietDonHang dh)
        {
            db.ChiTietDonHang.Add(dh);
            dal.GiamSLTonKho(dh.MaSP, (int)dh.SoLuong);
            db.SaveChanges();
        }
        public void DeleteCTDH(string Madh)
        {
            var ctdhList = db.ChiTietDonHang.Where(ctdh => ctdh.MaDH == Madh).ToList();
            db.ChiTietDonHang.RemoveRange(ctdhList);
            db.SaveChanges();
        }
        public List<ObjectSP> GetListSPmua(string MaDH)
        {
            var Ketqua = from dhct in db.ChiTietDonHang
                         join sp in db.SanPham on dhct.MaSP equals sp.MaSP
                         join kh in db.KhoHang on sp.MaSP equals kh.MaSP
                         where dhct.MaDH == MaDH
                         select new ObjectSP
                         {
                             MaSP = dhct.MaSP,
                             TenSP = sp.TenSP,
                             Soluong = (int)dhct.SoLuong,
                             GiaSP = (double)kh.giaBan,
                             Thanhtien = (double)dhct.DonGia,

                         };
            return Ketqua.ToList();
        }


    }
}
