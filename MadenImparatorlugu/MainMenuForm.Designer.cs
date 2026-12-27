namespace MadenImparatorlugu
{
    partial class MainMenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenuForm));
            lblTitle = new Label();
            lblWelcome = new Label();
            btnPlay = new Button();
            btnStats = new Button();
            btnLogout = new Button();
            picMine = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picMine).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.Goldenrod;
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(450, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MADEN İMPARATORLUĞU";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(25, 225);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(450, 30);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Hoş geldin!";
            lblWelcome.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.FromArgb(234, 181, 77);
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.FlatStyle = FlatStyle.Flat;
            btnPlay.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnPlay.ForeColor = Color.Black;
            btnPlay.Location = new Point(25, 275);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(450, 45);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "Oyuna Başla";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStats
            // 
            btnStats.BackColor = Color.FromArgb(49, 62, 80);
            btnStats.FlatAppearance.BorderSize = 0;
            btnStats.FlatStyle = FlatStyle.Flat;
            btnStats.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnStats.ForeColor = Color.White;
            btnStats.Location = new Point(25, 335);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(450, 45);
            btnStats.TabIndex = 3;
            btnStats.Text = "İstatistikler";
            btnStats.UseVisualStyleBackColor = false;
            btnStats.Click += btnStats_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(37, 46, 61);
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(25, 395);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(450, 45);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Oturumu Kapat";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // picMine
            // 
            picMine.BackgroundImage = (Image)resources.GetObject("picMine.BackgroundImage");
            picMine.BackgroundImageLayout = ImageLayout.Stretch;
            picMine.Location = new Point(25, 70);
            picMine.Name = "picMine";
            picMine.Size = new Size(450, 140);
            picMine.SizeMode = PictureBoxSizeMode.StretchImage;
            picMine.TabIndex = 5;
            picMine.TabStop = false;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 20, 28);
            ClientSize = new Size(502, 483);
            Controls.Add(picMine);
            Controls.Add(btnLogout);
            Controls.Add(btnStats);
            Controls.Add(btnPlay);
            Controls.Add(lblWelcome);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Maden İmparatorluğu - Ana Menü";
            Load += MainMenuForm_Load;
            ((System.ComponentModel.ISupportInitialize)picMine).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Label lblWelcome;
        private Button btnPlay;
        private Button btnStats;
        private Button btnLogout;
        private PictureBox picMine;
    }
}