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
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace MyOrderTrackingApp.View
{
    public partial class FormKhohang : Form
    {
        KhoHang_BUS kh=new KhoHang_BUS();
        BanQuanAoEntities db=new BanQuanAoEntities();
        string id=null;
        public FormKhohang()
        {
            InitializeComponent();
        }

        private void btnXoaGioHang_Click(object sender, EventArgs e)
        {
            if(id!=null)
            {
                KhoHang kh = db.KhoHang.Find(int.Parse(id));
                db.KhoHang.Remove(kh);
                if(db.SaveChanges()>0)
                {
                    MessageBox.Show("Xóa thành công khỏi kho hàng");
                    loadGridview();
                    id = null;

                }    
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm trong kho cần xóa");
            }
        }

        public void loadGridview()
        {
            
            var list = kh.getALLKH().ToList().Select(s => new { s.id, s.MaSP, s.soluongton, s.giaNhap, s.giaBan, s.ngayNhap });
            dtgrvHienThiListALLDH.DataSource = list.ToList();
        }    
        private void FormKhohang_Load(object sender, EventArgs e)
        {
            loadGridview();

        }

        private void dtgrvHienThiListALLDH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtgrvHienThiListALLDH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtgrvHienThiListALLDH.SelectedRows.Count > 0) // Kiểm tra xem có dòng đang được chọn không
            {
                DataGridViewRow selectedRow = dtgrvHienThiListALLDH.SelectedRows[0];

                id = selectedRow.Cells[0].Value.ToString();//Lấy dữ liệu cột masp dòng đang chọn
              
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dtgrvHienThiListALLDH_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            dtgrvHienThiListALLDH.CurrentCell = null;
        }
    }
}
