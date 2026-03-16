using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.DataAcsess
{
    public class KhachHangDAL
    {
       BanQuanAoEntities db = new BanQuanAoEntities();
        public List<KhachHang> getALLKH()
        {
            return db.KhachHang.ToList<KhachHang>();
        }
        public bool Add(KhachHang KH)
        {
            db.KhachHang.Add(KH);

            return db.SaveChanges() > 0;
        }
        public bool Update(KhachHang khNew)
        {
            KhachHang khOld = db.KhachHang.FirstOrDefault(n => n.MaKH == khNew.MaKH);
            khOld.MaKH = khNew.MaKH;
            khOld.TenKH = khNew.TenKH;
            khOld.SDT= khNew.SDT;
            khOld.DiaChi= khNew.DiaChi;
            return db.SaveChanges() > 0;
        }
        public bool Delete(int MaKH)
        {
            KhachHang KH = db.KhachHang.FirstOrDefault(k => k.MaKH == MaKH);
            db.KhachHang.Remove(KH);
            return db.SaveChanges() > 0;
        }
        // Tìm kiếm khách hàng theo từ khóa
        public List<KhachHang> SearchKH(string keyword)
        {
            
            List<KhachHang> Search = db.KhachHang.Where(kh => kh.TenKH.ToLower().Contains(keyword) ||kh.SDT.Contains(keyword) ||kh.DiaChi.ToLower().Contains(keyword)).ToList();
            return Search;
        }
    }

}
