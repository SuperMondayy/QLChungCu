namespace QLChungCu.View
{
    partial class KhachThueForm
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
            dgvKhachThue = new DataGridView();
            gbTTkhach = new GroupBox();
            txtDiaChi = new TextBox();
            txtSDT = new TextBox();
            txtTenKhach = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtTimKiem = new TextBox();
            label4 = new Label();
            btnThemKhach = new Button();
            btnSuaKhach = new Button();
            btnXoaKhach = new Button();
            btnTimKiem = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvKhachThue).BeginInit();
            gbTTkhach.SuspendLayout();
            SuspendLayout();
            // 
            // dgvKhachThue
            // 
            dgvKhachThue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachThue.Location = new Point(1, 36);
            dgvKhachThue.Name = "dgvKhachThue";
            dgvKhachThue.Size = new Size(798, 192);
            dgvKhachThue.TabIndex = 0;
            dgvKhachThue.CellClick += dgvKhachThue_CellClick;
            // 
            // gbTTkhach
            // 
            gbTTkhach.Controls.Add(txtDiaChi);
            gbTTkhach.Controls.Add(txtSDT);
            gbTTkhach.Controls.Add(txtTenKhach);
            gbTTkhach.Controls.Add(label3);
            gbTTkhach.Controls.Add(label2);
            gbTTkhach.Controls.Add(label1);
            gbTTkhach.Location = new Point(1, 234);
            gbTTkhach.Name = "gbTTkhach";
            gbTTkhach.Size = new Size(798, 146);
            gbTTkhach.TabIndex = 2;
            gbTTkhach.TabStop = false;
            gbTTkhach.Text = "Thông tin khách thuê";
            gbTTkhach.Enter += groupBox1_Enter;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(196, 95);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(484, 23);
            txtDiaChi.TabIndex = 5;
            // 
            // txtSDT
            // 
            txtSDT.Location = new Point(196, 63);
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(484, 23);
            txtSDT.TabIndex = 4;
            // 
            // txtTenKhach
            // 
            txtTenKhach.Location = new Point(196, 34);
            txtTenKhach.Name = "txtTenKhach";
            txtTenKhach.Size = new Size(484, 23);
            txtTenKhach.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(13, 95);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 2;
            label3.Text = "Địa chỉ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 62);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 1;
            label2.Text = "Số điện thoại";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 34);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 0;
            label1.Text = "Tên khách";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(197, 7);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(484, 23);
            txtTimKiem.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 10);
            label4.Name = "label4";
            label4.Size = new Size(139, 15);
            label4.TabIndex = 6;
            label4.Text = "Tìm kiếm khách theo tên";
            // 
            // btnThemKhach
            // 
            btnThemKhach.Location = new Point(197, 400);
            btnThemKhach.Name = "btnThemKhach";
            btnThemKhach.Size = new Size(75, 38);
            btnThemKhach.TabIndex = 7;
            btnThemKhach.Text = "Thêm";
            btnThemKhach.UseVisualStyleBackColor = true;
            btnThemKhach.Click += btnThemKhach_Click;
            // 
            // btnSuaKhach
            // 
            btnSuaKhach.Location = new Point(407, 400);
            btnSuaKhach.Name = "btnSuaKhach";
            btnSuaKhach.Size = new Size(75, 38);
            btnSuaKhach.TabIndex = 8;
            btnSuaKhach.Text = "Sửa";
            btnSuaKhach.UseVisualStyleBackColor = true;
            btnSuaKhach.Click += btnSuaKhach_Click;
            // 
            // btnXoaKhach
            // 
            btnXoaKhach.Location = new Point(606, 400);
            btnXoaKhach.Name = "btnXoaKhach";
            btnXoaKhach.Size = new Size(75, 38);
            btnXoaKhach.TabIndex = 9;
            btnXoaKhach.Text = "Xoá";
            btnXoaKhach.UseVisualStyleBackColor = true;
            btnXoaKhach.Click += btnXoaKhach_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(713, 7);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(75, 26);
            btnTimKiem.TabIndex = 10;
            btnTimKiem.Text = "Tìm";
            btnTimKiem.UseVisualStyleBackColor = true;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // KhachThueForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnTimKiem);
            Controls.Add(btnXoaKhach);
            Controls.Add(btnSuaKhach);
            Controls.Add(btnThemKhach);
            Controls.Add(label4);
            Controls.Add(txtTimKiem);
            Controls.Add(gbTTkhach);
            Controls.Add(dgvKhachThue);
            Name = "KhachThueForm";
            Text = "KhachThueForm";
            Load += KhachThueForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvKhachThue).EndInit();
            gbTTkhach.ResumeLayout(false);
            gbTTkhach.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvKhachThue;
        private GroupBox gbTTkhach;
        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox txtDiaChi;
        private TextBox txtSDT;
        private TextBox txtTenKhach;
        private TextBox txtTimKiem;
        private Label label4;
        private Button btnThemKhach;
        private Button btnSuaKhach;
        private Button btnXoaKhach;
        private Button btnTimKiem;
    }
}