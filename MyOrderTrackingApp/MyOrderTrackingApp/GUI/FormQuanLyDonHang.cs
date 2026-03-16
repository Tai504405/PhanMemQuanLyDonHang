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
using System.Net.Http;
using Newtonsoft.Json;
using MyOrderTrackingApp.DAL;

namespace MyOrderTrackingApp.GUI
{
    public partial class FormQuanLyDonHang : Form
    {
        public string[] listTrangThai = { "Chờ xử lý", "Đã giao đơn vị vận chuyển", "Đang giao", "Giao hàng thành công" };
        public string[] listLabelButton = { "Xác nhận đã giao đơn vị vận chuyển", "Xác nhận đang giao hàng", "Xác nhận đã giao thành công" };
        private static readonly HttpClient client = new HttpClient();
        public FormQuanLyDonHang()
        {
            InitializeComponent();
        }

        private BanQuanAoEntities db = new BanQuanAoEntities();

        public void loadData()
        {
            var returnKQ = from dh in db.DonHang
                           join ctdh in db.ChiTietDonHang on dh.MaDH equals ctdh.MaDH
                           group new { dh, ctdh } by new { dh.MaDH, dh.TenKH, dh.DiaChi, dh.NgayMua, dh.MaNV, dh.TrangThai, dh.GhiChu } into g
                           select new
                           {
                               g.Key.MaDH,
                               g.Key.TenKH,
                               g.Key.DiaChi,
                               g.Key.NgayMua,
                               g.Key.MaNV,
                               g.Key.GhiChu,
                               g.Key.TrangThai, // Trạng thái dưới dạng số
                               tongtien = g.Sum(x => x.ctdh.DonGia)
                           };

            var data = returnKQ.ToList();

            // Ánh xạ trạng thái sang chuỗi với listTrangThai
            var result = data.Select(item => new
            {
                item.MaDH,
                item.TenKH,
                item.DiaChi,
                item.NgayMua,
                item.MaNV,
                item.GhiChu,
                TrangThai = item.TrangThai ==-1?"Hủy đơn":listTrangThai[item.TrangThai ?? 0], // Ánh xạ trạng thái số sang chuỗi
                item.tongtien
            }).ToList();

            // Cập nhật lại DataGridView với dữ liệu đã được ánh xạ
            dtgrvHienThiListALLDH.DataSource = result;
        }

        private string maDH;
        private int trangthai;

        private void dtgrvHienThiListALLDH_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if ( e.RowIndex >= 0)
            {
                // Lấy thông tin đơn hàng
                maDH = dtgrvHienThiListALLDH.Rows[e.RowIndex].Cells["clMaDH"].Value.ToString();
                txtGhichu.Text = dtgrvHienThiListALLDH.Rows[e.RowIndex].Cells["clGhiChu"].Value.ToString();
                trangthai = GetThongTin1Donhang(maDH).TrangThai??0;
                btnHuyDon.Visible = trangthai ==0;
                btnUpdate.Visible = trangthai!=-1&&trangthai<3;
                btnGhichu.Visible = true;
                btnUpdate.Text = trangthai==-1 || trangthai>=3 ?"oke":listLabelButton[trangthai];

            }
            else
            {
                btnUpdate.Visible = false;
                btnGhichu.Visible = false;
            }
        }

        private void FormQuanLyDonHang_Load(object sender, EventArgs e)
        {
            dtgrvHienThiListALLDH.CellClick += dtgrvHienThiListALLDH_CellClick;
            loadData();
        }

        private void dtgrvHienThiListALLDH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // Thêm phương thức gửi SMS
        public void SendSMS(string toPhoneNumber, string messageBody)
        {
            const string apiToken = "C8F2xsRqNtaAVpvmXsTOBO1nZ1UBDFKV"; var url = "https://api.speedsms.vn/index.php/sms/send"; var payload = new
            {
                to = new string[] { toPhoneNumber },
                content = messageBody,
                type = 2, // 2 là loại tin nhắn quảng cáo
                     brandname = "My Order Tracking App" 
            }; 
            var jsonPayload = JsonConvert.SerializeObject(payload); 
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json"); 
            client.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(apiToken + ":x")));
            var response = client.PostAsync(url, content).Result; 
            response.EnsureSuccessStatusCode(); 
            var responseBody = response.Content.ReadAsStringAsync().Result; 
            Console.WriteLine($"Message sent: {responseBody}");

         }
        private string FormatPhoneNumber(string phoneNumber)
        { // Giả sử số điện thoại là của Việt Nam và bắt đầu bằng 0
            if (phoneNumber.StartsWith("0"))
            {
                phoneNumber = "+84" + phoneNumber.Substring(1);
            }
            return phoneNumber;
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            var dh= GetThongTin1Donhang(maDH);
            dh.TrangThai+=1;
            db.SaveChanges();
            loadData();
            btnUpdate.Visible = false;
            btnGhichu.Text = listLabelButton[trangthai];
            btnGhichu.Visible = false;
            string formattedPhoneNumber = FormatPhoneNumber(dh.SDTKH);
            // Gửi thông báo SMS
            SendSMS(formattedPhoneNumber, $"Đơn hàng {dh.MaDH} của bạn đã được cập nhật trạng thái: {listTrangThai[dh.TrangThai ?? 0]}"); 
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công và đã gửi thông báo SMS");
        }

        public DonHang GetThongTin1Donhang(string MaDH)
        {
            DonHang DHTG = db.DonHang.FirstOrDefault(s => s.MaDH == MaDH);
            return DHTG;
        }

        private void vbButton1_Click(object sender, EventArgs e)
        {
            var dh = GetThongTin1Donhang(maDH);
            dh.GhiChu = txtGhichu.Text;
            db.SaveChanges();
            loadData();
            btnUpdate.Visible = false;
            btnGhichu.Text = listLabelButton[trangthai];
            btnGhichu.Visible = false;

            string formattedPhoneNumber = FormatPhoneNumber(dh.SDTKH);
            SendSMS(formattedPhoneNumber, $"Đơn hàng {dh.MaDH} của bạn đã được cập nhật ghi chú: {listTrangThai[dh.TrangThai ?? 0]}");
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công và đã gửi thông báo SMS");
        }

        private void btnHuyDon_Click(object sender, EventArgs e)
        {
            var dh = GetThongTin1Donhang(maDH);
            dh.TrangThai = -1;
            dh.GhiChu = "Đơn hàng đã bị hủy";
            db.SaveChanges();
            loadData();
            btnUpdate.Visible = false;
            btnGhichu.Text = listLabelButton[trangthai];
            btnGhichu.Visible = false;
            btnHuyDon.Visible = false;


            string formattedPhoneNumber = FormatPhoneNumber(dh.SDTKH);
            SendSMS(formattedPhoneNumber, $"Đơn hàng {dh.MaDH} của bạn đã được cập nhật ghi chú: {listTrangThai[dh.TrangThai ?? 0]}");
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công và đã gửi thông báo SMS");
        }

        private void btnGhichu_Click(object sender, EventArgs e)
        {
            var dh = GetThongTin1Donhang(maDH);
            dh.GhiChu = txtGhichu.Text;
            db.SaveChanges();
            loadData();
            btnUpdate.Visible = false;
            btnGhichu.Visible = false;
            MessageBox.Show("Cập nhật ghi chú thành công");

            string formattedPhoneNumber = FormatPhoneNumber(dh.SDTKH);
            SendSMS(formattedPhoneNumber, $"Đơn hàng {dh.MaDH} của bạn đã được cập nhật ghi chú: {dh.GhiChu}");
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công và đã gửi thông báo SMS");
        }

        private void btnHuyDon_Click_1(object sender, EventArgs e)
        {
            var dh = GetThongTin1Donhang(maDH);
            dh.TrangThai = -1;
            dh.GhiChu = "Đơn hàng đã bị hủy";
            db.SaveChanges();
            loadData();
            btnUpdate.Visible = false;
            btnGhichu.Visible = false;
            btnHuyDon.Visible = false;
            MessageBox.Show("Hủy đơn hàng thành công");

            string formattedPhoneNumber = FormatPhoneNumber(dh.SDTKH);
            SendSMS(formattedPhoneNumber, $"Đơn hàng {dh.MaDH} của bạn đã được cập nhật ghi chú: {listTrangThai[dh.TrangThai ?? 0]}");
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công và đã gửi thông báo SMS");
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            var dh = GetThongTin1Donhang(maDH);
            dh.TrangThai += 1;
            db.SaveChanges();
            loadData();
            btnUpdate.Visible = false;
            btnUpdate.Text = listLabelButton[trangthai];
            btnGhichu.Visible = false;
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công");
            string formattedPhoneNumber = FormatPhoneNumber(dh.SDTKH);
            // Gửi thông báo SMS
            SendSMS(formattedPhoneNumber, $"Đơn hàng {dh.MaDH} của bạn đã được cập nhật trạng thái: {listTrangThai[dh.TrangThai ?? 0]}");
            MessageBox.Show("Cập nhật trạng thái đơn hàng thành công và đã gửi thông báo SMS");
        }
    }
}
