namespace QLChungCu.View
{
    partial class HopDongForm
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
            label1 = new Label();
            txtTimKiem = new TextBox();
            btnTimKiem = new Button();
            dgvHopDong = new DataGridView();
            groupBox1 = new GroupBox();
            cbTrangThai = new CheckBox();
            label6 = new Label();
            dtpNgayBD = new DateTimePicker();
            dtpNgayKT = new DateTimePicker();
            cbPhong = new ComboBox();
            cbKhachThue = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnKetThucHD = new Button();
            btnXoaHD = new Button();
            btnSuaHD = new Button();
            btnTaoHD = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm hợp đồng";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(162, 6);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(467, 23);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(672, 6);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 23);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // dgvHopDong
            // 
            dgvHopDong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHopDong.Location = new Point(2, 35);
            dgvHopDong.Name = "dgvHopDong";
            dgvHopDong.Size = new Size(795, 202);
            dgvHopDong.TabIndex = 3;
            dgvHopDong.CellClick += DgvHopDong_CellClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbTrangThai);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(dtpNgayBD);
            groupBox1.Controls.Add(dtpNgayKT);
            groupBox1.Controls.Add(cbPhong);
            groupBox1.Controls.Add(cbKhachThue);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(2, 243);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(795, 160);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin hợp đồng";
            // 
            // cbTrangThai
            // 
            cbTrangThai.AutoSize = true;
            cbTrangThai.Location = new Point(111, 136);
            cbTrangThai.Name = "cbTrangThai";
            cbTrangThai.Size = new Size(81, 19);
            cbTrangThai.TabIndex = 10;
            cbTrangThai.Text = "Đang thuê";
            cbTrangThai.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 136);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 9;
            label6.Text = "Trạng thái";
            // 
            // dtpNgayBD
            // 
            dtpNgayBD.Location = new Point(111, 93);
            dtpNgayBD.Name = "dtpNgayBD";
            dtpNgayBD.Size = new Size(200, 23);
            dtpNgayBD.TabIndex = 7;
            // 
            // dtpNgayKT
            // 
            dtpNgayKT.Location = new Point(564, 93);
            dtpNgayKT.Name = "dtpNgayKT";
            dtpNgayKT.Size = new Size(196, 23);
            dtpNgayKT.TabIndex = 6;
            // 
            // cbPhong
            // 
            cbPhong.FormattingEnabled = true;
            cbPhong.Location = new Point(564, 36);
            cbPhong.Name = "cbPhong";
            cbPhong.Size = new Size(196, 23);
            cbPhong.TabIndex = 5;
            // 
            // cbKhachThue
            // 
            cbKhachThue.FormattingEnabled = true;
            cbKhachThue.Location = new Point(111, 36);
            cbKhachThue.Name = "cbKhachThue";
            cbKhachThue.Size = new Size(200, 23);
            cbKhachThue.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 99);
            label5.Name = "label5";
            label5.Size = new Size(78, 15);
            label5.TabIndex = 3;
            label5.Text = "Ngày bắt đầu";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(455, 99);
            label4.Name = "label4";
            label4.Size = new Size(81, 15);
            label4.TabIndex = 2;
            label4.Text = "Ngày kết thúc";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(455, 39);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 1;
            label3.Text = "Phòng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 39);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 0;
            label2.Text = "Khách thuê";
            // 
            // btnKetThucHD
            // 
            btnKetThucHD.Location = new Point(672, 409);
            btnKetThucHD.Name = "btnKetThucHD";
            btnKetThucHD.Size = new Size(75, 29);
            btnKetThucHD.TabIndex = 5;
            btnKetThucHD.Text = "Kết thúc";
            btnKetThucHD.UseVisualStyleBackColor = true;
            // 
            // btnXoaHD
            // 
            btnXoaHD.Location = new Point(457, 409);
            btnXoaHD.Name = "btnXoaHD";
            btnXoaHD.Size = new Size(75, 28);
            btnXoaHD.TabIndex = 6;
            btnXoaHD.Text = "Xoá";
            btnXoaHD.UseVisualStyleBackColor = true;
            btnXoaHD.Click += btnXoaHD_Click;
            // 
            // btnSuaHD
            // 
            btnSuaHD.Location = new Point(238, 410);
            btnSuaHD.Name = "btnSuaHD";
            btnSuaHD.Size = new Size(75, 26);
            btnSuaHD.TabIndex = 7;
            btnSuaHD.Text = "Sửa";
            btnSuaHD.UseVisualStyleBackColor = true;
            btnSuaHD.Click += btnSuaHD_Click;
            // 
            // btnTaoHD
            // 
            btnTaoHD.Location = new Point(36, 411);
            btnTaoHD.Name = "btnTaoHD";
            btnTaoHD.Size = new Size(88, 26);
            btnTaoHD.TabIndex = 8;
            btnTaoHD.Text = "Tạo HĐ";
            btnTaoHD.UseVisualStyleBackColor = true;
            btnTaoHD.Click += btnTaoHD_Click;
            // 
            // HopDongForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTaoHD);
            Controls.Add(btnSuaHD);
            Controls.Add(btnXoaHD);
            Controls.Add(btnKetThucHD);
            Controls.Add(groupBox1);
            Controls.Add(dgvHopDong);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(label1);
            Name = "HopDongForm";
            Text = "HopDongForm";
            Load += HopDongForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHopDong).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvHopDong;
        private GroupBox groupBox1;
        private Button btnKetThucHD;
        private Button btnXoaHD;
        private Button btnSuaHD;
        private Button btnTaoHD;
        private DateTimePicker dtpNgayBD;
        private DateTimePicker dtpNgayKT;
        private ComboBox cbPhong;
        private ComboBox cbKhachThue;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label6;
        private CheckBox cbTrangThai;
    }
}