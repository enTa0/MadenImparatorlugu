using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MadenImparatorlugu
{
    public partial class ReflexForm : Form
    {
        public ReflexForm()
        {
            InitializeComponent();
        }

        private int direction = 1;
        public int Reward { get; private set; }
        private int speed = 7;
        private Random random = new Random();

        public ReflexForm(int level) : this()
        {
            if (level == 1)
            {
                speed = 7;
                pnlTarget.Width = 70;
            }
            else if (level == 2)
            {
                speed = 10;
                pnlTarget.Width = 45;
            }
            else
            {
                speed = 15;
                pnlTarget.Width = 30;
            }
        }
        private void ReflexForm_Load(object sender, EventArgs e)
        {

        }

        private void tmrReflex_Tick(object sender, EventArgs e)
        {
            pnlMarker.Left += speed * direction;

            if (pnlMarker.Right >= pnlTrack.ClientSize.Width)
            {
                pnlMarker.Left = pnlTrack.ClientSize.Width
                                 - pnlMarker.Width;

                direction = -1;
            }
            else if (pnlMarker.Left <= 0)
            {
                pnlMarker.Left = 0;
                direction = 1;
            }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            if (!tmrReflex.Enabled)
            {
                int maxX = pnlTrack.ClientSize.Width
                           - pnlTarget.Width - 30;

                pnlTarget.Left = random.Next(30, maxX + 1);

                pnlMarker.Left = 0;
                pnlMarker.BringToFront();

                direction = 1;

                tmrReflex.Start();
                btnAction.Text = "Durdur";
            }
            else
            {
                tmrReflex.Stop();

                int markerCenter = pnlMarker.Left
                                   + pnlMarker.Width / 2;

                if (markerCenter >= pnlTarget.Left &&
                    markerCenter <= pnlTarget.Right)
                {
                    Reward = 10;
                    MessageBox.Show("Başarılı! +10 maden");
                }
                else
                {
                    Reward = 1;
                    MessageBox.Show("Kaçırdın! +1 maden");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
