using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyOrderTrackingApp.Business
{
    public class KhachHangBUS
    {
        KhachHangDAL _dal;
        public KhachHangBUS()
        {
            _dal = new KhachHangDAL();
        }
        public List<KhachHang> getALLKH()
        {
            return _dal.getALLKH();
        }
        public bool Add(KhachHang KH)
        {
          
            return _dal.Add(KH);
        }
        public bool Update(KhachHang khNew)
        {
           
            return _dal.Update(khNew);
        }
        public bool Delete(int MaKH)
        {
           return _dal.Delete(MaKH);
        }
        public List<KhachHang> SearchKH(string keyword) { return _dal.SearchKH(keyword); }
    }
}
