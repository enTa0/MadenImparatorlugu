using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MadenImparatorlugu
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private int userId;
        private string username = "";

        public MainMenuForm(int id, string name) : this()
        {
            userId = id;
            username = name;

            lblWelcome.Text = "Hoş geldin, " + username + "!";
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (GameForm game = new GameForm(userId))
            {
                game.ShowDialog();
            }

            this.Show();
        }

        private void btnStats_Click(object sender, EventArgs e)
        {
            this.Hide();

            using (StatsForm stats = new StatsForm(userId))
            {
                stats.ShowDialog();
            }

            this.Show();
        }
    }
}
