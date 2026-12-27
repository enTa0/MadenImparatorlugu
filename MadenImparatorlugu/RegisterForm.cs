using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace MadenImparatorlugu
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "" || password == "")
            {
                MessageBox.Show("Boş alan bırakmayınız!");
                return;
            }

            if (password != txtPasswordAgain.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor!");
                return;
            }

            string salt = PasswordHelper.CreateSalt();
            string hash = PasswordHelper.HashPassword(password, salt);

            try
            {
                using (SqliteConnection con =
                    new SqliteConnection(Database.ConnectionString))
                {
                    con.Open();

                    string sql = @"INSERT INTO Users
                (Username, PasswordHash, PasswordSalt)
                VALUES (@username, @hash, @salt)";

                    SqliteCommand cmd = new SqliteCommand(sql, con);

                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@hash", hash);
                    cmd.Parameters.AddWithValue("@salt", salt);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Kayıt başarılı!");
                    this.Close();
                }
            }
            catch (SqliteException ex)
            {
                if (ex.SqliteExtendedErrorCode == 2067)
                    MessageBox.Show("Bu kullanıcı adı zaten mevcut!");
                else
                    MessageBox.Show("Veritabanı hatası!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
