namespace MadenImparatorlugu
{
    partial class ReflexForm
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
            lblTitle = new Label();
            lblInfo = new Label();
            pnlTrack = new Panel();
            pnlMarker = new Panel();
            pnlTarget = new Panel();
            btnAction = new Button();
            tmrReflex = new System.Windows.Forms.Timer(components);
            pnlTrack.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.Goldenrod;
            lblTitle.Location = new Point(90, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(327, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HASSAS MADENCİLİK";
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblInfo.ForeColor = Color.White;
            lblInfo.Location = new Point(40, 60);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(257, 25);
            lblInfo.TabIndex = 1;
            lblInfo.Text = "Göstergeyi yeşil alanda durdur!";
            // 
            // pnlTrack
            // 
            pnlTrack.BackColor = Color.FromArgb(37, 46, 61);
            pnlTrack.Controls.Add(pnlMarker);
            pnlTrack.Controls.Add(pnlTarget);
            pnlTrack.ForeColor = Color.Gray;
            pnlTrack.Location = new Point(40, 95);
            pnlTrack.Name = "pnlTrack";
            pnlTrack.Size = new Size(380, 44);
            pnlTrack.TabIndex = 2;
            // 
            // pnlMarker
            // 
            pnlMarker.BackColor = Color.WhiteSmoke;
            pnlMarker.Location = new Point(0, 0);
            pnlMarker.Name = "pnlMarker";
            pnlMarker.Size = new Size(8, 44);
            pnlMarker.TabIndex = 1;
            // 
            // pnlTarget
            // 
            pnlTarget.BackColor = Color.FromArgb(42, 157, 105);
            pnlTarget.Location = new Point(155, 4);
            pnlTarget.Name = "pnlTarget";
            pnlTarget.Size = new Size(70, 36);
            pnlTarget.TabIndex = 0;
            // 
            // btnAction
            // 
            btnAction.BackColor = Color.FromArgb(234, 181, 77);
            btnAction.FlatAppearance.BorderSize = 0;
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnAction.ForeColor = Color.Black;
            btnAction.Location = new Point(40, 165);
            btnAction.Name = "btnAction";
            btnAction.Size = new Size(380, 45);
            btnAction.TabIndex = 3;
            btnAction.Text = "Başlat";
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Click += btnAction_Click;
            // 
            // tmrReflex
            // 
            tmrReflex.Interval = 25;
            tmrReflex.Tick += tmrReflex_Tick;
            // 
            // ReflexForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(16, 20, 28);
            ClientSize = new Size(462, 243);
            Controls.Add(btnAction);
            Controls.Add(pnlTrack);
            Controls.Add(lblInfo);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "ReflexForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Refleks Mini Oyunu";
            Load += ReflexForm_Load;
            pnlTrack.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblInfo;
        private Panel pnlTrack;
        private Panel pnlTarget;
        private Button btnAction;
        private Panel pnlMarker;
        private System.Windows.Forms.Timer tmrReflex;
    }
}