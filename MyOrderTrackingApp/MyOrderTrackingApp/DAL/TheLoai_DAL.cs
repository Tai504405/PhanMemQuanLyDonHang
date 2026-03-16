using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.DataAcsess
{
    public class TheLoai_DAL
    {
       BanQuanAoEntities db = new BanQuanAoEntities();
        public List<TheLoai> list()
        {
            return db.TheLoai.ToList<TheLoai>();
        }

        public bool Add(TheLoai ncc)
        {

            db.TheLoai.Add(ncc);
            return db.SaveChanges() > 0;

        }
        public bool Delete(string id)
        {
            TheLoai ncc = db.TheLoai.Find(id);
            db.TheLoai.Remove(ncc);
            return db.SaveChanges() > 0;

        }
        public bool Update(TheLoai TheLoaiNew)
        {
            TheLoai TG = db.TheLoai.FirstOrDefault(p => p.maloai == TheLoaiNew.maloai);
            if (TG != null)
            {
                TG.maloai = TheLoaiNew.maloai;
                TG.tenloai = TheLoaiNew.tenloai;
                TG.ghichu = TheLoaiNew.ghichu;

                return db.SaveChanges() > 0;

            }
            return false;
        }
    }
}
