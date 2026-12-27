namespace MadenImparatorlugu
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            lblTitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblPasswordAgain = new Label();
            txtPasswordAgain = new TextBox();
            btnRegister = new Button();
            btnBack = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.Goldenrod;
            lblTitle.Location = new Point(25, 160);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "OYUNCU KAYDI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.ForeColor = Color.White;
            lblUsername.Location = new Point(55, 210);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(92, 20);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Kullanıcı Adı";
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(37, 46, 61);
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.ForeColor = Color.White;
            txtUsername.Location = new Point(55, 235);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(390, 34);
            txtUsername.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.ForeColor = Color.White;
            lblPassword.Location = new Point(55, 275);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(39, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Şifre";
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(37, 46, 61);
            txtPassword.Font = new Font("Segoe UI", 12F);
            txtPassword.ForeColor = Color.White;
            txtPassword.Location = new Point(55, 300);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(390, 34);
            txtPassword.TabIndex = 4;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPasswordAgain
            // 
            lblPasswordAgain.AutoSize = true;
            lblPasswordAgain.ForeColor = Color.White;
            lblPasswordAgain.Location = new Point(55, 340);
            lblPasswordAgain.Name = "lblPasswordAgain";
            lblPasswordAgain.Size = new Size(83, 20);
            lblPasswordAgain.TabIndex = 5;
            lblPasswordAgain.Text = "Şifre Tekrar";
            // 
            // txtPasswordAgain
            // 
            txtPasswordAgain.BackColor = Color.FromArgb(37, 46, 61);
            txtPasswordAgain.Font = new Font("Segoe UI", 12F);
            txtPasswordAgain.ForeColor = Color.White;
            txtPasswordAgain.Location = new Point(55, 365);
            txtPasswordAgain.Name = "txtPasswordAgain";
            txtPasswordAgain.Size = new Size(390, 34);
            txtPasswordAgain.TabIndex = 6;
            txtPasswordAgain.UseSystemPasswordChar = true;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(234, 181, 77);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnRegister.ForeColor = Color.Black;
            btnRegister.Location = new Point(55, 415);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(390, 45);
            btnRegister.TabIndex = 7;
            btnRegister.Text = "Kayıt Ol";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(49, 62, 80);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(55, 470);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(390, 45);
            btnBack.TabIndex = 8;
            btnBack.Text = "Geri Dön";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(25, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(450, 130);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 20, 28);
            ClientSize = new Size(502, 578);
            Controls.Add(pictureBox1);
            Controls.Add(btnBack);
            Controls.Add(btnRegister);
            Controls.Add(txtPasswordAgain);
            Controls.Add(lblPasswordAgain);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtUsername);
            Controls.Add(lblUsername);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oyuncu Kaydı";
            Load += RegisterForm_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblPasswordAgain;
        private TextBox txtPasswordAgain;
        private Button btnRegister;
        private Button btnBack;
        private PictureBox pictureBox1;
    }
}