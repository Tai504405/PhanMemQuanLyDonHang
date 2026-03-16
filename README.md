# PHẦN MỀM QUẢN LÝ ĐƠN HÀNG (Order Tracking Management)

Phần mềm quản lý cửa hàng kinh doanh quần áo, được xây dựng trên nền tảng Windows Forms (.NET Framework) với kiến trúc 3 lớp (3-Layer Architecture).

## 🚀 Tính năng chính

Phần mềm cung cấp đầy đủ các chức năng quản lý cho một cửa hàng bán lẻ:

*   **Quản lý người dùng & phân quyền:** Đăng nhập, đăng ký, quên mật khẩu và quản lý tài khoản nhân viên.
*   **Quản lý danh mục:**
    *   **Sản phẩm:** Quản lý thông tin chi tiết sản phẩm, tồn kho.
    *   **Khách hàng:** Lưu trữ thông tin khách hàng thân thiết.
    *   **Nhà cung cấp:** Quản lý đối tác và nguồn nhập hàng.
    *   **Thể loại:** Phân loại sản phẩm theo nhóm.
*   **Nghiệp vụ bán hàng:**
    *   Lập đơn hàng và quản lý danh sách đơn hàng.
    *   Xem chi tiết đơn hàng.
    *   Xuất hóa đơn bán hàng.
*   **Nghiệp vụ nhập hàng:**
    *   Tạo hóa đơn nhập hàng từ nhà cung cấp.
    *   Quản lý kho hàng và danh sách hóa đơn nhập.
*   **Báo cáo & Thống kê:** Theo dõi doanh thu, số lượng bán ra và tồn kho.
*   **Hỗ trợ tiện ích:** Xuất dữ liệu ra file Excel, tạo báo cáo PDF.

## 🛠 Công nghệ sử dụng

*   **Ngôn ngữ:** C#
*   **Framework:** .NET Framework 4.7.2
*   **UI Library:** Windows Forms (WinForms)
*   **Database:** SQL Server
*   **ORM:** Entity Framework 6.0 (Database First)
*   **Reporting:** Microsoft ReportViewer (RDLC), Excel Automation.

## 🏗 Kiến trúc dự án (3-Layer Architecture)

Dự án được tổ chức theo mô hình 3 lớp giúp dễ dàng bảo trì và mở rộng:

1.  **GUI (Presentation Layer):** Chứa các Form giao diện người dùng (Login, Menu, các form quản lý nghiệp vụ).
2.  **BUS (Business Logic Layer):** Xử lý các quy tắc nghiệp vụ, kiểm tra dữ liệu trước khi gọi DAL.
3.  **DAL (Data Access Layer):** Tương tác trực tiếp với cơ sở dữ liệu SQL Server thông qua Entity Framework.

## 📂 Cấu trúc thư mục

```text
MyOrderTrackingApp/
├── MyOrderTrackingApp/
│   ├── BUS/           # Lớp xử lý nghiệp vụ
│   ├── DAL/           # Lớp truy cập dữ liệu (EF Models, Context)
│   ├── GUI/           # Lớp giao diện người dùng (Forms, Designer)
│   ├── Resources/     # Hình ảnh, icon sử dụng trong app
│   ├── fonts/         # Phông chữ tùy chỉnh
│   ├── App.config     # Cấu hình kết nối Database
│   └── Program.cs     # Điểm khởi chạy ứng dụng
├── packages/          # Các thư viện NuGet
├── script.sql         # File tạo cấu trúc database và dữ liệu mẫu
└── MyOrderTrackingApp.sln # Solution của Visual Studio
```

## 📝 Hướng dẫn cài đặt

1.  **Cơ sở dữ liệu:**
    *   Mở SQL Server Management Studio (SSMS).
    *   Chạy file `script.sql` trong thư mục gốc để khởi tạo Database `BanQuanAo`.
2.  **Cấu hình kết nối:**
    *   Mở file `MyOrderTrackingApp/App.config`.
    *   Cập nhật chuỗi kết nối `BanQuanAoEntities` (chú ý `data source` nếu cần thiết).
3.  **Mở dự án:**
    *   Mở file `MyOrderTrackingApp.sln` bằng Visual Studio (Khuyên dùng VS 2019/2022).
4.  **Chạy ứng dụng:**
    *   Nhấn `F5` hoặc nút `Start` để biên dịch và chạy.
