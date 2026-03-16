namespace MyOrderTrackingApp.View
{
    partial class FormMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMenu));
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panelBody = new System.Windows.Forms.Panel();
            this.panel_Body = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblPhanQuyen = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblUserName = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnHam = new System.Windows.Forms.PictureBox();
            this.vbButton1 = new CustomButton.VBButton();
            this.btnKhohang = new CustomButton.VBButton();
            this.btnTheLoai = new CustomButton.VBButton();
            this.label5 = new System.Windows.Forms.Label();
            this.btnNhacc = new CustomButton.VBButton();
            this.btnThongke = new CustomButton.VBButton();
            this.btnPhieuNhap = new CustomButton.VBButton();
            this.btnNhanvien = new CustomButton.VBButton();
            this.btnAddDH = new CustomButton.VBButton();
            this.btnLogout = new CustomButton.VBButton();
            this.btnSanPham = new CustomButton.VBButton();
            this.btnTrangchu = new CustomButton.VBButton();
            this.sidebarTransition = new System.Windows.Forms.Timer(this.components);
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btnHam)).BeginInit();
            this.SuspendLayout();
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarMonthBackground = System.Drawing.SystemColors.InfoText;
            this.dateTimePicker1.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.dateTimePicker1.CalendarTrailingForeColor = System.Drawing.SystemColors.ControlText;
            this.dateTimePicker1.Location = new System.Drawing.Point(935, 12);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(265, 26);
            this.dateTimePicker1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel2.Controls.Add(this.panelBody);
            this.panel2.Controls.Add(this.panel_Body);
            this.panel2.Controls.Add(this.panel4);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(298, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1296, 840);
            this.panel2.TabIndex = 2;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // panelBody
            // 
            this.panelBody.AutoSize = true;
            this.panelBody.BackColor = System.Drawing.Color.White;
            this.panelBody.BackgroundImage = global::MyOrderTrackingApp.Properties.Resources.Ảnh_chụp_màn_hình_2025_01_04_020613;
            this.panelBody.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelBody.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 74);
            this.panelBody.Name = "panelBody";
            this.panelBody.Size = new System.Drawing.Size(1296, 766);
            this.panelBody.TabIndex = 2;
            this.panelBody.Paint += new System.Windows.Forms.PaintEventHandler(this.panelBody_Paint);
            // 
            // panel_Body
            // 
            this.panel_Body.AutoSize = true;
            this.panel_Body.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel_Body.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel_Body.Location = new System.Drawing.Point(0, 840);
            this.panel_Body.Name = "panel_Body";
            this.panel_Body.Size = new System.Drawing.Size(1296, 0);
            this.panel_Body.TabIndex = 1;
            this.panel_Body.Paint += new System.Windows.Forms.PaintEventHandler(this.panel5_Paint);
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.Controls.Add(this.lblDateTime);
            this.panel4.Controls.Add(this.lblPhanQuyen);
            this.panel4.Controls.Add(this.panel3);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.lblUserName);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(0, 25, 30, 0);
            this.panel4.Size = new System.Drawing.Size(1296, 74);
            this.panel4.TabIndex = 0;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // lblDateTime
            // 
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.BackColor = System.Drawing.Color.White;
            this.lblDateTime.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblDateTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblDateTime.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblDateTime.Location = new System.Drawing.Point(1138, 25);
            this.lblDateTime.Margin = new System.Windows.Forms.Padding(3, 50, 3, 0);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(128, 20);
            this.lblDateTime.TabIndex = 5;
            this.lblDateTime.Text = "Thời gian hiện tại";
            this.lblDateTime.Click += new System.EventHandler(this.lblDateTime_Click);
            // 
            // lblPhanQuyen
            // 
            this.lblPhanQuyen.AutoSize = true;
            this.lblPhanQuyen.BackColor = System.Drawing.Color.White;
            this.lblPhanQuyen.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblPhanQuyen.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblPhanQuyen.Location = new System.Drawing.Point(407, 30);
            this.lblPhanQuyen.Name = "lblPhanQuyen";
            this.lblPhanQuyen.Size = new System.Drawing.Size(45, 25);
            this.lblPhanQuyen.TabIndex = 4;
            this.lblPhanQuyen.Text = "Null";
            this.lblPhanQuyen.Click += new System.EventHandler(this.lblPhanQuyen_Click);
            // 
            // panel3
            // 
            this.panel3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel3.BackgroundImage")));
            this.panel3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel3.Location = new System.Drawing.Point(86, 25);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(32, 35);
            this.panel3.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label3.Location = new System.Drawing.Point(301, 30);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Chức Vụ :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.BackColor = System.Drawing.Color.White;
            this.lblUserName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblUserName.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.lblUserName.Location = new System.Drawing.Point(124, 30);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(45, 25);
            this.lblUserName.TabIndex = 1;
            this.lblUserName.Text = "Null";
            this.lblUserName.Click += new System.EventHandler(this.lblUserName_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label1.Location = new System.Drawing.Point(73, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 51);
            this.label1.TabIndex = 0;
            this.label1.Text = "Xin Chào";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(23, 755);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(230, 3);
            this.label2.TabIndex = 1;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.btnHam);
            this.panel1.Controls.Add(this.vbButton1);
            this.panel1.Controls.Add(this.btnKhohang);
            this.panel1.Controls.Add(this.btnTheLoai);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnNhacc);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnThongke);
            this.panel1.Controls.Add(this.btnPhieuNhap);
            this.panel1.Controls.Add(this.btnNhanvien);
            this.panel1.Controls.Add(this.btnAddDH);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnSanPham);
            this.panel1.Controls.Add(this.btnTrangchu);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.panel1.Size = new System.Drawing.Size(298, 840);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnHam
            // 
            this.btnHam.Image = ((System.Drawing.Image)(resources.GetObject("btnHam.Image")));
            this.btnHam.Location = new System.Drawing.Point(4, 18);
            this.btnHam.Name = "btnHam";
            this.btnHam.Size = new System.Drawing.Size(61, 45);
            this.btnHam.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnHam.TabIndex = 18;
            this.btnHam.TabStop = false;
            this.btnHam.Click += new System.EventHandler(this.btnHam_Click);
            // 
            // vbButton1
            // 
            this.vbButton1.BackColor = System.Drawing.Color.White;
            this.vbButton1.BackgroundColor = System.Drawing.Color.White;
            this.vbButton1.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.vbButton1.BorderRadius = 20;
            this.vbButton1.BorderSize = 0;
            this.vbButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.vbButton1.FlatAppearance.BorderSize = 0;
            this.vbButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.vbButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.vbButton1.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.vbButton1.Image = global::MyOrderTrackingApp.Properties.Resources.completed_task;
            this.vbButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.vbButton1.Location = new System.Drawing.Point(5, 532);
            this.vbButton1.Name = "vbButton1";
            this.vbButton1.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.vbButton1.Size = new System.Drawing.Size(260, 55);
            this.vbButton1.TabIndex = 17;
            this.vbButton1.Text = "    Quản lý đơn hàng";
            this.vbButton1.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.vbButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.vbButton1.UseVisualStyleBackColor = false;
            this.vbButton1.Click += new System.EventHandler(this.vbButton1_Click_2);
            // 
            // btnKhohang
            // 
            this.btnKhohang.BackColor = System.Drawing.Color.White;
            this.btnKhohang.BackgroundColor = System.Drawing.Color.White;
            this.btnKhohang.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnKhohang.BorderRadius = 20;
            this.btnKhohang.BorderSize = 0;
            this.btnKhohang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKhohang.FlatAppearance.BorderSize = 0;
            this.btnKhohang.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhohang.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnKhohang.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnKhohang.Image = ((System.Drawing.Image)(resources.GetObject("btnKhohang.Image")));
            this.btnKhohang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKhohang.Location = new System.Drawing.Point(5, 477);
            this.btnKhohang.Name = "btnKhohang";
            this.btnKhohang.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnKhohang.Size = new System.Drawing.Size(260, 49);
            this.btnKhohang.TabIndex = 16;
            this.btnKhohang.Text = "    Kho hàng";
            this.btnKhohang.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnKhohang.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnKhohang.UseVisualStyleBackColor = false;
            this.btnKhohang.Click += new System.EventHandler(this.btnKhohang_Click_1);
            // 
            // btnTheLoai
            // 
            this.btnTheLoai.BackColor = System.Drawing.Color.White;
            this.btnTheLoai.BackgroundColor = System.Drawing.Color.White;
            this.btnTheLoai.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTheLoai.BorderRadius = 20;
            this.btnTheLoai.BorderSize = 0;
            this.btnTheLoai.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTheLoai.FlatAppearance.BorderSize = 0;
            this.btnTheLoai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTheLoai.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTheLoai.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTheLoai.Image = ((System.Drawing.Image)(resources.GetObject("btnTheLoai.Image")));
            this.btnTheLoai.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTheLoai.Location = new System.Drawing.Point(0, 138);
            this.btnTheLoai.Name = "btnTheLoai";
            this.btnTheLoai.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnTheLoai.Size = new System.Drawing.Size(257, 41);
            this.btnTheLoai.TabIndex = 15;
            this.btnTheLoai.Text = "    Thể loại";
            this.btnTheLoai.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTheLoai.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTheLoai.UseVisualStyleBackColor = false;
            this.btnTheLoai.Click += new System.EventHandler(this.vbButton1_Click_1);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(23, 74);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(230, 4);
            this.label5.TabIndex = 13;
            // 
            // btnNhacc
            // 
            this.btnNhacc.BackColor = System.Drawing.Color.White;
            this.btnNhacc.BackgroundColor = System.Drawing.Color.White;
            this.btnNhacc.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnNhacc.BorderRadius = 20;
            this.btnNhacc.BorderSize = 0;
            this.btnNhacc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhacc.FlatAppearance.BorderSize = 0;
            this.btnNhacc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhacc.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnNhacc.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnNhacc.Image = global::MyOrderTrackingApp.Properties.Resources.suplier;
            this.btnNhacc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhacc.Location = new System.Drawing.Point(4, 237);
            this.btnNhacc.Name = "btnNhacc";
            this.btnNhacc.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhacc.Size = new System.Drawing.Size(257, 54);
            this.btnNhacc.TabIndex = 12;
            this.btnNhacc.Text = "    Nhà cung cấp";
            this.btnNhacc.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnNhacc.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNhacc.UseVisualStyleBackColor = false;
            this.btnNhacc.Click += new System.EventHandler(this.btnNhacc_Click);
            // 
            // btnThongke
            // 
            this.btnThongke.BackColor = System.Drawing.Color.White;
            this.btnThongke.BackgroundColor = System.Drawing.Color.White;
            this.btnThongke.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnThongke.BorderRadius = 20;
            this.btnThongke.BorderSize = 0;
            this.btnThongke.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnThongke.FlatAppearance.BorderSize = 0;
            this.btnThongke.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongke.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnThongke.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnThongke.Image = global::MyOrderTrackingApp.Properties.Resources.data_visualization;
            this.btnThongke.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnThongke.Location = new System.Drawing.Point(5, 613);
            this.btnThongke.Name = "btnThongke";
            this.btnThongke.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThongke.Size = new System.Drawing.Size(264, 50);
            this.btnThongke.TabIndex = 10;
            this.btnThongke.Text = "    Thống kê";
            this.btnThongke.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnThongke.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnThongke.UseVisualStyleBackColor = false;
            this.btnThongke.Click += new System.EventHandler(this.btnThongke_Click);
            // 
            // btnPhieuNhap
            // 
            this.btnPhieuNhap.BackColor = System.Drawing.Color.White;
            this.btnPhieuNhap.BackgroundColor = System.Drawing.Color.White;
            this.btnPhieuNhap.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnPhieuNhap.BorderRadius = 20;
            this.btnPhieuNhap.BorderSize = 0;
            this.btnPhieuNhap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPhieuNhap.FlatAppearance.BorderSize = 0;
            this.btnPhieuNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPhieuNhap.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnPhieuNhap.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPhieuNhap.Image = global::MyOrderTrackingApp.Properties.Resources.completed_task;
            this.btnPhieuNhap.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPhieuNhap.Location = new System.Drawing.Point(4, 359);
            this.btnPhieuNhap.Name = "btnPhieuNhap";
            this.btnPhieuNhap.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnPhieuNhap.Size = new System.Drawing.Size(257, 47);
            this.btnPhieuNhap.TabIndex = 9;
            this.btnPhieuNhap.Text = "    Phiếu Nhập";
            this.btnPhieuNhap.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPhieuNhap.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnPhieuNhap.UseVisualStyleBackColor = false;
            this.btnPhieuNhap.Click += new System.EventHandler(this.btnKhohang_Click);
            // 
            // btnNhanvien
            // 
            this.btnNhanvien.BackColor = System.Drawing.Color.White;
            this.btnNhanvien.BackgroundColor = System.Drawing.Color.White;
            this.btnNhanvien.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnNhanvien.BorderRadius = 20;
            this.btnNhanvien.BorderSize = 0;
            this.btnNhanvien.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhanvien.FlatAppearance.BorderSize = 0;
            this.btnNhanvien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNhanvien.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnNhanvien.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnNhanvien.Image = global::MyOrderTrackingApp.Properties.Resources.networking;
            this.btnNhanvien.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNhanvien.Location = new System.Drawing.Point(5, 412);
            this.btnNhanvien.Name = "btnNhanvien";
            this.btnNhanvien.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhanvien.Size = new System.Drawing.Size(257, 59);
            this.btnNhanvien.TabIndex = 8;
            this.btnNhanvien.Text = "    Nhân viên";
            this.btnNhanvien.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnNhanvien.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnNhanvien.UseVisualStyleBackColor = false;
            this.btnNhanvien.Click += new System.EventHandler(this.btnNhanvien_Click);
            // 
            // btnAddDH
            // 
            this.btnAddDH.BackColor = System.Drawing.Color.White;
            this.btnAddDH.BackgroundColor = System.Drawing.Color.White;
            this.btnAddDH.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnAddDH.BorderRadius = 20;
            this.btnAddDH.BorderSize = 0;
            this.btnAddDH.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddDH.FlatAppearance.BorderSize = 0;
            this.btnAddDH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddDH.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddDH.Image = global::MyOrderTrackingApp.Properties.Resources.online_shopping;
            this.btnAddDH.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddDH.Location = new System.Drawing.Point(5, 297);
            this.btnAddDH.Name = "btnAddDH";
            this.btnAddDH.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnAddDH.Size = new System.Drawing.Size(257, 56);
            this.btnAddDH.TabIndex = 3;
            this.btnAddDH.Text = "    Tạo đơn hàng";
            this.btnAddDH.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddDH.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnAddDH.UseVisualStyleBackColor = false;
            this.btnAddDH.Click += new System.EventHandler(this.btnAddDH_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.BackgroundColor = System.Drawing.Color.White;
            this.btnLogout.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnLogout.BorderRadius = 20;
            this.btnLogout.BorderSize = 0;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnLogout.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.Location = new System.Drawing.Point(0, 772);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(3, 3, 3, 30);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(298, 48);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "  Đăng xuất";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnSanPham
            // 
            this.btnSanPham.BackColor = System.Drawing.Color.White;
            this.btnSanPham.BackgroundColor = System.Drawing.Color.White;
            this.btnSanPham.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnSanPham.BorderRadius = 20;
            this.btnSanPham.BorderSize = 0;
            this.btnSanPham.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSanPham.FlatAppearance.BorderSize = 0;
            this.btnSanPham.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnSanPham.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSanPham.Image = global::MyOrderTrackingApp.Properties.Resources.aoquan;
            this.btnSanPham.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSanPham.Location = new System.Drawing.Point(3, 185);
            this.btnSanPham.Name = "btnSanPham";
            this.btnSanPham.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSanPham.Size = new System.Drawing.Size(260, 46);
            this.btnSanPham.TabIndex = 6;
            this.btnSanPham.Text = "    Sản phẩm";
            this.btnSanPham.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSanPham.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSanPham.UseVisualStyleBackColor = false;
            this.btnSanPham.Click += new System.EventHandler(this.btnSanPham_Click);
            // 
            // btnTrangchu
            // 
            this.btnTrangchu.BackColor = System.Drawing.Color.White;
            this.btnTrangchu.BackgroundColor = System.Drawing.Color.White;
            this.btnTrangchu.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnTrangchu.BorderRadius = 20;
            this.btnTrangchu.BorderSize = 0;
            this.btnTrangchu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTrangchu.FlatAppearance.BorderSize = 0;
            this.btnTrangchu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTrangchu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTrangchu.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTrangchu.Image = ((System.Drawing.Image)(resources.GetObject("btnTrangchu.Image")));
            this.btnTrangchu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTrangchu.Location = new System.Drawing.Point(0, 81);
            this.btnTrangchu.Name = "btnTrangchu";
            this.btnTrangchu.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnTrangchu.Size = new System.Drawing.Size(261, 51);
            this.btnTrangchu.TabIndex = 1;
            this.btnTrangchu.Text = "    Trang chủ";
            this.btnTrangchu.TextColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnTrangchu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnTrangchu.UseVisualStyleBackColor = false;
            this.btnTrangchu.Click += new System.EventHandler(this.vbButton1_Click);
            // 
            // sidebarTransition
            // 
            this.sidebarTransition.Interval = 10;
            this.sidebarTransition.Tick += new System.EventHandler(this.sidebarTransition_Tick);
            // 
            // FormMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1594, 840);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.panel1);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FormMenu";
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormMenu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormMenu_FormClosed);
            this.Load += new System.EventHandler(this.FormMenu_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btnHam)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblPhanQuyen;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Panel panel_Body;
        private System.Windows.Forms.Label label1;
        private CustomButton.VBButton btnTrangchu;
        private CustomButton.VBButton btnSanPham;
        private CustomButton.VBButton btnLogout;
        private CustomButton.VBButton btnAddDH;
        private CustomButton.VBButton btnNhanvien;
        private CustomButton.VBButton btnPhieuNhap;
        private CustomButton.VBButton btnThongke;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private CustomButton.VBButton btnNhacc;
        private System.Windows.Forms.Label label5;
        private CustomButton.VBButton btnTheLoai;
        private System.Windows.Forms.Panel panelBody;
        private CustomButton.VBButton btnKhohang;
        private CustomButton.VBButton vbButton1;
        private System.Windows.Forms.PictureBox btnHam;
        private System.Windows.Forms.Timer sidebarTransition;
    }
}