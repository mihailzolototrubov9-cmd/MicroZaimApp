using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MicroZaimApp
{
    public partial class RegisterForm : Form
    {
        public string CreatedLogin { get; private set; }

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            if (cmbRole.Items.Count > 0) cmbRole.SelectedIndex = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? "Клиент";

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Заполните все поля.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passHash = SecurityHelper.ComputeSha256(pass);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();

                    using (var checkCmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE login = @l;", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@l", login);
                        if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Логин уже занят!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    int? linkedClientId = null;
                    if (role == "Клиент")
                    {
                        // Генерируем уникальный случайный номер паспорта для каждого нового пользователя
                        string randomPassport = $"45{(new Random().Next(10, 99))} {(new Random().Next(100000, 999999))}";
                        string tempPassport = SecurityHelper.CaesarEncrypt(randomPassport, 3);

                        string insClient = "INSERT INTO clients (full_name, passport, phone, income, credit_score) VALUES (@fn, @pass, '+79000000000', 60000, 650); SELECT LAST_INSERT_ID();";
                        using (var cCmd = new MySqlCommand(insClient, conn))
                        {
                            cCmd.Parameters.AddWithValue("@fn", fullName);
                            cCmd.Parameters.AddWithValue("@pass", tempPassport);
                            linkedClientId = Convert.ToInt32(cCmd.ExecuteScalar());
                        }
                    }

                    string sql = "INSERT INTO users (login, password_hash, full_name, role, client_id) VALUES (@l, @h, @fn, @r, @cid);";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@l", login);
                        cmd.Parameters.AddWithValue("@h", passHash);
                        cmd.Parameters.AddWithValue("@fn", fullName);
                        cmd.Parameters.AddWithValue("@r", role);
                        cmd.Parameters.AddWithValue("@cid", linkedClientId.HasValue ? (object)linkedClientId.Value : DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    LoanService.WriteAuditLog(conn, "Регистрация", $"Создан пользователь {login} ({role}).");
                }

                CreatedLogin = login;
                MessageBox.Show("Регистрация успешна!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка БД:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

      
        
            private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            // Проверяем текущее состояние маскировки пароля
            if (txtPassword.PasswordChar == '•')
            {
                // Отключаем маскировку — текст становится виден
                txtPassword.PasswordChar = '\0';
                btnTogglePassword.Text = "Скрыть";
            }
            else
            {
                // Включаем скрытие точками обратно
                txtPassword.PasswordChar = '•';
                btnTogglePassword.Text = "Показать";
            }
        
    }

        private void txtFullName_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Разрешаем только буквы (русские и английские), пробел и Backspace
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)8)
            {
                e.Handled = true; // Блокируем цифры и символы
            }
    }
}
}
