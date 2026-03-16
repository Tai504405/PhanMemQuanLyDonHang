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
    public partial class FormDanhSachHDN : Form
    {
        public FormDanhSachHDN()
        {
            InitializeComponent();
        }
        private string MaHD="";
        private void dtgrvHienThiListALLDH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormDanhSachHDN_Load(object sender, EventArgs e)
        {
            var listHDN = new BanQuanAoEntities().HoaDonNhap.ToList<HoaDonNhap>();
            var listHDNConvert = listHDN.Select(h =>   new {h.MaHDN,h.MaNCC,h.TenNguoiNhap,h.NgayNhap, h.TongTien}).ToList();
            dtgrvHienThiListALLDH.DataSource = listHDNConvert;
        }

        private void dtgrvHienThiListALLDH_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (dtgrvHienThiListALLDH.SelectedRows.Count > 0) // Kiểm tra xem có dòng đang được chọn không
            {
                DataGridViewRow selectedRow = dtgrvHienThiListALLDH.SelectedRows[0];

                MaHD = selectedRow.Cells[0].Value.ToString();//Lấy dữ liệu cột masp dòng đang chọn
                btnXemchitiet.Visible = true;
            }
           
        }

        private void btnXemchitiet_Click(object sender, EventArgs e)
        {
            HoaDonNhap hdn = new BanQuanAoEntities().HoaDonNhap.FirstOrDefault(h => h.MaHDN ==MaHD);
            List<ChiTietHDN> list = new BanQuanAoEntities().ChiTietHDN.Where(c => c.MaHDN ==MaHD).ToList<ChiTietHDN>();
            if (hdn != null && list.Count > 0)
            {
                FormChiTietHDN f = new FormChiTietHDN(hdn, list);
                f.Show();
            }
            else
            {
                MessageBox.Show("Không tìn thấy đơn hàng ");
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dtgrvHienThiListALLDH_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            dtgrvHienThiListALLDH.CurrentCell = null;
        }
    }
}
