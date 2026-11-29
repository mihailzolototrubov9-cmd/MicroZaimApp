using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace MicroZaimApp
{
    public partial class ClientPortalForm : Form
    {
        public ClientPortalForm()
        {
            InitializeComponent();
        }

        private void ClientPortalForm_Load(object sender, EventArgs e)
        {
            lblClientHeader.Text = $"Клиент: {AppSession.FullName}";
            BankUiHelper.StyleDataGrid(dgvMyApps);
            BankUiHelper.StyleDataGrid(dgvMySchedule);
            LoadLoanTypes();
            LoadClientProfile();
            LoadMyApplications();
            UpdatePreviewPayment();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void LoanParam_Changed(object sender, EventArgs e)
        {
            UpdatePreviewPayment();
        }

        private void LoadLoanTypes()
        {
            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    cmbLoanType.Items.Clear();
                    using (var cmd = new MySqlCommand("SELECT id, type_name, interest_rate FROM loan_types ORDER BY id;", conn))
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            cmbLoanType.Items.Add(new LoanTypeItem(
                                r.GetInt32("id"),
                                r.GetString("type_name"),
                                r.GetDecimal("interest_rate")));
                        }
                    }
                    if (cmbLoanType.Items.Count > 0) cmbLoanType.SelectedIndex = 0;
                }
            }
            catch { }
        }

        private void LoadClientProfile()
        {
            txtClientName.Text = AppSession.FullName;
            if (!AppSession.ClientId.HasValue) return;

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new MySqlCommand("SELECT full_name, passport, phone, income FROM clients WHERE id = @id;", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", AppSession.ClientId.Value);
                        using (var r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                txtClientName.Text = r.GetString("full_name");
                                txtPassport.Text = SecurityHelper.CaesarDecrypt(r.GetString("passport"), 3);
                                txtPhone.Text = r.GetString("phone");
                                numIncome.Value = Math.Min(numIncome.Maximum, Math.Max(numIncome.Minimum, r.GetDecimal("income")));
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private void UpdatePreviewPayment()
        {
            if (cmbLoanType.SelectedItem is not LoanTypeItem item) return;
            var schedule = LoanService.CalculateAnnuitySchedule(numAmount.Value, item.Rate, (int)numTerm.Value, DateTime.Today);
            decimal mPay = schedule.Count > 0 ? schedule[0].TotalPayment : 0m;
            lblCalcPreview.Text = $"Ставка: {item.Rate:F1}% годовых\nПлатеж: {mPay:N2} ₽ / мес.";
        }

        private void btnSubmitApp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtClientName.Text) || string.IsNullOrWhiteSpace(txtPassport.Text))
            {
                MessageBox.Show("Заполните ФИО и паспорт.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbLoanType.SelectedItem is not LoanTypeItem selectedType) return;

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string encryptedPassport = SecurityHelper.CaesarEncrypt(txtPassport.Text.Trim(), 3);
                    int clientId;

                    if (AppSession.ClientId.HasValue)
                    {
                        clientId = AppSession.ClientId.Value;
                        string updClient = "UPDATE clients SET full_name=@fn, passport=@pass, phone=@ph, income=@inc WHERE id=@id;";
                        using (var uCmd = new MySqlCommand(updClient, conn))
                        {
                            uCmd.Parameters.AddWithValue("@fn", txtClientName.Text.Trim());
                            uCmd.Parameters.AddWithValue("@pass", encryptedPassport);
                            uCmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                            uCmd.Parameters.AddWithValue("@inc", numIncome.Value);
                            uCmd.Parameters.AddWithValue("@id", clientId);
                            uCmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string insClient = "INSERT INTO clients (full_name, passport, phone, income) VALUES (@fn, @pass, @ph, @inc); SELECT LAST_INSERT_ID();";
                        using (var cCmd = new MySqlCommand(insClient, conn))
                        {
                            cCmd.Parameters.AddWithValue("@fn", txtClientName.Text.Trim());
                            cCmd.Parameters.AddWithValue("@pass", encryptedPassport);
                            cCmd.Parameters.AddWithValue("@ph", txtPhone.Text.Trim());
                            cCmd.Parameters.AddWithValue("@inc", numIncome.Value);
                            clientId = Convert.ToInt32(cCmd.ExecuteScalar());
                        }
                        AppSession.ClientId = clientId;
                        using (var linkCmd = new MySqlCommand("UPDATE users SET client_id=@cid WHERE id=@uid;", conn))
                        {
                            linkCmd.Parameters.AddWithValue("@cid", clientId);
                            linkCmd.Parameters.AddWithValue("@uid", AppSession.UserId);
                            linkCmd.ExecuteNonQuery();
                        }
                    }

                    string insApp = "INSERT INTO applications (client_id, loan_type_id, amount, term, status) VALUES (@cid, @ltid, @amt, @term, 'Ожидает рассмотрения');";
                    using (var aCmd = new MySqlCommand(insApp, conn))
                    {
                        aCmd.Parameters.AddWithValue("@cid", clientId);
                        aCmd.Parameters.AddWithValue("@ltid", selectedType.Id);
                        aCmd.Parameters.AddWithValue("@amt", numAmount.Value);
                        aCmd.Parameters.AddWithValue("@term", (int)numTerm.Value);
                        aCmd.ExecuteNonQuery();
                    }

                    LoanService.WriteAuditLog(conn, "Подача заявки", $"Клиент подал заявку на {numAmount.Value:N0} ₽.");
                }

                LoadMyApplications();
                MessageBox.Show("Заявка успешно отправлена и ожидает рассмотрения.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMyApplications()
        {
            if (!AppSession.ClientId.HasValue) return;

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT a.id AS 'ID', lt.type_name AS 'Тип займа', a.amount AS 'Сумма (₽)', 
                                          a.term AS 'Срок', a.status AS 'Статус', 
                                          IFNULL(ct.contract_number, '—') AS 'Договор',
                                          a.created_at AS 'Дата'
                                   FROM applications a
                                   JOIN loan_types lt ON a.loan_type_id = lt.id
                                   LEFT JOIN contracts ct ON ct.application_id = a.id
                                   WHERE a.client_id = @cid
                                   ORDER BY a.id DESC;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cid", AppSession.ClientId.Value);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMyApps.DataSource = dt;
                        }
                    }
                }
            }
            catch { }
        }

        private void dgvMyApps_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMyApps.SelectedRows.Count == 0) return;
            string contractNum = dgvMyApps.SelectedRows[0].Cells["Договор"].Value?.ToString() ?? "—";
            if (contractNum == "—")
            {
                dgvMySchedule.DataSource = null;
                lblScheduleInfo.Text = "Договор еще не сформирован.";
                return;
            }

            try
            {
                using (var conn = new MySqlConnection(AppSession.ConnectionString))
                {
                    conn.Open();
                    string sql = @"SELECT p.payment_number AS '№', p.due_date AS 'Дата', 
                                          p.total_payment AS 'Сумма (₽)', p.principal_part AS 'Долг', 
                                          p.interest_part AS 'Проценты', p.remaining_balance  AS 'Остаток', 
                                          p.payment_status AS 'Статус'
                                   FROM payments p
                                   JOIN contracts c ON p.contract_id = c.id
                                   WHERE c.contract_number = @cnum
                                   ORDER BY p.payment_number ASC;";
                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@cnum", contractNum);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);
                            dgvMySchedule.DataSource = dt;
                            lblScheduleInfo.Text = $"График по договору {contractNum}:";
                        }
                    }
                }
            }
            catch { }
        }

        private class LoanTypeItem
        {
            public int Id { get; }
            public string Name { get; }
            public decimal Rate { get; }
            public LoanTypeItem(int id, string name, decimal rate) { Id = id; Name = name; Rate = rate; }
            public override string ToString() => $"{Name} ({Rate:F1}%)";
        }

        private void txtClientName_KeyPress(object sender, KeyPressEventArgs e)
        {
            {
                // Разрешаем только буквы (русские и английские), пробел и Backspace
                if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != (char)8)
                {
                    e.Handled = true; // Блокируем цифры и символы
                }
            }
        }
    }
}
    

