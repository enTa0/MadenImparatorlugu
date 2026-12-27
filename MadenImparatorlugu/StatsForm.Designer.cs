namespace MadenImparatorlugu
{
    partial class StatsForm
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
            lblStatsPlayer = new Label();
            lblStatsMoney = new Label();
            lblStatsScore = new Label();
            lblStatsLevel = new Label();
            lblStatsPickaxe = new Label();
            lblStatsMachine = new Label();
            pnlChart = new Panel();
            btnExport = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.Goldenrod;
            lblTitle.Location = new Point(25, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(368, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "OYUNCU İSTATİSTİKLERİ";
            // 
            // lblStatsPlayer
            // 
            lblStatsPlayer.AutoSize = true;
            lblStatsPlayer.Font = new Font("Segoe UI", 10.8F);
            lblStatsPlayer.ForeColor = Color.White;
            lblStatsPlayer.Location = new Point(25, 68);
            lblStatsPlayer.Name = "lblStatsPlayer";
            lblStatsPlayer.Size = new Size(77, 25);
            lblStatsPlayer.TabIndex = 1;
            lblStatsPlayer.Text = "Oyuncu:";
            // 
            // lblStatsMoney
            // 
            lblStatsMoney.AutoSize = true;
            lblStatsMoney.Font = new Font("Segoe UI", 10.8F);
            lblStatsMoney.ForeColor = Color.White;
            lblStatsMoney.Location = new Point(265, 68);
            lblStatsMoney.Name = "lblStatsMoney";
            lblStatsMoney.Size = new Size(49, 25);
            lblStatsMoney.TabIndex = 2;
            lblStatsMoney.Text = "Para:";
            // 
            // lblStatsScore
            // 
            lblStatsScore.AutoSize = true;
            lblStatsScore.Font = new Font("Segoe UI", 10.8F);
            lblStatsScore.ForeColor = Color.White;
            lblStatsScore.Location = new Point(440, 68);
            lblStatsScore.Name = "lblStatsScore";
            lblStatsScore.Size = new Size(55, 25);
            lblStatsScore.TabIndex = 3;
            lblStatsScore.Text = "Puan:";
            // 
            // lblStatsLevel
            // 
            lblStatsLevel.AutoSize = true;
            lblStatsLevel.Font = new Font("Segoe UI", 10.8F);
            lblStatsLevel.ForeColor = Color.White;
            lblStatsLevel.Location = new Point(25, 96);
            lblStatsLevel.Name = "lblStatsLevel";
            lblStatsLevel.Size = new Size(66, 25);
            lblStatsLevel.TabIndex = 4;
            lblStatsLevel.Text = "Seviye:";
            // 
            // lblStatsPickaxe
            // 
            lblStatsPickaxe.AutoSize = true;
            lblStatsPickaxe.Font = new Font("Segoe UI", 10.8F);
            lblStatsPickaxe.ForeColor = Color.White;
            lblStatsPickaxe.Location = new Point(265, 96);
            lblStatsPickaxe.Name = "lblStatsPickaxe";
            lblStatsPickaxe.Size = new Size(135, 25);
            lblStatsPickaxe.TabIndex = 5;
            lblStatsPickaxe.Text = "Kazma Seviyesi:";
            // 
            // lblStatsMachine
            // 
            lblStatsMachine.AutoSize = true;
            lblStatsMachine.Font = new Font("Segoe UI", 10.8F);
            lblStatsMachine.ForeColor = Color.White;
            lblStatsMachine.Location = new Point(440, 96);
            lblStatsMachine.Name = "lblStatsMachine";
            lblStatsMachine.Size = new Size(122, 25);
            lblStatsMachine.TabIndex = 6;
            lblStatsMachine.Text = "Makine Sayısı:";
            // 
            // pnlChart
            // 
            pnlChart.BackColor = Color.FromArgb(28, 36, 49);
            pnlChart.ForeColor = SystemColors.ControlText;
            pnlChart.Location = new Point(25, 130);
            pnlChart.Name = "pnlChart";
            pnlChart.Size = new Size(650, 290);
            pnlChart.TabIndex = 7;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(234, 181, 77);
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnExport.Location = new Point(25, 440);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(310, 40);
            btnExport.TabIndex = 8;
            btnExport.Text = "İstatistikleri Kaydet";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(49, 62, 80);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(365, 440);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(310, 40);
            btnBack.TabIndex = 9;
            btnBack.Text = "Geri Dön";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // StatsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 20, 28);
            ClientSize = new Size(702, 493);
            Controls.Add(btnBack);
            Controls.Add(btnExport);
            Controls.Add(pnlChart);
            Controls.Add(lblStatsMachine);
            Controls.Add(lblStatsPickaxe);
            Controls.Add(lblStatsLevel);
            Controls.Add(lblStatsScore);
            Controls.Add(lblStatsMoney);
            Controls.Add(lblStatsPlayer);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "StatsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oyuncu İstatistikleri";
            Load += StatsForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblStatsPlayer;
        private Label lblStatsMoney;
        private Label lblStatsScore;
        private Label lblStatsLevel;
        private Label lblStatsPickaxe;
        private Label lblStatsMachine;
        private Panel pnlChart;
        private Button btnExport;
        private Button btnBack;
    }
}