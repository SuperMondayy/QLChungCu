namespace QLChungCu.View
{
    partial class PhongForm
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
            dgvPhong = new DataGridView();
            gbTTPhong = new GroupBox();
            cbTinhTrang = new ComboBox();
            txtMaPhong = new TextBox();
            label5 = new Label();
            txtGia = new TextBox();
            txtLoaiPhong = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnSua = new Button();
            btnThem = new Button();
            btnXoa = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            gbTTPhong.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(142, 15);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm phòng theo mã";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(188, 6);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(462, 23);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(689, 5);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 23);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // dgvPhong
            // 
            dgvPhong.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPhong.Location = new Point(2, 38);
            dgvPhong.Name = "dgvPhong";
            dgvPhong.Size = new Size(797, 208);
            dgvPhong.TabIndex = 3;
            dgvPhong.CellClick += dgvPhong_CellClick;
            // 
            // gbTTPhong
            // 
            gbTTPhong.Controls.Add(cbTinhTrang);
            gbTTPhong.Controls.Add(txtMaPhong);
            gbTTPhong.Controls.Add(label5);
            gbTTPhong.Controls.Add(txtGia);
            gbTTPhong.Controls.Add(txtLoaiPhong);
            gbTTPhong.Controls.Add(label4);
            gbTTPhong.Controls.Add(label3);
            gbTTPhong.Controls.Add(label2);
            gbTTPhong.Location = new Point(2, 252);
            gbTTPhong.Name = "gbTTPhong";
            gbTTPhong.Size = new Size(797, 147);
            gbTTPhong.TabIndex = 4;
            gbTTPhong.TabStop = false;
            gbTTPhong.Text = "Nhập thông tin phòng";
            // 
            // cbTinhTrang
            // 
            cbTinhTrang.FormattingEnabled = true;
            cbTinhTrang.Items.AddRange(new object[] { "Trống", "Đã thuê" });
            cbTinhTrang.Location = new Point(186, 89);
            cbTinhTrang.Name = "cbTinhTrang";
            cbTinhTrang.Size = new Size(112, 23);
            cbTinhTrang.TabIndex = 8;
            // 
            // txtMaPhong
            // 
            txtMaPhong.Location = new Point(186, 31);
            txtMaPhong.Name = "txtMaPhong";
            txtMaPhong.Size = new Size(462, 23);
            txtMaPhong.TabIndex = 7;
            txtMaPhong.TextChanged += txtMaPhong_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 31);
            label5.Name = "label5";
            label5.Size = new Size(62, 15);
            label5.TabIndex = 6;
            label5.Text = "Mã Phòng";
            // 
            // txtGia
            // 
            txtGia.Location = new Point(186, 118);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(462, 23);
            txtGia.TabIndex = 5;
            txtGia.TextChanged += txtGia_TextChanged;
            // 
            // txtLoaiPhong
            // 
            txtLoaiPhong.Location = new Point(186, 60);
            txtLoaiPhong.Name = "txtLoaiPhong";
            txtLoaiPhong.Size = new Size(462, 23);
            txtLoaiPhong.TabIndex = 3;
            txtLoaiPhong.TextChanged += txtLoaiPhong_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 118);
            label4.Name = "label4";
            label4.Size = new Size(24, 15);
            label4.TabIndex = 2;
            label4.Text = "Giá";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 92);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 1;
            label3.Text = "Tình trạng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 60);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 0;
            label2.Text = "Loại phòng";
            label2.Click += label2_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(449, 405);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(75, 33);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(188, 405);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 33);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(689, 405);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 33);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // PhongForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnXoa);
            Controls.Add(btnThem);
            Controls.Add(btnSua);
            Controls.Add(gbTTPhong);
            Controls.Add(dgvPhong);
            Controls.Add(btnTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(label1);
            Name = "PhongForm";
            Text = "PhongForm";
            Load += PhongForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            gbTTPhong.ResumeLayout(false);
            gbTTPhong.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private DataGridView dgvPhong;
        private GroupBox gbTTPhong;
        private Label label2;
        private TextBox txtGia;
        private TextBox txtLoaiPhong;
        private Label label4;
        private Label label3;
        private Button btnSua;
        private Button btnThem;
        private Button btnXoa;
        private TextBox txtMaPhong;
        private Label label5;
        private ComboBox cbTinhTrang;
    }
}