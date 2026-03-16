using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MyOrderTrackingApp.Business;
using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;

namespace MyOrderTrackingApp.View
{
    public partial class FormSanPham : Form
    {
        SanPhamBUS ql = new SanPhamBUS();

        List<SanPham> listSP;


        public FormSanPham()
        {

            InitializeComponent();
        }
        public void LoadTheLoai()
        {
            TheLoai_BUS tl=new TheLoai_BUS();
            var list=tl.GetList();
            foreach(var t in list)
            {
                cbbTheloai.Items.Add(t.tenloai);

            }    
            

        }

        private void FormSanPham_Load(object sender, EventArgs e)
        {

            LoadDataGridView();
            LoadTheLoai();
        }
        public dynamic GetListSP()
        {
            listSP = ql.GetListSP().ToList();
            var ListSPNew = listSP.Select(p => new { p.MaSP, p.HangSP, p.TenSP, p.TheLoai, p.XuatXu,p.ChatLieu, p.MauSac }).ToList();
            return ListSPNew;

        }
        public void LoadDataGridView()
        {
            dtgrvHienThiListSP.DataSource = GetListSP();
        }
        public bool CheckTextBox()
        {
            if (txtMaSP.Text != "" &&

                 cbbHangSP.Text != "  Chọn thương hiệu" &&
                  cbbXuatxu.Text != "  Chọn xuất xứ" &&
                  cbbTheloai.Text != "Chọn thể loại" &&
                  txtMauSac.Text != ""&&
                  txtChatlieu.Text!="")
            {
                return true;
            }
            return false;
        }
        public SanPham ObjectSP()
        {
            SanPham sp = new SanPham();
            if (CheckTextBox())
            {
                sp.MaSP = txtMaSP.Text;
                sp.MauSac = txtMauSac.Text;
                sp.ChatLieu=txtChatlieu.Text;
                sp.XuatXu = cbbXuatxu.Text;
                sp.TheLoai = cbbTheloai.Text;
                sp.HangSP = cbbHangSP.Text;
                sp.TenSP = txtTenSP.Text;
                return sp;
            }
            else
            {
                sp = null;
                return sp;
            }

        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {


        }

        private void comboBox2_Enter(object sender, EventArgs e)
        {
            if (cbbHangSP.Text == "  Chọn thương hiệu")
            {
                cbbHangSP.ForeColor = Color.Black;
            }
        }

        private void cbbHangSP_Leave(object sender, EventArgs e)
        {
            if (cbbHangSP.Text == "  Chọn thương hiệu")
            {
                cbbHangSP.ForeColor = Color.Gray;
            }
        }

        private void cbbHangSP_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void comboBox3_Enter(object sender, EventArgs e)
        {
            if (cbbTheloai.Text == "  Chọn thể loại")
            {
                cbbTheloai.ForeColor = Color.Black;
            }
        }

        private void cbbTheloai_Leave(object sender, EventArgs e)
        {
            if (cbbTheloai.Text == "  Chọn thể loại")
            {
                cbbTheloai.ForeColor = Color.Gray;
            }
        }

        private void cbbXuatxu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbbXuatxu_Enter(object sender, EventArgs e)
        {
            if (cbbXuatxu.Text == "  Chọn xuất xứ")
            {
                cbbXuatxu.ForeColor = Color.Black;
            }
        }

        private void cbbXuatxu_Leave(object sender, EventArgs e)
        {
            if (cbbXuatxu.Text == "  Chọn xuất xứ")
            {
                cbbXuatxu.ForeColor = Color.Gray;
            }
        }

        private void cbbNCC_Enter(object sender, EventArgs e)
        {

        }

        private void cbbNCC_Leave(object sender, EventArgs e)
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
                txtTimKiem.ForeColor = Color.DarkGray;

            }
        }

        private void txtMaSP_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnAddNV_Click(object sender, EventArgs e)
        {

            if (ObjectSP() != null)
            {
                SanPham a = ObjectSP();

                if (ql.AddSP(a))
                {
                    listSP.Add(a);
                    LoadDataGridView();
                    MessageBox.Show("Thêm sản phẩm thành công !");
                }
                else
                {
                    MessageBox.Show("Mã sản phẩm này đã tồn tại !");
                }




            }
            else
            {
                MessageBox.Show("Vui lòng nhập đầy đủ dữ liệu !");
            }

        }
        private void btnDeleteNV_Click(object sender, EventArgs e)
        {
            if (txtMaSP.Text != "")
            {

                if (ql.DeleteSP(ObjectSP().MaSP))
                {
                    listSP.Remove(ObjectSP());
                    LoadDataGridView();
                    MessageBox.Show("Xóa sản phẩm thành công !");

                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm cần xóa !");
                }



            }
            else
            {

                MessageBox.Show("Vui lòng nhập mã sản phẩm cần xóa !");
            }

        }

        private void btnReplaceNV_Click(object sender, EventArgs e)
        {
            try
            {
                if (ObjectSP() != null)
                {
                    if (ql.ReplaceSP(ObjectSP()))
                    {
                        LoadDataGridView();
                        MessageBox.Show("Sửa sản phẩm thành công !");
                    }
                    else
                    {
                        MessageBox.Show("Sản phẩm này không tồn tại !");
                    }

                }

                else
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin của 1 sản phẩm !");
                }
            }
            catch
            {
                MessageBox.Show("Có lỗi khi sửa sản phẩm !");
            }
        }



        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTimkiem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtTimKiem.Text != "")
                {
                    List<SanPham> list = ql.searchSP(txtTimKiem.Text);
                    if (list.Count > 0)
                    {
                        var listTG = list.Select(p => new { p.MaSP, p.HangSP, p.TenSP, p.TheLoai, p.XuatXu, p.MauSac, p.ChatLieu});
                        dtgrvHienThiListSP.DataSource = listTG.ToList();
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

        private void dtgrvHienThiListSP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtMaSP.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[0].Value.ToString();
                cbbHangSP.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtTenSP.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[2].Value.ToString();
                cbbTheloai.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[3].Value.ToString();
                cbbXuatxu.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[4].Value.ToString();
                txtChatlieu.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[5].Value.ToString();

                txtMauSac.Text = dtgrvHienThiListSP.Rows[e.RowIndex].Cells[6].Value.ToString();

            }
            catch
            {
                MessageBox.Show("Có lỗi khi thực hiện chức năng này !");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaSP.Text = "";

            cbbHangSP.Text = "  Chọn thương hiệu";
            cbbXuatxu.Text = "  Chọn xuất xứ";
            cbbTheloai.Text = "Chọn thể loại";
            txtMauSac.Text = "";
            LoadDataGridView();
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {
            txtMaSP.Text = "";

            cbbHangSP.Text = "  Chọn thương hiệu";
            cbbXuatxu.Text = "  Chọn xuất xứ";
            cbbTheloai.Text = "Chọn thể loại";
            txtMauSac.Text = "";
            LoadDataGridView();
        }

        private void dtgrvHienThiListSP_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSP.CurrentCell = null;
        }

        private void dtgrvHienThiListSP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
