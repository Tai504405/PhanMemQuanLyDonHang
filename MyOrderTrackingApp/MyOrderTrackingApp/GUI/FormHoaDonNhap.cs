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
    public partial class FormHoaDonNhap : Form
    {
        private HoaDonNhapBUS hdnBus;
        private SanPhamBUS busSP;
        private NhaCungCapBUS busNCC;
        private List<SanPham> listSP;
        private List<NhaCungCap> listNCC;
        private List<ChiTietHDN> listctHDN;
        private List<ObjectSP> listCTSP;

        public FormHoaDonNhap()
        {
            InitializeComponent();
            busNCC = new NhaCungCapBUS();
            busSP = new SanPhamBUS();
            listCTSP = new List<ObjectSP>();
            listctHDN = new List<ChiTietHDN>();
            hdnBus = new HoaDonNhapBUS();
        }
        public void randomMaDH()
        {
            Random random = new Random();

            // Tạo số ngẫu nhiên từ 1 đến 10000
            int randomNumber = random.Next(1, 70001);
            txtMaHDN.Text = "HDN_" + randomNumber;
        }

        private void FormHoaDonNhap_Load(object sender, EventArgs e)
        {
            randomMaDH();
            loadComboBox();
        }
        public string ReturnMaSP(string Thongtin)
        {
            string[] parts = Thongtin.Split('|');
            string MaSP = parts[0].Trim();
            return MaSP;
        }

        public HoaDonNhap getThongTinHDN()
        {
            if (txtMaHDN.Text != "" && txtTenNguoiNhap.Text != "")
            {
                HoaDonNhap hdn = new HoaDonNhap();
                hdn.MaHDN = txtMaHDN.Text;
                hdn.TenNguoiNhap=txtTenNguoiNhap.Text;
                hdn.MaNCC = int.Parse(cboMaNCC.Text);
                hdn.GhiChu = string.IsNullOrEmpty(txtGhiChu.Text)?"Không có":txtGhiChu.Text;
                hdn.NgayNhap = dateTimePicker1.Value;
                hdn.TongTien = (double)listctHDN.Sum(s => (s.SoLuong * s.GiaNhap));
                return hdn;
            }
            else { return null; }
        }
        public void loadComboBox()
        {
            listSP = busSP.GetListSP();
            listNCC = busNCC.GetList();

            foreach (var ncc in listNCC)
            {
                cboMaNCC.Items.Add(ncc.MaNCC);
            }

            foreach (var sp in listSP)
            {

                cboSanPham.Items.Add($"{sp.MaSP} | {sp.TenSP}");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void loadListSPMua()
        {
            dtgrvHienThiListSPChon.DataSource = null;
            dtgrvHienThiListSPChon.DataSource = listCTSP;
        }
        private void btnThemSP_Click(object sender, EventArgs e)
        {

            string MaSP = ReturnMaSP(cboSanPham.Text) ?? "";
            try
            {
                if (MaSP != "")
                {
                    int soluong;
                    int gianhap;
                    if (int.TryParse(txtSoluong.Text, out soluong))
                    {
                        if (int.TryParse(txtGiaNhap.Text, out gianhap))
                        {
                            if (listCTSP.Find(s => s.MaSP == MaSP) != null)
                            {
                                ChiTietHDN cthdn = listctHDN.Find(s => s.MaSP == MaSP);
                                cthdn.SoLuong = cthdn.SoLuong + soluong;
                                ObjectSP obj = listCTSP.Find(s => s.MaSP == MaSP);
                                obj.Soluong = soluong + obj.Soluong;
                                obj.Thanhtien = (double)(obj.Soluong) * gianhap;

                            }
                            else
                            {
                                SanPham sp = listSP.Find(s => s.MaSP == MaSP);
                                ObjectSP objSP = new ObjectSP(sp.MaSP, sp.TenSP, soluong, gianhap, gianhap * soluong);
                                ChiTietHDN ct = new ChiTietHDN();
                                ct.id = 1;
                                ct.MaHDN = txtMaHDN.Text;
                                ct.MaSP = sp.MaSP;
                                ct.SoLuong = soluong;
                                ct.GiaNhap = gianhap;                             

                                listctHDN.Add(ct);
                                listCTSP.Add(objSP);


                            }
                            MessageBox.Show("Thêm thành công sản phẩm");
                            loadListSPMua();
                        }
                        else
                        {
                            MessageBox.Show("Hãy điền giá nhập là số kiểu nguyên ");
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

        private void btnXoaSanPham_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtgrvHienThiListSPChon.SelectedRows.Count > 0) // Kiểm tra xem có dòng đang được chọn không
                {
                    DataGridViewRow selectedRow = dtgrvHienThiListSPChon.SelectedRows[0];

                    string Masp = selectedRow.Cells[0].Value.ToString();//Lấy dữ liệu cột masp dòng đang chọn
                    ObjectSP sptgg = listCTSP.Find(s => s.MaSP == Masp);
                    ChiTietHDN sptg = listctHDN.Find(s => s.MaSP == Masp);
                    listctHDN.Remove(sptg);
                    listCTSP.Remove(sptgg);
                    loadListSPMua();
                    MessageBox.Show("Xóa thành công khỏi danh sách nhập");
                }
                else
                {
                    MessageBox.Show("Chưa chọn sản phẩm nào !");
                }
            }
            catch
            {
                MessageBox.Show("Chỉ chọn 1 dòng sản phẩm");
            }
        }

        private void txtGiaNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void btnTaoDonHang_Click(object sender, EventArgs e)
        {
            HoaDonNhap hdn = getThongTinHDN();
            if (hdn!=null)
            {
                if(listctHDN.Count<1)
                {
                    MessageBox.Show("Chưa chọn sản phẩm nhập");
                }
                else
                {
                    if(hdnBus.AddHDN(hdn))
                    {
                        foreach(ChiTietHDN ct in listctHDN)
                        {
                            if (!hdnBus.AddCTHDN(ct))
                            {
                                MessageBox.Show("Thêm thất bại hóa đơn nhập");
                                return;
                            }
                           
                        }
                       MessageBox.Show("Thêm thành công hóa đơn nhập");
                        btnChitiet.Visible = true;

                        


                    }
                    else
                    {
                        MessageBox.Show("Thêm thất bại");
                    }    

                }
            }
            else
            {
                MessageBox.Show("Cần điền đầy đủ thông tin");
            }
        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            randomMaDH();
            txtGhiChu.Text = "";
            txtTenNguoiNhap.Text = "";
            listCTSP.Clear();
            listctHDN.Clear();
            loadListSPMua();
            txtSoluong.Text = "";
            cboSanPham.Text = "  Chọn sản phẩm  (Click vào mũi tên)";
            txtGiaNhap.Text = "";
            btnChitiet.Visible=false;
        }

        private void btnChitiet_Click(object sender, EventArgs e)
        {
            
            HoaDonNhap hdn= new BanQuanAoEntities().HoaDonNhap.FirstOrDefault(h=>h.MaHDN==txtMaHDN.Text);
            List<ChiTietHDN> list = new BanQuanAoEntities().ChiTietHDN.Where(c=>c.MaHDN==txtMaHDN.Text).ToList<ChiTietHDN>();
            if(hdn!=null && list.Count>0)
            {
                FormChiTietHDN f = new FormChiTietHDN(hdn, list);
                f.Show();
            }
            else
            {
                MessageBox.Show("Không tìn thấy đơn hàng ");
            }
            

                
        }

        private void vbButton2_Click(object sender, EventArgs e)
        {
            FormDanhSachHDN f = new FormDanhSachHDN();
            f.Show();
        }
    }
}
