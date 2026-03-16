using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyOrderTrackingApp
{
    public class ObjectSP
    {
        public ObjectSP()
        {
            
        }

        public ObjectSP(string maSP, int soluong)
        {
            MaSP = maSP;
            Soluong = soluong;
        }

        public ObjectSP(string maSP, string tenSP, int soluong, double giaSP, double thanhtien)
        {
            MaSP = maSP;
            TenSP = tenSP;
            Soluong = soluong;
            GiaSP = giaSP;
            Thanhtien = thanhtien;
        }
        public string MaSP { get; set; }
        public string TenSP { get; set; }
        public int Soluong { get; set; }
        public double GiaSP { get; set; }
        public double Thanhtien { get; set; }
    }
}
