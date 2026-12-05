namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            //
            // lblUser
            //
            lblUser.AutoSize = true;
            lblUser.Location = new Point(30, 33);
            lblUser.Name = "lblUser";
            lblUser.Text = "Tài khoản";
            //
            // txtUser
            //
            txtUser.Location = new Point(120, 30);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(220, 27);
            //
            // lblPass
            //
            lblPass.AutoSize = true;
            lblPass.Location = new Point(30, 78);
            lblPass.Name = "lblPass";
            lblPass.Text = "Mật khẩu";
            //
            // txtPass
            //
            txtPass.Location = new Point(120, 75);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(220, 27);
            txtPass.UseSystemPasswordChar = true;
            //
            // btnLogin
            //
            btnLogin.Location = new Point(120, 125);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(220, 36);
            btnLogin.Text = "Đăng nhập hệ thống";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            //
            // FormLogin
            //
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(380, 190);
            Controls.Add(lblUser);
            Controls.Add(txtUser);
            Controls.Add(lblPass);
            Controls.Add(txtPass);
            Controls.Add(btnLogin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblUser;
        private TextBox txtUser;
        private Label lblPass;
        private TextBox txtPass;
        private Button btnLogin;
    }
}