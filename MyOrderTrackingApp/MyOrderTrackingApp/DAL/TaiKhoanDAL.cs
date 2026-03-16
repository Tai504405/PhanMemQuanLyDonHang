using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.DataAcsess
{
    public class TaiKhoanDAL
    {
       BanQuanAoEntities db = new BanQuanAoEntities();
        public void AddTaiKhoan(TaiKhoan taiKhoan)
        {
            db.TaiKhoan.Add(taiKhoan);
            db.SaveChanges();
        }
        
        public void DeleteTaiKhoan(TaiKhoan taiKhoan)
        {
            db.TaiKhoan.Remove(taiKhoan);
            db.SaveChanges();
        }
        public void Doimatkhau(TaiKhoan taiKhoan, string mknew)
        {
            taiKhoan.MatKhau = mknew;
            db.SaveChanges();
        }
        public TaiKhoan TimkiemTK(string tentk)
        {
            return db.TaiKhoan.FirstOrDefault(s=>s.TaiKhoan1== tentk);
        }

    }
}
