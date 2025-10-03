namespace QLChungCu
{
    partial class MainForm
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
            btnQLKhachThue = new Button();
            btnQLPhong = new Button();
            btnThongke = new Button();
            pictureBox1 = new PictureBox();
            btnQLHopDong = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(274, 30);
            label1.TabIndex = 0;
            label1.Text = "Hệ thống quản lý chung cư";
            // 
            // btnQLKhachThue
            // 
            btnQLKhachThue.Location = new Point(12, 98);
            btnQLKhachThue.Name = "btnQLKhachThue";
            btnQLKhachThue.Size = new Size(274, 54);
            btnQLKhachThue.TabIndex = 1;
            btnQLKhachThue.Text = "Quản lý khách thuê";
            btnQLKhachThue.UseVisualStyleBackColor = true;
            btnQLKhachThue.Click += btnQLKhachThue_Click;
            // 
            // btnQLPhong
            // 
            btnQLPhong.Location = new Point(12, 187);
            btnQLPhong.Name = "btnQLPhong";
            btnQLPhong.Size = new Size(274, 54);
            btnQLPhong.TabIndex = 2;
            btnQLPhong.Text = "Quản lý phòng";
            btnQLPhong.UseVisualStyleBackColor = true;
            btnQLPhong.Click += btnQLPhong_Click;
            // 
            // btnThongke
            // 
            btnThongke.Location = new Point(12, 361);
            btnThongke.Name = "btnThongke";
            btnThongke.Size = new Size(274, 54);
            btnThongke.TabIndex = 3;
            btnThongke.Text = "Thống kê";
            btnThongke.UseVisualStyleBackColor = true;
            btnThongke.Click += btnThongke_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.noi_that_can_ho_hien_dai_homesland_1024x616;
            pictureBox1.Location = new Point(411, 98);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(514, 317);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnQLHopDong
            // 
            btnQLHopDong.Location = new Point(12, 273);
            btnQLHopDong.Name = "btnQLHopDong";
            btnQLHopDong.Size = new Size(274, 54);
            btnQLHopDong.TabIndex = 5;
            btnQLHopDong.Text = "Quản lý hợp đồng";
            btnQLHopDong.UseVisualStyleBackColor = true;
            btnQLHopDong.Click += btnQLHopDong_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(954, 484);
            Controls.Add(btnQLHopDong);
            Controls.Add(pictureBox1);
            Controls.Add(btnThongke);
            Controls.Add(btnQLPhong);
            Controls.Add(btnQLKhachThue);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "Trang chủ";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnQLKhachThue;
        private Button btnQLPhong;
        private Button btnThongke;
        private PictureBox pictureBox1;
        private Button btnQLHopDong;
    }
}