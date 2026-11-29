namespace MicroZaimApp
{
    partial class ClientPortalForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Label lblClientHeader;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.GroupBox grpApply;
        private System.Windows.Forms.Label lblClFio;
        private System.Windows.Forms.TextBox txtClientName;
        private System.Windows.Forms.Label lblClPass;
        private System.Windows.Forms.Label lblClPhone;
        private System.Windows.Forms.Label lblClInc;
        private System.Windows.Forms.NumericUpDown numIncome;
        private System.Windows.Forms.Label lblClType;
        private System.Windows.Forms.ComboBox cmbLoanType;
        private System.Windows.Forms.Label lblClAmt;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.Label lblClTerm;
        private System.Windows.Forms.NumericUpDown numTerm;
        private System.Windows.Forms.Label lblCalcPreview;
        private System.Windows.Forms.Button btnSubmitApp;
        private System.Windows.Forms.GroupBox grpMyApps;
        private System.Windows.Forms.DataGridView dgvMyApps;
        private System.Windows.Forms.GroupBox grpMySchedule;
        private System.Windows.Forms.DataGridView dgvMySchedule;
        private System.Windows.Forms.Label lblScheduleInfo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblClientHeader = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.grpApply = new System.Windows.Forms.GroupBox();
            this.btnSubmitApp = new System.Windows.Forms.Button();
            this.lblCalcPreview = new System.Windows.Forms.Label();
            this.numTerm = new System.Windows.Forms.NumericUpDown();
            this.lblClTerm = new System.Windows.Forms.Label();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.lblClAmt = new System.Windows.Forms.Label();
            this.cmbLoanType = new System.Windows.Forms.ComboBox();
            this.lblClType = new System.Windows.Forms.Label();
            this.numIncome = new System.Windows.Forms.NumericUpDown();
            this.lblClInc = new System.Windows.Forms.Label();
            this.lblClPhone = new System.Windows.Forms.Label();
            this.lblClPass = new System.Windows.Forms.Label();
            this.txtClientName = new System.Windows.Forms.TextBox();
            this.lblClFio = new System.Windows.Forms.Label();
            this.grpMyApps = new System.Windows.Forms.GroupBox();
            this.dgvMyApps = new System.Windows.Forms.DataGridView();
            this.grpMySchedule = new System.Windows.Forms.GroupBox();
            this.dgvMySchedule = new System.Windows.Forms.DataGridView();
            this.lblScheduleInfo = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.MaskedTextBox();
            this.txtPassport = new System.Windows.Forms.MaskedTextBox();
            this.pnlHeader.SuspendLayout();
            this.grpApply.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTerm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncome)).BeginInit();
            this.grpMyApps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyApps)).BeginInit();
            this.grpMySchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySchedule)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblClientHeader);
            this.pnlHeader.Controls.Add(this.lblHeaderSub);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1140, 62);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnLogout.Location = new System.Drawing.Point(1005, 16);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(115, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Выйти";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblClientHeader
            // 
            this.lblClientHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblClientHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.lblClientHeader.Location = new System.Drawing.Point(560, 16);
            this.lblClientHeader.Name = "lblClientHeader";
            this.lblClientHeader.Size = new System.Drawing.Size(430, 30);
            this.lblClientHeader.TabIndex = 2;
            this.lblClientHeader.Text = "Клиент";
            this.lblClientHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(204)))), ((int)(((byte)(224)))));
            this.lblHeaderSub.Location = new System.Drawing.Point(40, 35);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(208, 15);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "Подача заявок и контроль платежей";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(219, 21);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "₽  БАНК • Личный кабинет";
            // 
            // grpApply
            // 
            this.grpApply.BackColor = System.Drawing.Color.White;
            this.grpApply.Controls.Add(this.txtPassport);
            this.grpApply.Controls.Add(this.txtPhone);
            this.grpApply.Controls.Add(this.btnSubmitApp);
            this.grpApply.Controls.Add(this.lblCalcPreview);
            this.grpApply.Controls.Add(this.numTerm);
            this.grpApply.Controls.Add(this.lblClTerm);
            this.grpApply.Controls.Add(this.numAmount);
            this.grpApply.Controls.Add(this.lblClAmt);
            this.grpApply.Controls.Add(this.cmbLoanType);
            this.grpApply.Controls.Add(this.lblClType);
            this.grpApply.Controls.Add(this.numIncome);
            this.grpApply.Controls.Add(this.lblClInc);
            this.grpApply.Controls.Add(this.lblClPhone);
            this.grpApply.Controls.Add(this.lblClPass);
            this.grpApply.Controls.Add(this.txtClientName);
            this.grpApply.Controls.Add(this.lblClFio);
            this.grpApply.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpApply.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.grpApply.Location = new System.Drawing.Point(16, 76);
            this.grpApply.Name = "grpApply";
            this.grpApply.Size = new System.Drawing.Size(365, 555);
            this.grpApply.TabIndex = 1;
            this.grpApply.TabStop = false;
            this.grpApply.Text = "  ПОДАЧА ЗАЯВКИ  ";
            // 
            // btnSubmitApp
            // 
            this.btnSubmitApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnSubmitApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmitApp.FlatAppearance.BorderSize = 0;
            this.btnSubmitApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmitApp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmitApp.ForeColor = System.Drawing.Color.White;
            this.btnSubmitApp.Location = new System.Drawing.Point(18, 448);
            this.btnSubmitApp.Name = "btnSubmitApp";
            this.btnSubmitApp.Size = new System.Drawing.Size(328, 44);
            this.btnSubmitApp.TabIndex = 15;
            this.btnSubmitApp.Text = "Отправить заявку";
            this.btnSubmitApp.UseVisualStyleBackColor = false;
            this.btnSubmitApp.Click += new System.EventHandler(this.btnSubmitApp_Click);
            // 
            // lblCalcPreview
            // 
            this.lblCalcPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this.lblCalcPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCalcPreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCalcPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.lblCalcPreview.Location = new System.Drawing.Point(18, 368);
            this.lblCalcPreview.Name = "lblCalcPreview";
            this.lblCalcPreview.Size = new System.Drawing.Size(328, 62);
            this.lblCalcPreview.TabIndex = 14;
            this.lblCalcPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // numTerm
            // 
            this.numTerm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numTerm.Location = new System.Drawing.Point(198, 326);
            this.numTerm.Maximum = new decimal(new int[] {
            84,
            0,
            0,
            0});
            this.numTerm.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTerm.Name = "numTerm";
            this.numTerm.Size = new System.Drawing.Size(148, 23);
            this.numTerm.TabIndex = 13;
            this.numTerm.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numTerm.ValueChanged += new System.EventHandler(this.LoanParam_Changed);
            // 
            // lblClTerm
            // 
            this.lblClTerm.AutoSize = true;
            this.lblClTerm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClTerm.Location = new System.Drawing.Point(198, 306);
            this.lblClTerm.Name = "lblClTerm";
            this.lblClTerm.Size = new System.Drawing.Size(71, 15);
            this.lblClTerm.TabIndex = 12;
            this.lblClTerm.Text = "Срок (мес):";
            // 
            // numAmount
            // 
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numAmount.Location = new System.Drawing.Point(18, 326);
            this.numAmount.Maximum = new decimal(new int[] {
            3000000,
            0,
            0,
            0});
            this.numAmount.Minimum = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(165, 23);
            this.numAmount.TabIndex = 11;
            this.numAmount.Value = new decimal(new int[] {
            50000,
            0,
            0,
            0});
            this.numAmount.ValueChanged += new System.EventHandler(this.LoanParam_Changed);
            // 
            // lblClAmt
            // 
            this.lblClAmt.AutoSize = true;
            this.lblClAmt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClAmt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClAmt.Location = new System.Drawing.Point(18, 306);
            this.lblClAmt.Name = "lblClAmt";
            this.lblClAmt.Size = new System.Drawing.Size(65, 15);
            this.lblClAmt.TabIndex = 10;
            this.lblClAmt.Text = "Сумма (₽):";
            // 
            // cmbLoanType
            // 
            this.cmbLoanType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLoanType.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbLoanType.FormattingEnabled = true;
            this.cmbLoanType.Location = new System.Drawing.Point(18, 270);
            this.cmbLoanType.Name = "cmbLoanType";
            this.cmbLoanType.Size = new System.Drawing.Size(328, 23);
            this.cmbLoanType.TabIndex = 9;
            this.cmbLoanType.SelectedIndexChanged += new System.EventHandler(this.LoanParam_Changed);
            // 
            // lblClType
            // 
            this.lblClType.AutoSize = true;
            this.lblClType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClType.Location = new System.Drawing.Point(18, 250);
            this.lblClType.Name = "lblClType";
            this.lblClType.Size = new System.Drawing.Size(161, 15);
            this.lblClType.TabIndex = 8;
            this.lblClType.Text = "Программа кредитования:";
            // 
            // numIncome
            // 
            this.numIncome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numIncome.Location = new System.Drawing.Point(18, 214);
            this.numIncome.Maximum = new decimal(new int[] {
            5000000,
            0,
            0,
            0});
            this.numIncome.Minimum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numIncome.Name = "numIncome";
            this.numIncome.Size = new System.Drawing.Size(328, 23);
            this.numIncome.TabIndex = 7;
            this.numIncome.Value = new decimal(new int[] {
            75000,
            0,
            0,
            0});
            // 
            // lblClInc
            // 
            this.lblClInc.AutoSize = true;
            this.lblClInc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClInc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClInc.Location = new System.Drawing.Point(18, 194);
            this.lblClInc.Name = "lblClInc";
            this.lblClInc.Size = new System.Drawing.Size(115, 15);
            this.lblClInc.TabIndex = 6;
            this.lblClInc.Text = "Доход в месяц (₽):";
            // 
            // lblClPhone
            // 
            this.lblClPhone.AutoSize = true;
            this.lblClPhone.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClPhone.Location = new System.Drawing.Point(18, 140);
            this.lblClPhone.Name = "lblClPhone";
            this.lblClPhone.Size = new System.Drawing.Size(60, 15);
            this.lblClPhone.TabIndex = 4;
            this.lblClPhone.Text = "Телефон:";
            // 
            // lblClPass
            // 
            this.lblClPass.AutoSize = true;
            this.lblClPass.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClPass.Location = new System.Drawing.Point(18, 86);
            this.lblClPass.Name = "lblClPass";
            this.lblClPass.Size = new System.Drawing.Size(143, 15);
            this.lblClPass.TabIndex = 2;
            this.lblClPass.Text = "Паспорт (серия номер):";
            // 
            // txtClientName
            // 
            this.txtClientName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtClientName.Location = new System.Drawing.Point(18, 52);
            this.txtClientName.Name = "txtClientName";
            this.txtClientName.Size = new System.Drawing.Size(328, 23);
            this.txtClientName.TabIndex = 1;
            this.txtClientName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtClientName_KeyPress);
            // 
            // lblClFio
            // 
            this.lblClFio.AutoSize = true;
            this.lblClFio.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClFio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblClFio.Location = new System.Drawing.Point(18, 32);
            this.lblClFio.Name = "lblClFio";
            this.lblClFio.Size = new System.Drawing.Size(38, 15);
            this.lblClFio.TabIndex = 0;
            this.lblClFio.Text = "ФИО:";
            // 
            // grpMyApps
            // 
            this.grpMyApps.BackColor = System.Drawing.Color.White;
            this.grpMyApps.Controls.Add(this.dgvMyApps);
            this.grpMyApps.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpMyApps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.grpMyApps.Location = new System.Drawing.Point(396, 76);
            this.grpMyApps.Name = "grpMyApps";
            this.grpMyApps.Size = new System.Drawing.Size(726, 255);
            this.grpMyApps.TabIndex = 2;
            this.grpMyApps.TabStop = false;
            this.grpMyApps.Text = "  МОИ ЗАЯВКИ  ";
            // 
            // dgvMyApps
            // 
            this.dgvMyApps.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyApps.Location = new System.Drawing.Point(14, 28);
            this.dgvMyApps.Name = "dgvMyApps";
            this.dgvMyApps.Size = new System.Drawing.Size(698, 212);
            this.dgvMyApps.TabIndex = 0;
            this.dgvMyApps.SelectionChanged += new System.EventHandler(this.dgvMyApps_SelectionChanged);
            // 
            // grpMySchedule
            // 
            this.grpMySchedule.BackColor = System.Drawing.Color.White;
            this.grpMySchedule.Controls.Add(this.dgvMySchedule);
            this.grpMySchedule.Controls.Add(this.lblScheduleInfo);
            this.grpMySchedule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpMySchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.grpMySchedule.Location = new System.Drawing.Point(396, 344);
            this.grpMySchedule.Name = "grpMySchedule";
            this.grpMySchedule.Size = new System.Drawing.Size(726, 287);
            this.grpMySchedule.TabIndex = 3;
            this.grpMySchedule.TabStop = false;
            this.grpMySchedule.Text = "  ГРАФИК ПЛАТЕЖЕЙ  ";
            // 
            // dgvMySchedule
            // 
            this.dgvMySchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMySchedule.Location = new System.Drawing.Point(14, 52);
            this.dgvMySchedule.Name = "dgvMySchedule";
            this.dgvMySchedule.Size = new System.Drawing.Size(698, 220);
            this.dgvMySchedule.TabIndex = 1;
            // 
            // lblScheduleInfo
            // 
            this.lblScheduleInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblScheduleInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblScheduleInfo.Location = new System.Drawing.Point(14, 26);
            this.lblScheduleInfo.Name = "lblScheduleInfo";
            this.lblScheduleInfo.Size = new System.Drawing.Size(698, 22);
            this.lblScheduleInfo.TabIndex = 0;
            this.lblScheduleInfo.Text = "Выберите заявку для просмотра графика.";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPhone.Location = new System.Drawing.Point(18, 158);
            this.txtPhone.Mask = "+7 (000) 000-00-00";
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(328, 25);
            this.txtPhone.TabIndex = 16;
            // 
            // txtPassport
            // 
            this.txtPassport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtPassport.Location = new System.Drawing.Point(18, 104);
            this.txtPassport.Mask = "0000 000000";
            this.txtPassport.Name = "txtPassport";
            this.txtPassport.Size = new System.Drawing.Size(328, 25);
            this.txtPassport.TabIndex = 17;
            // 
            // ClientPortalForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1140, 650);
            this.Controls.Add(this.grpMySchedule);
            this.Controls.Add(this.grpMyApps);
            this.Controls.Add(this.grpApply);
            this.Controls.Add(this.pnlHeader);
            this.Name = "ClientPortalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "БАНК • Кабинет заемщика";
            this.Load += new System.EventHandler(this.ClientPortalForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.grpApply.ResumeLayout(false);
            this.grpApply.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTerm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numIncome)).EndInit();
            this.grpMyApps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyApps)).EndInit();
            this.grpMySchedule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMySchedule)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.MaskedTextBox txtPhone;
        private System.Windows.Forms.MaskedTextBox txtPassport;
    }
}
