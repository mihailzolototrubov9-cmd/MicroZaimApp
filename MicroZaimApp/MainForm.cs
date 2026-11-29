using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO;

namespace MicroZaimApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblOperatorHeader.Text = $"Оператор: {AppSession.FullName}";
            cmbAppStatusFilter.SelectedIndex = 0;

            BankUiHelper.StyleDataGrid(dgvApplications);
            BankUiHelper.StyleDataGrid(dgvContracts);
            BankUiHelper.StyleDataGrid(dgvPayments);
            BankUiHelper.StyleDataGrid(dgvClients);
            BankUiHelper.StyleDataGrid(dgvUsers);
            BankUiHelper.StyleDataGrid(dgvAuditLogs);

            ApplyRolePermissions();
            RefreshAll();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAppSearch_Click(object sender, EventArgs e)
        {
            LoadApplications();
        }

        private void btnAppShowAll_Click(object sender, EventArgs e)
        {
            txtAppSearch.Clear();
            cmbAppStatusFilter.SelectedIndex = 0;
            LoadApplications();
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = AppSession.Role == "Администратор";
            if (!isAdmin)
            {
                tabMain.TabPages.Remove(tabAdmin);
                btnDeleteApp.Enabled = false;
                btnDeleteApp.Visible = false;
            }
        }

        private void RefreshAll()
        {
            LoadApplications();
            LoadContracts();
            LoadClients();
            if (AppSession.Role == "Администратор")
            {
                LoadUsers();
                LoadAuditLogs();
            }
        }

        private void LoadApplications()
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string search = txtAppSearch.Text.Trim();
                    string statusFilter = cmbAppStatusFilter.SelectedItem?.ToString() ?? "Все заявки";

                    string sql = @"SELECT a.id AS 'ID', c.full_name AS 'Клиент', lt.type_name AS 'Тип займа',
                                          a.amount AS 'Сумма (₽)', a.term AS 'Срок', a.status AS 'Статус',
                                          IFNULL(u.full_name, 'Не назначен') AS 'Сотрудник',
                                          IFNULL(ct.contract_number, '—') AS 'Договор',
                                          a.created_at AS 'Дата',
                                          IFNULL(a.decision_note, '') AS 'Заключение'
                                   FROM applications a
                                   JOIN clients c ON a.client_id = c.id
                                   JOIN loan_types lt ON a.loan_type_id = lt.id
                                   LEFT JOIN users u ON a.officer_id = u.id
                                   LEFT JOIN contracts ct ON ct.application_id = a.id
                                   WHERE c.full_name LIKE @search ";

                    if (statusFilter != "Все заявки")
                        sql += "AND a.status = @status ";

                    sql += "ORDER BY CASE WHEN a.status = 'Ожидает рассмотрения' THEN 0 ELSE 1 END, a.id DESC;";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@search", $"%{search}%");
                        if (statusFilter != "Все заявки")
                            cmd.Parameters.AddWithValue("@status", statusFilter);

                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvApplications.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvApplications_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0) return;
            var row = dgvApplications.SelectedRows[0];
            string id = row.Cells["ID"].Value?.ToString();
            string client = row.Cells["Клиент"].Value?.ToString();
            string amount = row.Cells["Сумма (₽)"].Value?.ToString();
            string status = (row.Cells["Статус"].Value?.ToString() ?? "").Trim();

            lblSelectedAppInfo.Text = $"Заявка №{id} | Заемщик: {client} | Сумма: {amount} ₽ | Статус: {status}";
            txtDecisionNote.Text = row.Cells["Заключение"].Value?.ToString() ?? "";

            // Кнопки доступны для необработанных заявок
            bool canDecide = status.Equals("Ожидает рассмотрения", StringComparison.OrdinalIgnoreCase);
            btnApproveApp.Enabled = canDecide;
            btnRejectApp.Enabled = canDecide;
        }

        private void btnCalcScoring_Click(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0) return;
            int appId = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT c.credit_score, c.income, a.amount, a.term, lt.interest_rate
                                   FROM applications a
                                   JOIN clients c ON a.client_id = c.id
                                   JOIN loan_types lt ON a.loan_type_id = lt.id
                                   WHERE a.id = @id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", appId);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                int score = r.GetInt32("credit_score");
                                decimal income = r.GetDecimal("income");
                                decimal amount = r.GetDecimal("amount");
                                int term = r.GetInt32("term");
                                decimal rate = r.GetDecimal("interest_rate");

                                var sched = LoanService.CalculateAnnuitySchedule(amount, rate, term, DateTime.Today);
                                decimal mPay = sched.Count > 0 ? sched[0].TotalPayment : 0m;
                                decimal pdn = income > 0 ? (mPay / income) * 100m : 100m;

                                string verdict = (score >= 580 && pdn <= 55m)
                                    ? $"Скоринг пройден: {score} баллов, ПДН = {pdn:F1}%. Одобрено."
                                    : $"Высокий риск: {score} баллов, ПДН = {pdn:F1}%. Отказ.";

                                txtDecisionNote.Text = verdict;
                                MessageBox.Show(verdict, "Скоринг", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnApproveApp_Click(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0) return;
            int appId = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Одобрить заявку и сформировать договор с графиком платежей?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                string contractNumber = LoanService.ApproveApplicationAndGenerateContract(
                    appId, AppSession.UserId, AppSession.FullName, txtDecisionNote.Text.Trim());

                RefreshAll();
                MessageBox.Show($"Заявка одобрена! Сформирован договор: {contractNumber}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                tabMain.SelectedTab = tabContracts;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRejectApp_Click(object sender, EventArgs e)
        {
            if (dgvApplications.SelectedRows.Count == 0) return;
            int appId = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = "UPDATE applications SET status = 'Отклонена', officer_id = @oid, decision_note = @note WHERE id = @id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@oid", AppSession.UserId);
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(txtDecisionNote.Text) ? "Отклонено" : txtDecisionNote.Text.Trim());
                        cmd.Parameters.AddWithValue("@id", appId);
                        cmd.ExecuteNonQuery();
                    }
                    LoanService.WriteAuditLog(conn, "Отклонение заявки", $"Заявка №{appId} отклонена.");
                }
                RefreshAll();
                MessageBox.Show("Заявка отклонена.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteApp_Click(object sender, EventArgs e)
        {
            if (AppSession.Role != "Администратор") return;
            if (dgvApplications.SelectedRows.Count == 0) return;
            int appId = Convert.ToInt32(dgvApplications.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM applications WHERE id = @id;", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", appId);
                        cmd.ExecuteNonQuery();
                    }
                    LoanService.WriteAuditLog(conn, "Удаление заявки", $"Удалена заявка №{appId}.");
                }
                RefreshAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadContracts()
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT ct.id AS 'ID', ct.contract_number AS 'Договор', c.full_name AS 'Заемщик',
                                          lt.type_name AS 'Тип займа', ct.amount AS 'Сумма (₽)', ct.interest_rate AS 'Ставка %',
                                          ct.term_months AS 'Срок', ct.monthly_payment AS 'Аннуитет (₽)',
                                          u.full_name AS 'Сотрудник', ct.issue_date AS 'Дата', ct.status AS 'Статус'
                                   FROM contracts ct
                                   JOIN clients c ON ct.client_id = c.id
                                   JOIN loan_types lt ON ct.loan_type_id = lt.id
                                   JOIN users u ON ct.officer_id = u.id
                                   ORDER BY ct.id DESC;";
                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        dgvContracts.DataSource = dt;
                    }
                }
            }
            catch { }
        }

        private void dgvContracts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvContracts.SelectedRows.Count == 0) return;
            int contractId = Convert.ToInt32(dgvContracts.SelectedRows[0].Cells["ID"].Value);
            string cNum = dgvContracts.SelectedRows[0].Cells["Договор"].Value?.ToString();

            lblContractDetails.Text = $"Договор {cNum} | График платежей:";
            LoadPaymentsForContract(contractId);
        }

        private void LoadPaymentsForContract(int contractId)
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT id AS 'ID', payment_number AS '№', due_date AS 'Дата',
                                          total_payment AS 'Сумма (₽)', principal_part AS 'Долг',
                                          interest_part AS 'Проценты', remaining_balance AS 'Остаток',
                                          payment_status AS 'Статус', paid_at AS 'Оплата'
                                   FROM payments
                                   WHERE contract_id = @cid
                                   ORDER BY payment_number ASC;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cid", contractId);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvPayments.DataSource = dt;
                        }
                    }
                }
            }
            catch { }
        }

        private void btnMarkPaymentPaid_Click(object sender, EventArgs e)
        {
            if (dgvPayments.SelectedRows.Count == 0 || dgvContracts.SelectedRows.Count == 0) return;
            int payId = Convert.ToInt32(dgvPayments.SelectedRows[0].Cells["ID"].Value);
            int contractId = Convert.ToInt32(dgvContracts.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("UPDATE payments SET payment_status = 'Оплачен', paid_at = NOW() WHERE id = @id;", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", payId);
                        cmd.ExecuteNonQuery();
                    }
                    LoanService.WriteAuditLog(conn, "Оплата", $"Зафиксирована оплата платежа ID={payId}.");
                }
                LoadPaymentsForContract(contractId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadClients()
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT id AS 'ID', full_name AS 'ФИО', passport AS 'Паспорт', phone AS 'Телефон', income AS 'Доход (₽)', credit_score AS 'Скоринг' FROM clients ORDER BY id DESC;";
                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        if (AppSession.Role == "Администратор")
                        {
                            foreach (DataRow row in dt.Rows)
                            {
                                string encrypted = row["Паспорт"]?.ToString() ?? "";
                                row["Паспорт"] = SecurityHelper.CaesarDecrypt(encrypted, 3);
                            }
                        }
                        dgvClients.DataSource = dt;
                    }
                }
            }
            catch { }
        }

        private void dgvClients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0) return;
            var r = dgvClients.SelectedRows[0];
            txtClName.Text = r.Cells["ФИО"].Value?.ToString() ?? "";
            string pVal = r.Cells["Паспорт"].Value?.ToString() ?? "";
            txtClPassport.Text = AppSession.Role == "Администратор" ? pVal : SecurityHelper.CaesarDecrypt(pVal, 3);
            txtClPhone.Text = r.Cells["Телефон"].Value?.ToString() ?? "";
            if (decimal.TryParse(r.Cells["Доход (₽)"].Value?.ToString(), out decimal inc))
                numClIncome.Value = Math.Min(numClIncome.Maximum, inc);
        }

        private void btnAddClient_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClName.Text) || string.IsNullOrWhiteSpace(txtClPassport.Text)) return;

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string encPass = SecurityHelper.CaesarEncrypt(txtClPassport.Text.Trim(), 3);
                    string sql = "INSERT INTO clients (full_name, passport, phone, income) VALUES (@fn, @p, @ph, @inc);";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", txtClName.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", encPass);
                        cmd.Parameters.AddWithValue("@ph", txtClPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@inc", numClIncome.Value);
                        cmd.ExecuteNonQuery();
                    }
                    LoanService.WriteAuditLog(conn, "Добавление клиента", $"Добавлен клиент {txtClName.Text.Trim()}.");
                }
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveClient_Click(object sender, EventArgs e)
        {
            if (dgvClients.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvClients.SelectedRows[0].Cells["ID"].Value);

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string encPass = SecurityHelper.CaesarEncrypt(txtClPassport.Text.Trim(), 3);
                    string sql = "UPDATE clients SET full_name=@fn, passport=@p, phone=@ph, income=@inc WHERE id=@id;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@fn", txtClName.Text.Trim());
                        cmd.Parameters.AddWithValue("@p", encPass);
                        cmd.Parameters.AddWithValue("@ph", txtClPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@inc", numClIncome.Value);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                LoadClients();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadUsers()
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT id AS 'ID', login AS 'Логин', full_name AS 'ФИО', role AS 'Роль', created_at AS 'Дата' FROM users ORDER BY id ASC;";
                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        dgvUsers.DataSource = dt;
                    }
                }
            }
            catch { }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (AppSession.Role != "Администратор") return;
            if (dgvUsers.SelectedRows.Count == 0) return;

            int uid = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["ID"].Value);
            string uLogin = dgvUsers.SelectedRows[0].Cells["Логин"].Value?.ToString();

            if (uid == AppSession.UserId)
            {
                MessageBox.Show("Нельзя удалить себя!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пользователя {uLogin}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("DELETE FROM users WHERE id = @id;", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", uid);
                        cmd.ExecuteNonQuery();
                    }
                    LoanService.WriteAuditLog(conn, "Удаление пользователя", $"Удален пользователь {uLogin}.");
                }
                LoadUsers();
                LoadAuditLogs();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAuditLogs()
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = "SELECT id AS 'ID', created_at AS 'Время', user_login AS 'Логин', user_role AS 'Роль', action_name AS 'Операция', details AS 'Подробности' FROM audit_logs ORDER BY id DESC LIMIT 100;";
                    using (var adapter = new MySqlDataAdapter(sql, conn))
                    {
                        var dt = new DataTable();
                        adapter.Fill(dt);
                        dgvAuditLogs.DataSource = dt;
                    }
                    dgvAuditLogs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
            }
            catch { }
        }

        private void txtClPhone_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtClPhone_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtClName_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            // Разрешаем только буквы (русские и английские), пробел и Backspace
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)8)
            {
                e.Handled = true; // Блокируем цифры и символы
            }
        }


        
        private void btnExportContract_Click(object sender, EventArgs e)
        {
            if (dgvContracts.CurrentRow == null)
            {
                MessageBox.Show("Выберите договор в таблице!");
                return;
            }

            try
            {
                string contractNum = "";
                string clientName = "";
                string amount = "";
                string date = "";

                // Умный поиск колонок по первому слову
                foreach (DataGridViewColumn col in dgvContracts.Columns)
                {
                    string header = col.HeaderText.ToLower();
                    if (header.Contains("договор")) contractNum = dgvContracts.CurrentRow.Cells[col.Index].Value.ToString();
                    if (header.Contains("заемщик") || header.Contains("клиент")) clientName = dgvContracts.CurrentRow.Cells[col.Index].Value.ToString();
                    if (header.Contains("сумма")) amount = dgvContracts.CurrentRow.Cells[col.Index].Value.ToString();
                    if (header.Contains("дата")) date = dgvContracts.CurrentRow.Cells[col.Index].Value.ToString();
                }

                // Создаем путь на Рабочем столе
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string fileName = Path.Combine(desktopPath, "Договор_" + contractNum + ".txt");

                // Записываем файл
                using (StreamWriter writer = new StreamWriter(fileName, false, System.Text.Encoding.UTF8))
                {
                    writer.WriteLine("=========================================");
                    writer.WriteLine("       КРЕДИТНЫЙ ДОГОВОР № " + contractNum);
                    writer.WriteLine("=========================================");
                    writer.WriteLine();
                    writer.WriteLine("Дата выдачи: " + date);
                    writer.WriteLine("БАНК: ООО «Микрозаймы»");
                    writer.WriteLine("ЗАЕМЩИК: " + clientName);
                    writer.WriteLine("СУММА ЗАЙМА: " + amount + " руб.");
                    writer.WriteLine();
                    writer.WriteLine("1. Банк предоставляет Заемщику денежные средства.");
                    writer.WriteLine("2. Заемщик обязуется вернуть сумму и уплатить проценты.");
                    writer.WriteLine("Подпись Банка: _________________");
                    writer.WriteLine("Подпись Заемщика: _______________");
                }

                // Открываем файл
                System.Diagnostics.Process.Start(fileName);
                MessageBox.Show("Договор создан на Рабочем столе!", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}


