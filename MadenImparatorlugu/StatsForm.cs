using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.IO;

namespace MadenImparatorlugu
{
    public partial class StatsForm : Form
    {
        public StatsForm()
        {
            InitializeComponent();
        }

        private Player player = new Player();

        public StatsForm(int userId) : this()
        {
            player = Database.GetPlayer(userId);

            lblStatsPlayer.Text = "Oyuncu: " + player.Username;
            lblStatsMoney.Text = "Para: " + player.Money + " ₺";
            lblStatsScore.Text = "Puan: " + player.Score;
            lblStatsLevel.Text = "Seviye: " + player.Level;

            lblStatsPickaxe.Text = "Kazma Seviyesi: " + player.PickaxeLevel;
            lblStatsMachine.Text = "Makine Sayısı: " + player.MachineCount;

            CreateChart();
        }

        private void CreateChart()
        {
            Chart chart = new Chart();
            chart.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea();
            area.AxisY.Minimum = 0;
            area.AxisY.Title = "Maden Adedi";
            area.AxisX.Interval = 1;

            chart.ChartAreas.Add(area);

            Series series = new Series("Maden Miktarı");
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            series.Points.AddXY(1, player.Copper);
            series.Points.AddXY(2, player.Silver);
            series.Points.AddXY(3, player.Gold);

            series.Points[0].AxisLabel = "Bakır";
            series.Points[1].AxisLabel = "Gümüş";
            series.Points[2].AxisLabel = "Altın";

            series.Points[0].Color = Color.Peru;
            series.Points[1].Color = Color.Silver;
            series.Points[2].Color = Color.Goldenrod;

            chart.Series.Add(series);
            chart.Titles.Add("Maden Envanteri");

            pnlChart.Controls.Add(chart);
        }

        private void StatsForm_Load(object sender, EventArgs e)
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Metin Dosyası (*.txt)|*.txt";
            dialog.FileName = "maden_istatistikleri.txt";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                string report = $@"MADEN İMPARATORLUĞU

                Oyuncu: {player.Username}
                Para: {player.Money} ₺
                Puan: {player.Score}
                Seviye: {player.Level}

                Bakır: {player.Copper}
                Gümüş: {player.Silver}
                Altın: {player.Gold}
                
                Kazma Seviyesi: {player.PickaxeLevel}
                Makine Sayısı: {player.MachineCount}

                Tarih: {DateTime.Now}";

                try
                {
                    File.WriteAllText(dialog.FileName, report);
                    MessageBox.Show("İstatistikler kaydedildi!");
                }
                catch (Exception)
                {
                    MessageBox.Show("Dosya kaydedilemedi!");
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
