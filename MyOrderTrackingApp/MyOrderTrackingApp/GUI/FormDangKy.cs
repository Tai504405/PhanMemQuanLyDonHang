using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyOrderTrackingApp.DAL;
using MyOrderTrackingApp.DataAcsess;

namespace MyOrderTrackingApp.View
{
    public partial class FormDangKy : Form
    {
        public FormDangKy()
        {
            InitializeComponent();
            txtPassWoud.UseSystemPasswordChar = false;
            txtRepassword.UseSystemPasswordChar = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            BanQuanAoEntities db=new BanQuanAoEntities();
            if(txtUserName.Text=="" && txtPassWoud.Text=="" && txtRepassword.Text=="")
            {
                MessageBox.Show("Bạn cần nhập đầy đủ thông tin tài khoản mật khẩu");
            }
            else if (txtPassWoud.Text != txtRepassword.Text) { MessageBox.Show("Mật khẩu nhập lại không khớp"); }
            else
            {
                db.TaiKhoan.Add(new TaiKhoan { TaiKhoan1 = txtUserName.Text,MatKhau=txtPassWoud.Text ,PhanQuyen="Admin"});
            }
        }

        private void FormDangKy_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtRepassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkViewPassWord_CheckedChanged(object sender, EventArgs e)
        {
            if (checkViewPassWord.Checked) 
            { 
                txtPassWoud.UseSystemPasswordChar = true;
                txtRepassword.UseSystemPasswordChar = true;
            } 
            else
            {
                txtPassWoud.UseSystemPasswordChar = false;
                txtRepassword.UseSystemPasswordChar = false;
            }
        }
    }
}
