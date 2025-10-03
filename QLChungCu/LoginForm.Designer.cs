namespace QLChungCu
{
    partial class LoginForm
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
            btnLogin = new Button();
            txtUser = new TextBox();
            txtPassWord = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(332, 231);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(142, 23);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "Đăng nhập";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(306, 159);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(197, 23);
            txtUser.TabIndex = 1;
            txtUser.TextChanged += txtUser_TextChanged;
            // 
            // txtPassWord
            // 
            txtPassWord.Location = new Point(306, 188);
            txtPassWord.Name = "txtPassWord";
            txtPassWord.Size = new Size(197, 23);
            txtPassWord.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(319, 69);
            label1.Name = "label1";
            label1.Size = new Size(155, 15);
            label1.TabIndex = 3;
            label1.Text = "Hệ thống quản lý chung cư ";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(829, 448);
            Controls.Add(label1);
            Controls.Add(txtPassWord);
            Controls.Add(txtUser);
            Controls.Add(btnLogin);
            Name = "LoginForm";
            Text = "Đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private TextBox txtUser;
        private TextBox txtPassWord;
        private Label label1;
    }
}