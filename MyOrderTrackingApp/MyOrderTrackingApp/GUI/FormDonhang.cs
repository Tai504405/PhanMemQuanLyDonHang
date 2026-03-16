using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyOrderTrackingApp.Business;
using MyOrderTrackingApp.DataAcsess;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;



using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.View
{
    public partial class FormDonhang : Form

    {
        NhanVienBUS qlnv = new NhanVienBUS();

        DonHangBUS qldh = new DonHangBUS();
        SanPhamBUS qlsp = new SanPhamBUS();
        BanQuanAoEntities db = new BanQuanAoEntities();
        KhoHang_BUS busKH = new KhoHang_BUS();


        public FormDonhang()
        {
            InitializeComponent();
        }

        public string ReturnMaSP(string Thongtin)
        {
            string[] parts = Thongtin.Split('|');
            string MaSP = parts[0].Trim();
            return MaSP;
        }
        public void randomMaDH()
        {
            Random random = new Random();

            // Tạo số ngẫu nhiên từ 1 đến 10000
            int randomNumber = random.Next(1, 70001);
            txtMaDH.Text = "HDB_" + randomNumber;
        }

        public bool TestTextBox()
        {
            if (txtMaDH.Text == "" || txtTenKH.Text == "" && txtDiaChi.Text == "" || txtSDTKH.Text == "" || cboMaNV.Text == "")
            {
                return false;
            }
            return true;
        }
        public DonHang GetDataTextBox()
        {
            DonHang dhnew = new DonHang();
            if (TestTextBox())
            {
                dhnew.MaDH = txtMaDH.Text;
                dhnew.TenKH = txtTenKH.Text;
                dhnew.SDTKH = txtSDTKH.Text;
                dhnew.DiaChi = txtDiaChi.Text;
                dhnew.MaNV = cboMaNV.Text;
                dhnew.NgayMua = dateTimePicker1.Value;
                return dhnew;
            }
            else
            {

                return null;
            }

        }
        public List<ChiTietDonHang> listctdh = new List<ChiTietDonHang>();
        public List<ObjectSP> listctsp = new List<ObjectSP>();


        public ObjectSP LaydulieuSP(int soluong)
        {
            var chitietSP = qlsp.GetListSP().ToList().Find(s => s.MaSP == ReturnMaSP(cboSanPham.Text));
            var spKhoHang = db.KhoHang.FirstOrDefault(s => s.MaSP == chitietSP.MaSP);
            if (spKhoHang != null)
            {
                ObjectSP a = new ObjectSP();
                a.MaSP = chitietSP.MaSP;
                a.TenSP = chitietSP.TenSP;
                a.Soluong = soluong;
                a.GiaSP = (double)spKhoHang.giaBan;
                a.Thanhtien = soluong * a.GiaSP;
                return a;
            }
            return null;

        }
        public void GetDSNV()
        {
            var listMaNV = qlnv.GetListNV().ToList().Select(s => s.MaNV);
            foreach (var nv in listMaNV)
            {
                cboMaNV.Items.Add(nv);
            }

        }
        public void GetSP()
        {
            var listSP = db.KhoHang.ToList<KhoHang>();
            foreach (var sp in listSP)
            {
                cboSanPham.Items.Add($"{sp.MaSP} | Số lượng tồn : {sp.soluongton} | Giá : {sp.giaBan?.ToString("#,##0") + " VNĐ"}");
            }

        }



        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void vbButton2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void FormDonhang_Load(object sender, EventArgs e)
        {
            GetDSNV();
            GetSP();
            randomMaDH();
        }

        private void cboSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboSanPham_SelectedValueChanged(object sender, EventArgs e)
        {

        }



        private void btnThemSP_Click(object sender, EventArgs e)
        {
            string MaSP = ReturnMaSP(cboSanPham.Text) ?? "";
            try
            {
                if (MaSP != "")
                {
                    int soluong;

                    if (int.TryParse(txtSoluong.Text, out soluong))
                    {
                        if (listctsp.Find(s => s.MaSP == MaSP) != null)
                        {

                            ChiTietDonHang cthdn = listctdh.Find(s => s.MaSP == MaSP);
                            if (busKH.checkSLTon(cthdn.MaSP, (int)(cthdn.SoLuong + soluong)))
                            {
                                cthdn.SoLuong = cthdn.SoLuong + soluong;
                                ObjectSP obj = listctsp.Find(s => s.MaSP == MaSP);
                                obj.Soluong = soluong + obj.Soluong;
                                obj.Thanhtien = (double)(obj.Soluong) * obj.GiaSP;
                            }
                            else
                            {
                                MessageBox.Show("Cần chọn số lượng nhỏ hơn số lượng trong kho");
                            }


                        }
                        else
                        {

                            KhoHang sp = db.KhoHang.FirstOrDefault(s => s.MaSP == MaSP);
                            if (sp != null)
                            {
                                ObjectSP objSP = LaydulieuSP(soluong);
                                if (busKH.checkSLTon(objSP.MaSP, objSP.Soluong))
                                {
                                    ChiTietDonHang ct = new ChiTietDonHang();
                                    ct.MaCTDH = 1;
                                    ct.MaDH = txtMaDH.Text;
                                    ct.MaSP = sp.MaSP;
                                    ct.SoLuong = soluong;
                                    ct.DonGia = objSP.GiaSP;
                                    listctdh.Add(ct);
                                    listctsp.Add(objSP);
                                    MessageBox.Show("Thêm thành công sản phẩm");
                                    loadListSPMua();
                                }
                                else
                                {
                                    MessageBox.Show("Cần chọn số lượng nhỏ hơn số lượng trong kho");
                                }



                            }
                            else
                            {
                                MessageBox.Show("Vui lòng chọn sản phẩm có trong kho hàng ");
                            }


                        }




                    }
                    else
                    {
                        MessageBox.Show("Hãy điền số lượng là số kiểu nguyên ");

                    }


                }
                else
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm cần nhập ");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Có lỗi rồi hãy chọn lại : số lượng , sản phẩm mua ");
                throw ex;
            }
        }

        public class Inhoadon
        {
            static public DonHang dh;
            static public List<ObjectSP> listsp;
        }
        public void loadListSPMua()
        {
            dtgrvHienThiListSPChon.DataSource = null;
            dtgrvHienThiListSPChon.DataSource = listctsp;
        }




        private void dtgrvHienThiListSPChon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSPChon.CurrentCell = null;
        }



        private void dtgrvHienThiListSPChon_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            if (dtgrvHienThiListSPChon.SelectedRows.Count > 0) // Kiểm tra xem có dòng đang được chọn không
            {
                DataGridViewRow selectedRow = dtgrvHienThiListSPChon.SelectedRows[0];
                dtgrvHienThiListSPChon.Rows.Remove(selectedRow);
                string Masp = selectedRow.Cells[0].Value.ToString();//Lấy dữ liệu cột masp dòng đang chọn
                ObjectSP sptgg = listctsp.Find(s => s.MaSP == Masp);
                ChiTietDonHang sptg = listctdh.Find(s => s.MaSP == Masp);
                listctdh.Remove(sptg);
                listctsp.Remove(sptgg);
                MessageBox.Show("Xóa thành công khỏi danh sách mua");
                loadListSPMua();
            }
            else
            {
                MessageBox.Show("Chưa chọn sản phẩm nào !");
            }
        }

        private void btnTaoDonHang_Click_1(object sender, EventArgs e)
        {
            DonHang dh = GetDataTextBox();
            if (dh != null)
            {
                if (listctsp.Count > 0)
                {
                    if (qldh.AddDH(dh))
                    {
                        foreach (var ct in listctdh)
                        {
                            qldh.AddChiTietDH(ct);
                        }
                        MessageBox.Show("Tạo đơn hàng thành công");
                        btnXemchitiet.Visible = true;
                        btnXuatHoadon.Visible = true;
                    }
                    else
                    {
                        MessageBox.Show("Tạo đơn hàng không thành công hãy thử lại");
                    }
                }
                else
                {
                    MessageBox.Show("Tạo đơn hàng không thành công hãy chọn sản phẩm mua");
                }
            }
            else
            {
                MessageBox.Show("Tạo đơn hàng không thành công hãy nhập đầy đủ dữ liệu");
            }
        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            txtDiaChi.Text = "";
            txtMaDH.Text = "";
            txtSDTKH.Text = "";
            txtSoluong.Text = "";
            txtTenKH.Text = "";
            cboMaNV.Text = "";
            cboSanPham.Text = " Chọn sản phẩm";
            cboSanPham.ForeColor = Color.DarkGray;
            listctsp.Clear();
            listctdh.Clear();
            loadListSPMua();
            btnXemchitiet.Visible = false;
            btnXuatHoadon.Visible = false;


        }

        private void cboSanPham_Enter(object sender, EventArgs e)
        {
            cboSanPham.Text = "";
            cboSanPham.ForeColor = Color.Black;
        }

        private void btnXuatHoadon_Click(object sender, EventArgs e)
        {

            Inhoadon.dh = GetDataTextBox();
            Inhoadon.listsp = listctsp;
            FormXuatHoaDon a = new FormXuatHoaDon();
            a.ShowDialog();
        }

        private void btnXemchitiet_Click(object sender, EventArgs e)
        {
            // Lấy thông tin khách hàng từ các điều khiển trên form
            Inhoadon.dh = GetDataTextBox();
            Inhoadon.listsp = listctsp;
            FormChiTietDH a = new FormChiTietDH(Inhoadon.dh, Inhoadon.listsp);
            a.ShowDialog();
        }

        private void dtgrvHienThiListSPChon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnHuyDH_Click(object sender, EventArgs e)
        {
        }
        public bool CheckNVcbb()
        {
            bool tg = false;
            var listMaNV = qlnv.GetListNV().ToList().Select(s => s.MaNV);
            foreach (var item in listMaNV)
            {
                if (cboMaNV.Text == item)
                {
                    tg = true; break;
                }
            }
            return tg;

        }

        private void cboMaNV_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtMaDH_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
