using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyOrderTrackingApp.View
{
    public partial class FormChiTietHDN : Form
    {
        private HoaDonNhap hdn;
        private List<ChiTietHDN> listCTHDN;
        public FormChiTietHDN(HoaDonNhap hdn,List<ChiTietHDN> listCTHDN)
        {
            InitializeComponent();
            this.hdn = hdn;
            this.listCTHDN = listCTHDN;

        }

        private void FormChiTietHDN_Load(object sender, EventArgs e)
        {
            lblMaHD.Text = hdn.MaHDN.ToString();
            lblNCC.Text = hdn.MaNCC.ToString();
            lblTenKH.Text = hdn.TenNguoiNhap.ToString();
            lblGhiChu.Text = hdn.GhiChu.ToString();            
            lblNgaymua.Text = hdn.NgayNhap.ToString();
            double thanhtien =(double) listCTHDN.Sum(S => S.SoLuong * S.GiaNhap);
            lblTong.Text = thanhtien.ToString("#,##0") + " VNĐ"; ;
            foreach (var i in listCTHDN)
            {
                dtgrvHienThiListSPChon.Rows.Add(i.MaSP, i.SoLuong, i.GiaNhap, (i.GiaNhap*i.SoLuong)?.ToString("#,##0") + " VNĐ");



            }
        }
    }
}
