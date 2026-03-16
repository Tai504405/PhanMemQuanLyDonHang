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
    public partial class FormQuenMatKhau : Form
    {
        public FormQuenMatKhau()
        {
            InitializeComponent();
        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            BanQuanAoEntities db = new BanQuanAoEntities();
            if (textBox1.Text == "")
            {
                MessageBox.Show("Bạn cần nhập lại thông tin tài khoản để có thể lấy lại mật khẩu");
            }
            else
            {
                var tk =db.TaiKhoan.FirstOrDefault(s=>s.TaiKhoan1==textBox1.Text);
                if (tk != null)
                {
                    MessageBox.Show("Thông báo ; Sau khi chúng tôi kiểm tra hệ thống thì mật khẩu đăng nhập của bạn là : " + tk.MatKhau);
                }
                else
                {
                    MessageBox.Show("Rất tiếc chúng tôi không tìm thấy tài khoản nào khớp với thông tin bạn cung cấp !");
                }

            }
        }

        private void FormQuenMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
