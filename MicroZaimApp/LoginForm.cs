using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MicroZaimApp
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль.", "Авторизация", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = SecurityHelper.ComputeSha256(password);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT id, login, full_name, role, client_id FROM users WHERE login = @login AND password_hash = @hash;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@hash", passwordHash);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                AppSession.UserId = reader.GetInt32("id");
                                AppSession.Login = reader.GetString("login");
                                AppSession.FullName = reader.GetString("full_name");
                                AppSession.Role = reader.GetString("role");
                                AppSession.ClientId = reader.IsDBNull(reader.GetOrdinal("client_id")) ? (int?)null : reader.GetInt32("client_id");
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                        }
                    }

                    LoanService.WriteAuditLog(conn, "Вход в систему", $"Пользователь {AppSession.Login} вошёл с ролью «{AppSession.Role}».");
                }

                Hide();
                if (AppSession.Role == "Клиент")
                {
                    using (var clientForm = new ClientPortalForm()) clientForm.ShowDialog();
                }
                else
                {
                    using (var staffForm = new MainForm()) staffForm.ShowDialog();
                }
                AppSession.Clear();
                txtPassword.Clear();
                Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к MySQL:\n{ex.Message}", "Ошибка соединения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            using (var regForm = new RegisterForm())
            {
                if (regForm.ShowDialog() == DialogResult.OK && !string.IsNullOrEmpty(regForm.CreatedLogin))
                {
                    txtLogin.Text = regForm.CreatedLogin;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

       
            private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '•')
            {
                txtPassword.PasswordChar = '\0';
                btnTogglePassword.Text = "Скрыть";
            }
            else
            {
                txtPassword.PasswordChar = '•';
                btnTogglePassword.Text = "Показать";
            }
        }
    }
    
}
