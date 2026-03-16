using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;

namespace MyOrderTrackingApp.DataAcsess
{
    public class SanPhamDAL
    {
       BanQuanAoEntities db = new BanQuanAoEntities();
        public List<SanPham> GetListSP()
        {
            return db.SanPham.ToList<SanPham>();
        }
       
        public void Add(SanPham sp)
        {
            db.SanPham.Add(sp);
            db.SaveChanges();
        }
        public void Delete(SanPham sp)
        {
            db.SanPham.Remove(sp);
            db.SaveChanges();
        }
        public void Replace(SanPham spnew)
        {
            SanPham spOld = db.SanPham.FirstOrDefault(s => s.MaSP == spnew.MaSP);
            if (spOld != null)
            {
                spOld.MaSP = spnew.MaSP;
              
                spOld.TenSP = spnew.TenSP;
                spOld.TheLoai = spnew.TheLoai;
                spOld.HangSP = spnew.HangSP;
                spOld.XuatXu = spnew.XuatXu;
                spOld.ChatLieu = spnew.ChatLieu;
                spOld.MauSac=spnew.MauSac;
                db.SaveChanges();
            }
        }
        public List<SanPham> searchSP(string Keyword)
        {
            List<SanPham> search = db.SanPham.Where(s => s.MaSP.Contains(Keyword) ||  s.TenSP.Contains(Keyword) || s.XuatXu.Contains(Keyword)).ToList();
            return search;
        }

    }
}
