using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyOrderTrackingApp.Business
{
    public class KhoHang_BUS
    { 
        private KhoHangDAL dal=new KhoHangDAL();
        public List<KhoHang> getALLKH()
        {
            return dal.getALLKH();
        }
        public bool checkSLTon(string maSP,int soluongmua)
        {
            return dal.checkTonKho(maSP,soluongmua);
        }

    }
}
