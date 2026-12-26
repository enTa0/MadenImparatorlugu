using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MadenImparatorlugu
{
    public partial class GameForm : Form
    {
        public GameForm()
        {
            InitializeComponent();
        }
        private Player player = new Player();

        public GameForm(int userId) : this()
        {
            player = Database.GetPlayer(userId);
            UpdateDisplay();
            tmrProduction.Start();
        }

        private void UpdateDisplay()
        {
            lblPlayer.Text = "Oyuncu: " + player.Username;
            lblMoney.Text = "Para: " + player.Money + " ₺";
            lblScore.Text = "Puan: " + player.Score;
            lblLevel.Text = "Seviye: " + player.Level;

            lblCopper.Text = "Bakır: " + player.Copper;
            lblSilver.Text = "Gümüş: " + player.Silver;
            lblGold.Text = "Altın: " + player.Gold;

            lblPickaxe.Text = "Kazma Seviyesi: " + player.PickaxeLevel;
            lblMachine.Text = "Makine Sayısı: " + player.MachineCount;

            lblMinePower.Text = "Tıklama başına: " + player.PickaxeLevel;
            lblProduction.Text = "Otomatik Üretim: " + player.MachineCount + "/sn";

            if (player.Level == 1)
            {
                lblCurrentOre.Text = "Bakır Madeni";
                lblCurrentOre.ForeColor = Color.Peru;

                lblNextLevel.Text = "Sonraki Seviye: 500 Puan";

                prgLevel.Value = player.Score * 100 / 500;
            }
            else if (player.Level == 2)
            {
                lblCurrentOre.Text = "Bakır ve Gümüş Madeni";
                lblCurrentOre.ForeColor = Color.Silver;

                lblNextLevel.Text = "Sonraki Seviye: 2000 Puan";

                prgLevel.Value = (player.Score - 500) * 100 / 1500;
            }
            else
            {
                lblCurrentOre.Text = "Bakır, Gümüş ve Altın";
                lblCurrentOre.ForeColor = Color.Goldenrod;

                lblNextLevel.Text = "Maksimum Seviyeye Ulaşıldı!";

                prgLevel.Value = 100;
            }

            btnUpgradePickaxe.Text = "Kazmayı Geliştir (" + player.PickaxeCost + " ₺)";

            btnBuyMachine.Text = "Makine Al (" + player.MachineCost + " ₺)";
        }

        private void GameForm_Load(object sender, EventArgs e)
        {

        }

        private void btnMine_Click(object sender, EventArgs e)
        {
            string ore = player.Mine(player.PickaxeLevel);

            lblMiningFeedback.Text = "+" + player.PickaxeLevel + " " + ore + " kazıldı!";

            UpdateDisplay();
        }

        private void btnSell_Click(object sender, EventArgs e)
        {
            int income = player.SellOres();

            if (income == 0)
            {
                MessageBox.Show("Satılacak maden bulunmuyor!");
                return;
            }

            UpdateDisplay();
            MessageBox.Show(income + " ₺ kazandınız!");
        }

        private void btnUpgradePickaxe_Click(object sender, EventArgs e)
        {
            if (player.UpgradePickaxe())
            {
                UpdateDisplay();
            }
            else
            {
                MessageBox.Show("Yetersiz bakiye!");
            }
        }

        private void btnBuyMachine_Click(object sender, EventArgs e)
        {
            if (player.BuyMachine())
            {
                UpdateDisplay();
            }
            else
            {
                MessageBox.Show("Yetersiz bakiye!");
            }
        }

        private void tmrProduction_Tick(object sender, EventArgs e)
        {
            if (player.MachineCount > 0)
            {
                player.Mine(player.MachineCount);
                UpdateDisplay();
            }
        }

        private void btnReflex_Click(object sender, EventArgs e)
        {
            tmrProduction.Stop();

            using (ReflexForm reflex = new ReflexForm(player.Level))
            {
                if (reflex.ShowDialog() == DialogResult.OK)
                {
                    player.Mine(reflex.Reward);
                    UpdateDisplay();
                }
            }

            tmrProduction.Start();
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            Database.SavePlayer(player);
            MessageBox.Show("Oyun kaydedildi!");
        }

        private void menuBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            tmrProduction.Stop();

            try
            {
                Database.SavePlayer(player);
            }
            catch (Exception)
            {
                MessageBox.Show("Oyun kaydedilemedi!");
                e.Cancel = true;
                tmrProduction.Start();
            }
        }
    }
}
