using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;

namespace MyOrderTrackingApp.DataAcsess
{
    public class NhacungcapDAL
    {
       BanQuanAoEntities db = new BanQuanAoEntities();
        public List<NhaCungCap> list()
        {
            return db.NhaCungCap.ToList<NhaCungCap>();
        }
     
        public bool Add(NhaCungCap ncc)
        {

            db.NhaCungCap.Add(ncc);
            return db.SaveChanges()>0;

        }
        public bool Delete(int id)
        {
            NhaCungCap ncc = db.NhaCungCap.Find(id);
            db.NhaCungCap.Remove(ncc);
            return db.SaveChanges() > 0;

        }
        public bool Update(NhaCungCap NhaCCNew)
        {
            NhaCungCap nccTG = db.NhaCungCap.FirstOrDefault(p => p.MaNCC == NhaCCNew.MaNCC);
            if (nccTG != null)
            {
                nccTG.MaNCC=NhaCCNew.MaNCC;
                nccTG.TenNCC=NhaCCNew.TenNCC;
                nccTG.SoDienThoai=NhaCCNew.SoDienThoai;
                nccTG.Email=NhaCCNew.Email;
                return db.SaveChanges() > 0;

            }
            return false;
        }
       
    }
}
