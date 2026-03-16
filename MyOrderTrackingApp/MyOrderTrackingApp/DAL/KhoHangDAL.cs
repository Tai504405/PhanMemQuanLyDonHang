using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.DataAcsess
{
    public class KhoHangDAL
    {
        BanQuanAoEntities db=new BanQuanAoEntities();
        public List<KhoHang> getALLKH()
        {
           return db.KhoHang.ToList<KhoHang>();
        }
        public bool checkTonKho(string MaSP,int soluongmua)
        {
            KhoHang spkh=db.KhoHang.FirstOrDefault(s=>s.MaSP==MaSP);
            if(spkh.soluongton>=soluongmua)
            {
                return true;
            }
            return false;
        }
        public bool addSPKhoHang(KhoHang spKhoNew)
        {
            KhoHang spKhoOld = db.KhoHang.FirstOrDefault(s => s.MaSP == spKhoNew.MaSP);
            if(spKhoOld!=null)
            {
               return updateSPKho(spKhoOld, spKhoNew);
            }
            else
            {
                db.KhoHang.Add(spKhoNew);
                return db.SaveChanges() > 0;
            }

        }
        public bool updateSPKho(KhoHang spKhoOld , KhoHang spKhoNew)
        {
            spKhoOld.soluongton += spKhoNew.soluongton;
            spKhoOld.giaNhap = spKhoNew.giaNhap;
            spKhoOld.ngayNhap=DateTime.Now;
            spKhoOld.giaBan = spKhoNew.giaBan;
            return db.SaveChanges() > 0;
        }

        public void GiamSLTonKho(string maSP,int soluongmua)
        {
            KhoHang spKhoOld = db.KhoHang.FirstOrDefault(s => s.MaSP == maSP);
            if(spKhoOld!=null)
            {
                spKhoOld.soluongton-=soluongmua;
                db.SaveChanges();
            }
        }
    }
}
