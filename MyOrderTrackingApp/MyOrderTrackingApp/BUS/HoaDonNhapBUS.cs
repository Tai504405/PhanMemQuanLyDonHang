using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyOrderTrackingApp.Business
{
    public class HoaDonNhapBUS
    {
        private HoaDonNhapDAL DAL;
        public HoaDonNhapBUS()
        {
            DAL = new HoaDonNhapDAL();
        }
        public List<HoaDonNhap> getListHDN()
        {
            return DAL.getListHDN();
        }
        public List<ChiTietHDN> getChiTietHDN(string MaHD)
        {
            return DAL.getChiTietHDN(MaHD);
        }
        public bool AddHDN(HoaDonNhap hdn)
        {
            return DAL.createHDN(hdn);
        }
        public bool AddCTHDN(ChiTietHDN hdn)
        {
            return DAL.createCTHDN(hdn);
        }
        public bool Delete(string MaHD)
        {
            return DAL.Delete(MaHD);
        }

    }
}
