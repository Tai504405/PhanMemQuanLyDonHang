using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.DataAcsess
{
    public class HoaDonNhapDAL
    {
        BanQuanAoEntities db = new BanQuanAoEntities();
        KhoHangDAL dal = new KhoHangDAL();

        public List<HoaDonNhap> getListHDN()
        {
            return db.HoaDonNhap.ToList<HoaDonNhap>();
        }
        public List<ChiTietHDN> getChiTietHDN(string MaHD)
        {
            return db.ChiTietHDN.Where(c => c.MaHDN == MaHD).ToList<ChiTietHDN>();
        }
        public bool createHDN(HoaDonNhap hdn)
        {
            db.HoaDonNhap.Add(hdn);
            return db.SaveChanges() > 0;

        }
        public bool createCTHDN(ChiTietHDN ct)
        {

            try
            {
                var query = "INSERT INTO ChiTietHDN(MaHDN,MaSP,SoLuong,GiaNhap) VALUES (@MaHDN,@MaSP,@GiaNhap,@SoLuong)";

                var masp = new SqlParameter("@MaSP", ct.MaSP);
                var maHDN = new SqlParameter("@MaHDN", ct.MaHDN);
                var GiaNhap = new SqlParameter("@GiaNhap", ct.GiaNhap);
                var SoLuong = new SqlParameter("@SoLuong", ct.SoLuong);
                db.Database.ExecuteSqlCommand(query, maHDN, masp, GiaNhap, SoLuong);

                KhoHang spKhNew= new KhoHang();
                spKhNew.MaSP = ct.MaSP;
                spKhNew.soluongton = ct.SoLuong;
                spKhNew.giaNhap=ct.GiaNhap;
                spKhNew.ngayNhap=DateTime.Now;
                spKhNew.giaBan = ct.GiaNhap * 1.2;                
                return dal.addSPKhoHang(spKhNew); 
            }
            catch (Exception ex)
            {
                throw ex;
            }



        }


        public bool Delete(string MaHD)
        {
            HoaDonNhap hdn = db.HoaDonNhap.FirstOrDefault(s => s.MaHDN == MaHD);
            db.HoaDonNhap.Remove(hdn);
            return db.SaveChanges() > 0;
        }
    }
}
