using MyOrderTrackingApp.DataAcsess;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.View
{
    public partial class FormChiTietDH : Form
    {
        private DonHang donHang;
        private List<ObjectSP> listSanPham;
        public FormChiTietDH(DonHang dh, List<ObjectSP> listsp)
        {
            InitializeComponent();
            donHang= dh;
            listSanPham= listsp;
        }
        

        private void FormChiTietDH_Load(object sender, EventArgs e)
        {
            var ttnv = donHang;
            var listsps = listSanPham;
            lblMaHD.Text = ttnv.MaDH.ToString();
            lblMaNV.Text = ttnv.MaNV.ToString();
            lblTenKH.Text = ttnv.TenKH.ToString();
            lblSDTKH.Text = ttnv.SDTKH.ToString();
            lblDiachi.Text=ttnv.DiaChi.ToString();
            lblNgaymua.Text=ttnv.NgayMua.ToString();
           foreach(var i in listsps)
            {
                dtgrvHienThiListSPChon.Rows.Add(i.MaSP,i.TenSP,i.Soluong,i.GiaSP,i.Thanhtien);
                

                
            }
        }

        private void dtgrvHienThiListSPChon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dtgrvHienThiListSPChon.CurrentCell= null;
        }

        private void dtgrvHienThiListSPChon_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "PDF Files|*.pdf";
            saveFileDialog.Title = "Chọn vị trí lưu tệp PDF";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;
                ExportToPDF(filePath);
            }
        }
        private void ExportToPDF(string filePath)
        {
            var ttdh = donHang;
            string SoTienPhaiTra = listSanPham.Sum(x => x.Thanhtien).ToString("#,##0") + "VNĐ";
            // Tạo một tài liệu PDF
            Document document = new Document(PageSize.A4);
            string fontPath = "c:/windows/fonts/arialuni.ttf"; // Đường dẫn đến file font Arial Unicode MS (tuỳ theo đường dẫn cụ thể trên máy tính của bạn)

            BaseFont bf = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            try
            {

                // Khởi tạo PdfWriter với đường dẫn đến tệp PDF
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                iTextSharp.text.Font contentF = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.NORMAL, iTextSharp.text.BaseColor.BLACK);
                iTextSharp.text.Font fontBold14 = new iTextSharp.text.Font(bf, 14, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);

                // Ví dụ tạo một bảng
                PdfPTable pTable = new PdfPTable(dtgrvHienThiListSPChon.ColumnCount);
                pTable.DefaultCell.Padding = 2;
                pTable.WidthPercentage = 100;
                pTable.HorizontalAlignment = Element.ALIGN_LEFT;

                foreach (DataGridViewColumn col in dtgrvHienThiListSPChon.Columns)
                {
                    PdfPCell pcell = new PdfPCell(new Phrase(col.HeaderText, fontBold14));
                    pTable.AddCell(pcell);
                }

                foreach (DataGridViewRow viewRow in dtgrvHienThiListSPChon.Rows)
                {
                    foreach (DataGridViewCell dcell in viewRow.Cells)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(dcell.Value.ToString(), contentF));
                        pTable.AddCell(cell);
                    }
                }


                // Mở tài liệu để bắt đầu viết
                document.Open();


                iTextSharp.text.Font titleF = new iTextSharp.text.Font(bf, 20, iTextSharp.text.Font.BOLD, iTextSharp.text.BaseColor.BLACK);

                Paragraph NameCty = new Paragraph(" Cửa hàng quần áo chính hàng OKLA", titleF);
                NameCty.Alignment = Element.ALIGN_CENTER;
                // Tạo một đối tượng Paragraph cho tiêu đề và đặt căn giữa
                Paragraph title = new Paragraph(" Hóa đơn", titleF);
                title.Alignment = Element.ALIGN_CENTER;
                Paragraph MaHD = new Paragraph($"Mã Hóa đơn  : {ttdh.MaDH}" + $"                                                      Mã NV Tiếp Nhận : {ttdh.MaNV}\n", contentF);
                Paragraph info_hoadon = new Paragraph("Thông tin hóa đơn\n", fontBold14);
                Paragraph detail_hd = new Paragraph($"Người mua  :   \t{ttdh.TenKH}" +
                                                    $"\nSĐT        :   \t{ttdh.SDTKH}" +
                                                    $"\nĐịa chỉ    :   \t{ttdh.DiaChi}" +
                                                    $"\nNgày mua   :   \t{ttdh.NgayMua}"

                    , contentF);
                Paragraph info_listSP = new Paragraph("Danh sách sản phẩm đã mua", fontBold14);
                Paragraph Tongtien = new Paragraph($"\nTổng tiền : \t{SoTienPhaiTra}" +
                                                   $"\nThuế           : \t0 VNĐ" +
                                                   $"\nPhải trả  : \t{SoTienPhaiTra}"

                    , contentF);
                Tongtien.Alignment = Element.ALIGN_RIGHT;
                Paragraph ChukyKH = new Paragraph($"\n\nChữ ký khách hàng", fontBold14);
                ChukyKH.Alignment = Element.ALIGN_RIGHT;





                // Thêm tiêu đề vào tài liệu
                document.Add(NameCty);
                document.Add(new Paragraph("\n\n"));
                document.Add(title);
                document.Add(new Paragraph("\n\n"));
                document.Add(MaHD);
                document.Add(new Paragraph("------------------------------------------------------------------------------------------------------------------------------"));
                document.Add(info_hoadon);
                document.Add(detail_hd);
                document.Add(info_listSP);
                document.Add(new Paragraph("\n"));
                document.Add(pTable);
                document.Add(Tongtien);
                document.Add(new Paragraph("\n\n"));
                document.Add(ChukyKH);


                // Đóng tài liệu
                document.Close();

                // Đóng writer
                writer.Close();

                // Thông báo thành công
                MessageBox.Show("File PDF đã được xuất thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }
    }
}
