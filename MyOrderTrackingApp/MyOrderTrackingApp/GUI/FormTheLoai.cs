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
    public partial class FormTheLoai : Form
    {
        TheLoai_BUS _BUS = new TheLoai_BUS();
        public FormTheLoai()
        {
            InitializeComponent();
           

        }

        public TheLoai getData()
        {
            if (string.IsNullOrEmpty(txtTenLoai.Text) && string.IsNullOrEmpty(txtGhichu.Text))
            {
                MessageBox.Show("Cần chọn đầy đủ thông tin trường cần thực hiện !");

                return null;
            }
            else
            {
                string MaLoai = "LS_" + new Random().Next(1, 100000);


                return new TheLoai
                {
                    maloai = !string.IsNullOrEmpty(txtMaLoai.Text) ? txtMaLoai.Text : MaLoai,
                    tenloai = txtTenLoai.Text,
                    ghichu = txtGhichu.Text

                };
            }
        }
        public void LoadDataGridView()
        {
            var data = _BUS.GetList().ToList();
            var dataConvert= data.Select(t => new { t.maloai, t.tenloai, t.ghichu }).ToList();
            dtgrvHienThiListTL.DataSource = null;
            dtgrvHienThiListTL.DataSource = dataConvert;
            try
            {

            }
            catch { MessageBox.Show("Có lỗi rồi !"); }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            TheLoai tl = getData();
            if (tl != null)
            {
                bool checkAdd = _BUS.Add(getData());
                if (checkAdd)
                {
                    MessageBox.Show("Thêm thành công thể loại");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Thêm thất bại thể loại");
                }
            }
        }

        private void btnReplace_Click(object sender, EventArgs e)
        {
            TheLoai tl = getData();
            if (tl != null)
            {
                bool checkUpdate = _BUS.Update(getData());
                if (checkUpdate)
                {
                    MessageBox.Show("Sửa thành công thể loại");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Sửa thất bại thể loại");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            TheLoai tl = getData();
            if (tl != null)
            {
                string MaLoai = tl.maloai;
                bool checkDelete = _BUS.Detele(MaLoai);
                if (checkDelete)
                {
                    MessageBox.Show("Xóa thành công thể loại");
                    LoadDataGridView();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại thể loại");
                }

            }
        }

        private void FormTheLoai_Load(object sender, EventArgs e)
        {
            LoadDataGridView();
        }

        private void dtgrvHienThiListTL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtMaLoai.Text = dtgrvHienThiListTL.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTenLoai.Text = dtgrvHienThiListTL.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtGhichu.Text = dtgrvHienThiListTL.Rows[e.RowIndex].Cells[2].Value.ToString();
              

            }
            catch
            {
                MessageBox.Show("Có lỗi khi thực hiện chức năng này !");
            }
        }

        private void txtMaLoai_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";
            txtGhichu.Text = "";
            LoadDataGridView();
        }

        private void dtgrvHienThiListTL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                txtMaLoai.Text = dtgrvHienThiListTL.Rows[e.RowIndex].Cells[0].Value.ToString();
                txtTenLoai.Text = dtgrvHienThiListTL.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtGhichu.Text = dtgrvHienThiListTL.Rows[e.RowIndex].Cells[2].Value.ToString();


            }
            catch
            {
                MessageBox.Show("Có lỗi khi thực hiện chức năng này !");
            }
        }

        private void dtgrvHienThiListTL_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            dtgrvHienThiListTL.CurrentCell = null;
        }
    }
}
