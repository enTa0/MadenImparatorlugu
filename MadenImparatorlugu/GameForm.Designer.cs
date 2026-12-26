namespace MadenImparatorlugu
{
    partial class GameForm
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
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            menuGame = new ToolStripMenuItem();
            menuSave = new ToolStripMenuItem();
            menuBack = new ToolStripMenuItem();
            grpPlayer = new GroupBox();
            lblLevel = new Label();
            lblScore = new Label();
            lblMoney = new Label();
            lblPlayer = new Label();
            grpMining = new GroupBox();
            lblMiningFeedback = new Label();
            prgLevel = new ProgressBar();
            btnReflex = new Button();
            btnMine = new Button();
            lblMinePower = new Label();
            lblCurrentOre = new Label();
            grpInventory = new GroupBox();
            btnSell = new Button();
            lblGold = new Label();
            lblSilver = new Label();
            lblCopper = new Label();
            grpUpgrade = new GroupBox();
            lblNextLevel = new Label();
            lblProduction = new Label();
            btnBuyMachine = new Button();
            lblMachine = new Label();
            btnUpgradePickaxe = new Button();
            lblPickaxe = new Label();
            tmrProduction = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            grpPlayer.SuspendLayout();
            grpMining.SuspendLayout();
            grpInventory.SuspendLayout();
            grpUpgrade.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuGame });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1082, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuGame
            // 
            menuGame.DropDownItems.AddRange(new ToolStripItem[] { menuSave, menuBack });
            menuGame.Name = "menuGame";
            menuGame.Size = new Size(57, 24);
            menuGame.Text = "Oyun";
            // 
            // menuSave
            // 
            menuSave.Name = "menuSave";
            menuSave.Size = new Size(206, 26);
            menuSave.Text = "Kaydet";
            menuSave.Click += menuSave_Click;
            // 
            // menuBack
            // 
            menuBack.Name = "menuBack";
            menuBack.Size = new Size(206, 26);
            menuBack.Text = "Ana Menüye Dön";
            menuBack.Click += menuBack_Click;
            // 
            // grpPlayer
            // 
            grpPlayer.BackColor = Color.FromArgb(39, 47, 58);
            grpPlayer.Controls.Add(lblLevel);
            grpPlayer.Controls.Add(lblScore);
            grpPlayer.Controls.Add(lblMoney);
            grpPlayer.Controls.Add(lblPlayer);
            grpPlayer.ForeColor = Color.White;
            grpPlayer.Location = new Point(20, 42);
            grpPlayer.Name = "grpPlayer";
            grpPlayer.Size = new Size(1040, 90);
            grpPlayer.TabIndex = 1;
            grpPlayer.TabStop = false;
            grpPlayer.Text = "Oyuncu Bilgileri";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblLevel.Location = new Point(805, 35);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(81, 25);
            lblLevel.TabIndex = 3;
            lblLevel.Text = "Seviye: 1";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblScore.Location = new Point(545, 35);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(70, 25);
            lblScore.TabIndex = 2;
            lblScore.Text = "Puan: 0";
            // 
            // lblMoney
            // 
            lblMoney.AutoSize = true;
            lblMoney.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMoney.Location = new Point(285, 35);
            lblMoney.Name = "lblMoney";
            lblMoney.Size = new Size(79, 25);
            lblMoney.TabIndex = 1;
            lblMoney.Text = "Para: 0 ₺";
            // 
            // lblPlayer
            // 
            lblPlayer.AutoSize = true;
            lblPlayer.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPlayer.Location = new Point(25, 35);
            lblPlayer.Name = "lblPlayer";
            lblPlayer.Size = new Size(77, 25);
            lblPlayer.TabIndex = 0;
            lblPlayer.Text = "Oyuncu:";
            // 
            // grpMining
            // 
            grpMining.Controls.Add(lblMiningFeedback);
            grpMining.Controls.Add(prgLevel);
            grpMining.Controls.Add(btnReflex);
            grpMining.Controls.Add(btnMine);
            grpMining.Controls.Add(lblMinePower);
            grpMining.Controls.Add(lblCurrentOre);
            grpMining.ForeColor = Color.White;
            grpMining.Location = new Point(270, 148);
            grpMining.Name = "grpMining";
            grpMining.Size = new Size(500, 430);
            grpMining.TabIndex = 2;
            grpMining.TabStop = false;
            grpMining.Text = "Madencilik";
            // 
            // lblMiningFeedback
            // 
            lblMiningFeedback.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblMiningFeedback.ForeColor = Color.Goldenrod;
            lblMiningFeedback.Location = new Point(50, 360);
            lblMiningFeedback.Name = "lblMiningFeedback";
            lblMiningFeedback.Size = new Size(400, 28);
            lblMiningFeedback.TabIndex = 5;
            lblMiningFeedback.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // prgLevel
            // 
            prgLevel.Location = new Point(50, 395);
            prgLevel.Name = "prgLevel";
            prgLevel.Size = new Size(400, 16);
            prgLevel.TabIndex = 4;
            // 
            // btnReflex
            // 
            btnReflex.BackColor = Color.Gainsboro;
            btnReflex.ForeColor = Color.Black;
            btnReflex.Location = new Point(50, 305);
            btnReflex.Name = "btnReflex";
            btnReflex.Size = new Size(400, 50);
            btnReflex.TabIndex = 3;
            btnReflex.Text = "Refleks Mini Oyunu";
            btnReflex.UseVisualStyleBackColor = false;
            btnReflex.Click += btnReflex_Click;
            // 
            // btnMine
            // 
            btnMine.BackColor = Color.Goldenrod;
            btnMine.Cursor = Cursors.Hand;
            btnMine.FlatStyle = FlatStyle.Flat;
            btnMine.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnMine.ForeColor = Color.Black;
            btnMine.Location = new Point(50, 125);
            btnMine.Name = "btnMine";
            btnMine.Size = new Size(400, 160);
            btnMine.TabIndex = 2;
            btnMine.Text = "⛏ MADEN KAZ";
            btnMine.UseVisualStyleBackColor = false;
            btnMine.Click += btnMine_Click;
            // 
            // lblMinePower
            // 
            lblMinePower.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMinePower.Location = new Point(20, 80);
            lblMinePower.Name = "lblMinePower";
            lblMinePower.Size = new Size(460, 30);
            lblMinePower.TabIndex = 1;
            lblMinePower.Text = "Tıklama başına: 1";
            lblMinePower.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCurrentOre
            // 
            lblCurrentOre.BackColor = Color.FromArgb(29, 33, 41);
            lblCurrentOre.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblCurrentOre.ForeColor = Color.Goldenrod;
            lblCurrentOre.Location = new Point(20, 30);
            lblCurrentOre.Name = "lblCurrentOre";
            lblCurrentOre.Size = new Size(460, 45);
            lblCurrentOre.TabIndex = 0;
            lblCurrentOre.Text = "Bakır Madeni";
            lblCurrentOre.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpInventory
            // 
            grpInventory.BackColor = Color.FromArgb(39, 47, 58);
            grpInventory.Controls.Add(btnSell);
            grpInventory.Controls.Add(lblGold);
            grpInventory.Controls.Add(lblSilver);
            grpInventory.Controls.Add(lblCopper);
            grpInventory.ForeColor = Color.White;
            grpInventory.Location = new Point(20, 148);
            grpInventory.Name = "grpInventory";
            grpInventory.Size = new Size(230, 430);
            grpInventory.TabIndex = 3;
            grpInventory.TabStop = false;
            grpInventory.Text = "Envanter";
            // 
            // btnSell
            // 
            btnSell.BackColor = Color.Goldenrod;
            btnSell.ForeColor = Color.Black;
            btnSell.Location = new Point(20, 350);
            btnSell.Name = "btnSell";
            btnSell.Size = new Size(190, 45);
            btnSell.TabIndex = 3;
            btnSell.Text = "Madenleri Sat";
            btnSell.UseVisualStyleBackColor = false;
            btnSell.Click += btnSell_Click;
            // 
            // lblGold
            // 
            lblGold.AutoSize = true;
            lblGold.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblGold.ForeColor = Color.Goldenrod;
            lblGold.Location = new Point(20, 195);
            lblGold.Name = "lblGold";
            lblGold.Size = new Size(92, 31);
            lblGold.TabIndex = 2;
            lblGold.Text = "Altın: 0";
            // 
            // lblSilver
            // 
            lblSilver.AutoSize = true;
            lblSilver.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblSilver.ForeColor = Color.Silver;
            lblSilver.Location = new Point(20, 120);
            lblSilver.Name = "lblSilver";
            lblSilver.Size = new Size(114, 31);
            lblSilver.TabIndex = 1;
            lblSilver.Text = "Gümüş: 0";
            // 
            // lblCopper
            // 
            lblCopper.AutoSize = true;
            lblCopper.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblCopper.ForeColor = Color.Peru;
            lblCopper.Location = new Point(20, 45);
            lblCopper.Name = "lblCopper";
            lblCopper.Size = new Size(96, 31);
            lblCopper.TabIndex = 0;
            lblCopper.Text = "Bakır: 0";
            // 
            // grpUpgrade
            // 
            grpUpgrade.BackColor = Color.FromArgb(39, 47, 58);
            grpUpgrade.Controls.Add(lblNextLevel);
            grpUpgrade.Controls.Add(lblProduction);
            grpUpgrade.Controls.Add(btnBuyMachine);
            grpUpgrade.Controls.Add(lblMachine);
            grpUpgrade.Controls.Add(btnUpgradePickaxe);
            grpUpgrade.Controls.Add(lblPickaxe);
            grpUpgrade.ForeColor = Color.White;
            grpUpgrade.Location = new Point(790, 148);
            grpUpgrade.Name = "grpUpgrade";
            grpUpgrade.Size = new Size(270, 430);
            grpUpgrade.TabIndex = 4;
            grpUpgrade.TabStop = false;
            grpUpgrade.Text = "Yükseltmeler";
            // 
            // lblNextLevel
            // 
            lblNextLevel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblNextLevel.Location = new Point(20, 310);
            lblNextLevel.Name = "lblNextLevel";
            lblNextLevel.Size = new Size(230, 60);
            lblNextLevel.TabIndex = 5;
            lblNextLevel.Text = "Sonraki Seviye: 100 Puan";
            lblNextLevel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblProduction
            // 
            lblProduction.AutoSize = true;
            lblProduction.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblProduction.Location = new Point(20, 270);
            lblProduction.Name = "lblProduction";
            lblProduction.Size = new Size(189, 25);
            lblProduction.TabIndex = 4;
            lblProduction.Text = "Otomatik Üretim: 0/sn";
            // 
            // btnBuyMachine
            // 
            btnBuyMachine.BackColor = Color.Goldenrod;
            btnBuyMachine.ForeColor = Color.Black;
            btnBuyMachine.Location = new Point(20, 185);
            btnBuyMachine.Name = "btnBuyMachine";
            btnBuyMachine.Size = new Size(230, 50);
            btnBuyMachine.TabIndex = 3;
            btnBuyMachine.Text = "Makine Al (100 ₺)";
            btnBuyMachine.UseVisualStyleBackColor = false;
            btnBuyMachine.Click += btnBuyMachine_Click;
            // 
            // lblMachine
            // 
            lblMachine.AutoSize = true;
            lblMachine.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblMachine.Location = new Point(20, 150);
            lblMachine.Name = "lblMachine";
            lblMachine.Size = new Size(137, 25);
            lblMachine.TabIndex = 2;
            lblMachine.Text = "Makine Sayısı: 0";
            // 
            // btnUpgradePickaxe
            // 
            btnUpgradePickaxe.BackColor = Color.Goldenrod;
            btnUpgradePickaxe.ForeColor = Color.Black;
            btnUpgradePickaxe.Location = new Point(20, 70);
            btnUpgradePickaxe.Name = "btnUpgradePickaxe";
            btnUpgradePickaxe.Size = new Size(230, 50);
            btnUpgradePickaxe.TabIndex = 1;
            btnUpgradePickaxe.Text = "Kazmayı Geliştir (50 ₺)";
            btnUpgradePickaxe.UseVisualStyleBackColor = false;
            btnUpgradePickaxe.Click += btnUpgradePickaxe_Click;
            // 
            // lblPickaxe
            // 
            lblPickaxe.AutoSize = true;
            lblPickaxe.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblPickaxe.Location = new Point(20, 35);
            lblPickaxe.Name = "lblPickaxe";
            lblPickaxe.Size = new Size(150, 25);
            lblPickaxe.TabIndex = 0;
            lblPickaxe.Text = "Kazma Seviyesi: 1";
            // 
            // tmrProduction
            // 
            tmrProduction.Interval = 1000;
            tmrProduction.Tick += tmrProduction_Tick;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 37, 45);
            ClientSize = new Size(1082, 603);
            Controls.Add(grpUpgrade);
            Controls.Add(grpInventory);
            Controls.Add(grpMining);
            Controls.Add(grpPlayer);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Maden İmparatorluğu - Oyun";
            FormClosing += GameForm_FormClosing;
            Load += GameForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            grpPlayer.ResumeLayout(false);
            grpPlayer.PerformLayout();
            grpMining.ResumeLayout(false);
            grpInventory.ResumeLayout(false);
            grpInventory.PerformLayout();
            grpUpgrade.ResumeLayout(false);
            grpUpgrade.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuGame;
        private ToolStripMenuItem menuSave;
        private ToolStripMenuItem menuBack;
        private GroupBox grpPlayer;
        private Label lblLevel;
        private Label lblScore;
        private Label lblMoney;
        private Label lblPlayer;
        private GroupBox grpMining;
        private GroupBox grpInventory;
        private GroupBox grpUpgrade;
        private Button btnReflex;
        private Button btnMine;
        private Label lblMinePower;
        private Label lblCurrentOre;
        private Button btnSell;
        private Label lblGold;
        private Label lblSilver;
        private Label lblCopper;
        private Label lblNextLevel;
        private Label lblProduction;
        private Button btnBuyMachine;
        private Label lblMachine;
        private Button btnUpgradePickaxe;
        private Label lblPickaxe;
        private System.Windows.Forms.Timer tmrProduction;
        private ProgressBar prgLevel;
        private Label lblMiningFeedback;
    }
}