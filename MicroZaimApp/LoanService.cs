using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace MicroZaimApp
{
    public class AnnuityRow
    {
        public int PaymentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal TotalPayment { get; set; }
        public decimal PrincipalPart { get; set; }
        public decimal InterestPart { get; set; }
        public decimal RemainingBalance { get; set; }
    }

    public static class LoanService
    {
        public static void WriteAuditLog(MySqlConnection conn, string action, string details)
        {
            try
            {
                string sql = "INSERT INTO audit_logs (user_login, user_role, action_name, details) VALUES (@l, @r, @a, @d);";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@l", string.IsNullOrEmpty(AppSession.Login) ? "guest" : AppSession.Login);
                    cmd.Parameters.AddWithValue("@r", string.IsNullOrEmpty(AppSession.Role) ? "Гость" : AppSession.Role);
                    cmd.Parameters.AddWithValue("@a", action);
                    cmd.Parameters.AddWithValue("@d", details);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        public static List<AnnuityRow> CalculateAnnuitySchedule(decimal amount, decimal annualRate, int months, DateTime issueDate)
        {
            var schedule = new List<AnnuityRow>();
            if (months <= 0) return schedule;

            double r = (double)annualRate / 12.0 / 100.0;
            double p = (double)amount;
            double annuity = r > 0
                ? p * (r * Math.Pow(1 + r, months)) / (Math.Pow(1 + r, months) - 1)
                : p / months;

            decimal monthlyPay = Math.Round((decimal)annuity, 2);
            decimal balance = amount;

            for (int i = 1; i <= months; i++)
            {
                decimal interest = Math.Round(balance * (decimal)r, 2);
                decimal principal = (i == months) ? balance : Math.Round(monthlyPay - interest, 2);
                decimal total = (i == months) ? (principal + interest) : monthlyPay;
                balance = Math.Max(0m, Math.Round(balance - principal, 2));

                schedule.Add(new AnnuityRow
                {
                    PaymentNumber = i,
                    DueDate = issueDate.AddMonths(i),
                    TotalPayment = total,
                    PrincipalPart = principal,
                    InterestPart = interest,
                    RemainingBalance = balance
                });
            }
            return schedule;
        }

        public static string ApproveApplicationAndGenerateContract(int applicationId, int officerId, string officerName, string decisionNote)
        {
            using (var conn = new MySqlConnection(AppSession.ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        int clientId = 0;
                        int loanTypeId = 0;
                        decimal amount = 0m;
                        int term = 0;
                        decimal rate = 0m;
                        string status = "";
                        string clientName = "";

                        string fetchSql = @"SELECT a.client_id, a.loan_type_id, a.amount, a.term, a.status,
                                                   lt.interest_rate, c.full_name
                                            FROM applications a
                                            JOIN loan_types lt ON a.loan_type_id = lt.id
                                            JOIN clients c ON a.client_id = c.id
                                            WHERE a.id = @id FOR UPDATE;";

                        using (var cmd = new MySqlCommand(fetchSql, conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", applicationId);
                            using (var r = cmd.ExecuteReader())
                            {
                                if (!r.Read()) throw new InvalidOperationException("Заявка не найдена.");
                                clientId = r.GetInt32("client_id");
                                loanTypeId = r.GetInt32("loan_type_id");
                                amount = r.GetDecimal("amount");
                                term = r.GetInt32("term");
                                status = r.GetString("status");
                                rate = r.GetDecimal("interest_rate");
                                clientName = r.GetString("full_name");
                            }
                        }

                        if (status == "Одобрена") throw new InvalidOperationException("Договор по заявке уже оформлен.");

                        string updApp = "UPDATE applications SET status = 'Одобрена', officer_id = @oid, decision_note = @note WHERE id = @id;";
                        using (var cmdUpd = new MySqlCommand(updApp, conn, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@oid", officerId);
                            cmdUpd.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(decisionNote) ? "Одобрено" : decisionNote);
                            cmdUpd.Parameters.AddWithValue("@id", applicationId);
                            cmdUpd.ExecuteNonQuery();
                        }

                        int nextContractSeq = 1;
                        using (var cmdSeq = new MySqlCommand("SELECT IFNULL(MAX(id), 0) + 1 FROM contracts;", conn, tx))
                        {
                            nextContractSeq = Convert.ToInt32(cmdSeq.ExecuteScalar());
                        }
                        string contractNumber = $"КД-{DateTime.Now.Year}-{nextContractSeq:D4}";

                        DateTime issueDate = DateTime.Today;
                        var schedule = CalculateAnnuitySchedule(amount, rate, term, issueDate);
                        decimal monthlyPay = schedule.Count > 0 ? schedule[0].TotalPayment : 0m;

                        string insContract = @"INSERT INTO contracts 
                                               (contract_number, application_id, client_id, loan_type_id, officer_id, amount, interest_rate, term_months, monthly_payment, issue_date, status)
                                               VALUES (@cnum, @aid, @cid, @ltid, @oid, @amt, @rate, @term, @mpay, @idate, 'Действующий');
                                               SELECT LAST_INSERT_ID();";
                        int contractId;
                        using (var cmdCnt = new MySqlCommand(insContract, conn, tx))
                        {
                            cmdCnt.Parameters.AddWithValue("@cnum", contractNumber);
                            cmdCnt.Parameters.AddWithValue("@aid", applicationId);
                            cmdCnt.Parameters.AddWithValue("@cid", clientId);
                            cmdCnt.Parameters.AddWithValue("@ltid", loanTypeId);
                            cmdCnt.Parameters.AddWithValue("@oid", officerId);
                            cmdCnt.Parameters.AddWithValue("@amt", amount);
                            cmdCnt.Parameters.AddWithValue("@rate", rate);
                            cmdCnt.Parameters.AddWithValue("@term", term);
                            cmdCnt.Parameters.AddWithValue("@mpay", monthlyPay);
                            cmdCnt.Parameters.AddWithValue("@idate", issueDate);
                            contractId = Convert.ToInt32(cmdCnt.ExecuteScalar());
                        }

                        string insPay = @"INSERT INTO payments 
                                          (contract_id, payment_number, due_date, total_payment, principal_part, interest_part, remaining_balance, payment_status)
                                          VALUES (@cid, @pnum, @ddate, @tot, @prin, @intr, @rem, 'Ожидается');";
                        foreach (var row in schedule)
                        {
                            using (var cmdPay = new MySqlCommand(insPay, conn, tx))
                            {
                                cmdPay.Parameters.AddWithValue("@cid", contractId);
                                cmdPay.Parameters.AddWithValue("@pnum", row.PaymentNumber);
                                cmdPay.Parameters.AddWithValue("@ddate", row.DueDate);
                                cmdPay.Parameters.AddWithValue("@tot", row.TotalPayment);
                                cmdPay.Parameters.AddWithValue("@prin", row.PrincipalPart);
                                cmdPay.Parameters.AddWithValue("@intr", row.InterestPart);
                                cmdPay.Parameters.AddWithValue("@rem", row.RemainingBalance);
                                cmdPay.ExecuteNonQuery();
                            }
                        }

                        WriteAuditLog(conn, "Одобрение и формирование договора",
                            $"Заявка №{applicationId} ({clientName}) одобрена. Договор {contractNumber}.");

                        tx.Commit();
                        return contractNumber;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
