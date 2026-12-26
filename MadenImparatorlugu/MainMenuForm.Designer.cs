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
            lblTitle = new Label();
            lblWelcome = new Label();
            btnPlay = new Button();
            btnStats = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.Goldenrod;
            lblTitle.Location = new Point(55, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(392, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MADEN İMPARATORLUĞU";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(90, 90);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(112, 28);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Hoş geldin!";
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.Goldenrod;
            btnPlay.Location = new Point(90, 140);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(300, 45);
            btnPlay.TabIndex = 2;
            btnPlay.Text = "Oyuna Başla";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStats
            // 
            btnStats.BackColor = Color.Gainsboro;
            btnStats.Location = new Point(90, 200);
            btnStats.Name = "btnStats";
            btnStats.Size = new Size(300, 45);
            btnStats.TabIndex = 3;
            btnStats.Text = "İstatistikler";
            btnStats.UseVisualStyleBackColor = false;
            btnStats.Click += btnStats_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Gainsboro;
            btnLogout.Location = new Point(90, 260);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(300, 45);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Oturumu Kapat";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 37, 45);
            ClientSize = new Size(482, 373);
            Controls.Add(btnLogout);
            Controls.Add(btnStats);
            Controls.Add(btnPlay);
            Controls.Add(lblWelcome);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainMenuForm";
            Load += MainMenuForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblWelcome;
        private Button btnPlay;
        private Button btnStats;
        private Button btnLogout;
    }
}