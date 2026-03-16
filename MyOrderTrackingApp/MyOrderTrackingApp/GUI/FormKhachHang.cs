using MyOrderTrackingApp.Business;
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
    public partial class FormKhachHang : Form
    {
        private KhachHangBUS bus;
        public FormKhachHang()
        {
            InitializeComponent();
            bus = new KhachHangBUS();
        }

        public void LoadKhachHang()
        {
            var data=bus.getALLKH().Select(k => new { k.MaKH, k.TenKH, k.SDT, k.DiaChi }).ToList();
            dtgrvHienThiListKH.DataSource = data;
        }

        public void Reset()
        {
            txtMaKH.Text = "";
            txtName.Text = "";
            txtDiaChi.Text = "";
            txtSDT.Text = "";
            LoadKhachHang();
        }

        public KhachHang getDataTextBox()
        {
            if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtSDT.Text) || string.IsNullOrEmpty(txtDiaChi.Text))
            {
                return null;
            }
            else
            {
                KhachHang kh = new KhachHang();
                kh.MaKH = string.IsNullOrEmpty(txtMaKH.Text) ? 1 : int.Parse(txtMaKH.Text);
                kh.TenKH = txtName.Text;
                kh.SDT = txtSDT.Text;
                kh.DiaChi = txtDiaChi.Text;
                return kh;
            }

        }
        private void btnAddNV_Click(object sender, EventArgs e)
        {
            KhachHang khNew = getDataTextBox();
            if (khNew == null)
            {
                MessageBox.Show("Cần nhập đầy đủ dữ liệu khi thêm ");
            }
            else
            {
                if (bus.Add(khNew))
                {
                    MessageBox.Show("Thêm thành công khách hàng ");
                    LoadKhachHang();
                }
                else
                {
                    MessageBox.Show("Có lỗi khi thêm khách hàng hãy thử lại  ");
                }
            }
        }

        private void btnReplaceNV_Click(object sender, EventArgs e)
        {
            KhachHang khNew = getDataTextBox();
            if (khNew == null)
            {
                MessageBox.Show("Cần nhập đầy đủ dữ liệu để sửa");
            }
            else
            {
                if (bus.Update(khNew))
                {
                    MessageBox.Show("Sửa thành công khách hàng ");
                    LoadKhachHang();
                }
                else
                {
                    MessageBox.Show("Có lỗi khi sửa khách hàng hãy chọn lại khách hàng cần sửa  ");
                }
            }

        }

        private void dtgrvHienThiListNV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtMaKH.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtName.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtSDT.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtDiaChi.Text = dtgrvHienThiListKH.Rows[e.RowIndex].Cells[3].Value.ToString();
               
            }
            catch
            {
                MessageBox.Show("Có lỗi khi thực hiện chức năng này !");
            }
        }

        private void btnDeleteNV_Click(object sender, EventArgs e)
        {
            KhachHang khNew = getDataTextBox();
            if (khNew == null)
            {
                MessageBox.Show("Cần nhập khách hàng cần xóa");
            }
            else
            {
                if (bus.Delete(khNew.MaKH))
                {
                    MessageBox.Show("Xóa thành công khách hàng ");
                    LoadKhachHang();
                }
                else
                {
                    MessageBox.Show("Có lỗi khi xóa khách hàng hãy thử lại  ");
                }
            }
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            LoadKhachHang();
        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            XuatExcel xuatExcel = new XuatExcel();
            string[] tieudecolumn = { "Mã KH", "Tên khách hàng ", "SĐT", "Địa chỉ"};
            xuatExcel.ExportToExcel(dtgrvHienThiListKH, "Danh Sách Khách Hàng", tieudecolumn, "danhsachkhachhang.xlsx");
        }

        private void dtgrvHienThiListKH_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            dtgrvHienThiListKH.CurrentCell = null;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtTimKiem_Enter(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "    Tìm kiếm")
            {

                txtTimKiem.Text = "";
                txtTimKiem.ForeColor = Color.Black;
            }
        }

        private void txtTimKiem_Leave(object sender, EventArgs e)
        {
            if (txtTimKiem.Text == "")
            {

                txtTimKiem.Text = "    Tìm kiếm";
                txtTimKiem.ForeColor = SystemColors.ScrollBar;
            }
        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTimKiem.Text != "")
                {
                    List<KhachHang> list = bus.SearchKH(txtTimKiem.Text);
                    if (list.Count > 0)
                    {
                        var listTG = list.Select(kh => new  {  kh.MaKH, kh.TenKH, kh.SDT, kh.DiaChi});
                        dtgrvHienThiListKH.DataSource = listTG.ToList();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy sản phẩm nào !");
                    }
                }
                else
                {
                    MessageBox.Show("Hãy nhập từ khóa để tìm kiếm !");
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi khi tìm kiếm sản phẩm !");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {

            Reset();
        }
    }

}
