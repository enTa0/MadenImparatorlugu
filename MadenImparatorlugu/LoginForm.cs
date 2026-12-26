using Microsoft.Data.Sqlite;

namespace MadenImparatorlugu
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (RegisterForm registerForm = new RegisterForm())
            {
                registerForm.ShowDialog();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            int userId = 0;

            using (SqliteConnection con =
                new SqliteConnection(Database.ConnectionString))
            {
                con.Open();

                string sql = @"SELECT Id, PasswordHash, PasswordSalt
                       FROM Users WHERE Username = @username";

                SqliteCommand cmd = new SqliteCommand(sql, con);
                cmd.Parameters.AddWithValue("@username", username);

                using (SqliteDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string hash = reader.GetString(1);
                        string salt = reader.GetString(2);

                        string enteredHash =
                            PasswordHelper.HashPassword(password, salt);

                        if (enteredHash == hash)
                        {
                            userId = reader.GetInt32(0);
                        }
                    }
                }
            }

            if (userId == 0)
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!");
                return;
            }

            this.Hide();

            using (MainMenuForm menu = new MainMenuForm(userId, username))
            {
                menu.ShowDialog();
            }

            txtPassword.Clear();
            this.Show();
        }
    }
}