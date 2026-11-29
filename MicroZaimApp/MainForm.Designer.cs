namespace MicroZaimApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.Label lblHeaderSub;
        private System.Windows.Forms.Label lblOperatorHeader;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatusBar;
        private System.Windows.Forms.TabControl tabMain;

        // Вкладка 1: Заявки
        private System.Windows.Forms.TabPage tabApplications;
        private System.Windows.Forms.Panel pnlAppTop;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtAppSearch;
        private System.Windows.Forms.Label lblStatusFlt;
        private System.Windows.Forms.ComboBox cmbAppStatusFilter;
        private System.Windows.Forms.Button btnAppSearch;
        private System.Windows.Forms.Button btnAppShowAll;
        private System.Windows.Forms.DataGridView dgvApplications;
        private System.Windows.Forms.GroupBox grpDecision;
        private System.Windows.Forms.Label lblSelectedAppInfo;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.TextBox txtDecisionNote;
        private System.Windows.Forms.Button btnCalcScoring;
        private System.Windows.Forms.Button btnApproveApp;
        private System.Windows.Forms.Button btnRejectApp;
        private System.Windows.Forms.Button btnDeleteApp;

        // Вкладка 2: Договоры
        private System.Windows.Forms.TabPage tabContracts;
        private System.Windows.Forms.DataGridView dgvContracts;
        private System.Windows.Forms.GroupBox grpSchedule;
        private System.Windows.Forms.Label lblContractDetails;
        private System.Windows.Forms.Button btnMarkPaymentPaid;
        private System.Windows.Forms.DataGridView dgvPayments;

        // Вкладка 3: Клиенты
        private System.Windows.Forms.TabPage tabClients;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.GroupBox grpClientCard;
        private System.Windows.Forms.Label lblCardFio;
        private System.Windows.Forms.TextBox txtClName;
        private System.Windows.Forms.Label lblCardPass;
        private System.Windows.Forms.Label lblCardPhone;
        private System.Windows.Forms.Label lblCardInc;
        private System.Windows.Forms.NumericUpDown numClIncome;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnSaveClient;

        // Вкладка 4: Администрирование
        private System.Windows.Forms.TabPage tabAdmin;
        private System.Windows.Forms.Label lblUsersTitle;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Label lblAuditTitle;
        private System.Windows.Forms.DataGridView dgvAuditLogs;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblOperatorHeader = new System.Windows.Forms.Label();
            this.lblHeaderSub = new System.Windows.Forms.Label();
            this.lblHeaderTitle = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatusBar = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabApplications = new System.Windows.Forms.TabPage();
            this.grpDecision = new System.Windows.Forms.GroupBox();
            this.btnDeleteApp = new System.Windows.Forms.Button();
            this.btnRejectApp = new System.Windows.Forms.Button();
            this.btnApproveApp = new System.Windows.Forms.Button();
            this.btnCalcScoring = new System.Windows.Forms.Button();
            this.txtDecisionNote = new System.Windows.Forms.TextBox();
            this.lblNote = new System.Windows.Forms.Label();
            this.lblSelectedAppInfo = new System.Windows.Forms.Label();
            this.dgvApplications = new System.Windows.Forms.DataGridView();
            this.pnlAppTop = new System.Windows.Forms.Panel();
            this.btnAppShowAll = new System.Windows.Forms.Button();
            this.btnAppSearch = new System.Windows.Forms.Button();
            this.cmbAppStatusFilter = new System.Windows.Forms.ComboBox();
            this.lblStatusFlt = new System.Windows.Forms.Label();
            this.txtAppSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.tabContracts = new System.Windows.Forms.TabPage();
            this.grpSchedule = new System.Windows.Forms.GroupBox();
            this.dgvPayments = new System.Windows.Forms.DataGridView();
            this.btnMarkPaymentPaid = new System.Windows.Forms.Button();
            this.lblContractDetails = new System.Windows.Forms.Label();
            this.dgvContracts = new System.Windows.Forms.DataGridView();
            this.tabClients = new System.Windows.Forms.TabPage();
            this.grpClientCard = new System.Windows.Forms.GroupBox();
            this.btnSaveClient = new System.Windows.Forms.Button();
            this.btnAddClient = new System.Windows.Forms.Button();
            this.numClIncome = new System.Windows.Forms.NumericUpDown();
            this.lblCardInc = new System.Windows.Forms.Label();
            this.lblCardPhone = new System.Windows.Forms.Label();
            this.lblCardPass = new System.Windows.Forms.Label();
            this.txtClName = new System.Windows.Forms.TextBox();
            this.lblCardFio = new System.Windows.Forms.Label();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.tabAdmin = new System.Windows.Forms.TabPage();
            this.dgvAuditLogs = new System.Windows.Forms.DataGridView();
            this.lblAuditTitle = new System.Windows.Forms.Label();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.lblUsersTitle = new System.Windows.Forms.Label();
            this.txtClPhone = new System.Windows.Forms.MaskedTextBox();
            this.txtClPassport = new System.Windows.Forms.MaskedTextBox();
            this.btnExportContract = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabApplications.SuspendLayout();
            this.grpDecision.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).BeginInit();
            this.pnlAppTop.SuspendLayout();
            this.tabContracts.SuspendLayout();
            this.grpSchedule.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).BeginInit();
            this.tabClients.SuspendLayout();
            this.grpClientCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numClIncome)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.tabAdmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblOperatorHeader);
            this.pnlHeader.Controls.Add(this.lblHeaderSub);
            this.pnlHeader.Controls.Add(this.lblHeaderTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 62);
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
            this.btnLogout.Location = new System.Drawing.Point(1065, 16);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(115, 30);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Сменить роль";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblOperatorHeader
            // 
            this.lblOperatorHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblOperatorHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.lblOperatorHeader.Location = new System.Drawing.Point(600, 16);
            this.lblOperatorHeader.Name = "lblOperatorHeader";
            this.lblOperatorHeader.Size = new System.Drawing.Size(450, 30);
            this.lblOperatorHeader.TabIndex = 2;
            this.lblOperatorHeader.Text = "Оператор";
            this.lblOperatorHeader.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblHeaderSub
            // 
            this.lblHeaderSub.AutoSize = true;
            this.lblHeaderSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblHeaderSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(204)))), ((int)(((byte)(224)))));
            this.lblHeaderSub.Location = new System.Drawing.Point(40, 35);
            this.lblHeaderSub.Name = "lblHeaderSub";
            this.lblHeaderSub.Size = new System.Drawing.Size(279, 15);
            this.lblHeaderSub.TabIndex = 1;
            this.lblHeaderSub.Text = "АРМ Кредитного специалиста и Администратора";
            // 
            // lblHeaderTitle
            // 
            this.lblHeaderTitle.AutoSize = true;
            this.lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this.lblHeaderTitle.Location = new System.Drawing.Point(18, 10);
            this.lblHeaderTitle.Name = "lblHeaderTitle";
            this.lblHeaderTitle.Size = new System.Drawing.Size(225, 21);
            this.lblHeaderTitle.TabIndex = 0;
            this.lblHeaderTitle.Text = "₽  БАНК • Кредитный отдел";
            // 
            // statusStrip
            // 
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatusBar});
            this.statusStrip.Location = new System.Drawing.Point(0, 698);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip.TabIndex = 1;
            // 
            // lblStatusBar
            // 
            this.lblStatusBar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.lblStatusBar.Name = "lblStatusBar";
            this.lblStatusBar.Size = new System.Drawing.Size(210, 17);
            this.lblStatusBar.Text = "Система активна • MySQL MicroZaim";
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabApplications);
            this.tabMain.Controls.Add(this.tabContracts);
            this.tabMain.Controls.Add(this.tabClients);
            this.tabMain.Controls.Add(this.tabAdmin);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabMain.Location = new System.Drawing.Point(0, 62);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1200, 636);
            this.tabMain.TabIndex = 2;
            // 
            // tabApplications
            // 
            this.tabApplications.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabApplications.Controls.Add(this.grpDecision);
            this.tabApplications.Controls.Add(this.dgvApplications);
            this.tabApplications.Controls.Add(this.pnlAppTop);
            this.tabApplications.Location = new System.Drawing.Point(4, 26);
            this.tabApplications.Name = "tabApplications";
            this.tabApplications.Size = new System.Drawing.Size(1192, 606);
            this.tabApplications.TabIndex = 0;
            this.tabApplications.Text = "  1. Заявки и Скоринг  ";
            // 
            // grpDecision
            // 
            this.grpDecision.BackColor = System.Drawing.Color.White;
            this.grpDecision.Controls.Add(this.btnDeleteApp);
            this.grpDecision.Controls.Add(this.btnRejectApp);
            this.grpDecision.Controls.Add(this.btnApproveApp);
            this.grpDecision.Controls.Add(this.btnCalcScoring);
            this.grpDecision.Controls.Add(this.txtDecisionNote);
            this.grpDecision.Controls.Add(this.lblNote);
            this.grpDecision.Controls.Add(this.lblSelectedAppInfo);
            this.grpDecision.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDecision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.grpDecision.Location = new System.Drawing.Point(14, 452);
            this.grpDecision.Name = "grpDecision";
            this.grpDecision.Size = new System.Drawing.Size(1156, 145);
            this.grpDecision.TabIndex = 2;
            this.grpDecision.TabStop = false;
            this.grpDecision.Text = "  РАССМОТРЕНИЕ ЗАЯВКИ И ОФОРМЛЕНИЕ ДОГОВОРА  ";
            // 
            // btnDeleteApp
            // 
            this.btnDeleteApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.btnDeleteApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteApp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnDeleteApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteApp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteApp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnDeleteApp.Location = new System.Drawing.Point(1030, 74);
            this.btnDeleteApp.Name = "btnDeleteApp";
            this.btnDeleteApp.Size = new System.Drawing.Size(110, 36);
            this.btnDeleteApp.TabIndex = 6;
            this.btnDeleteApp.Text = "Удалить";
            this.btnDeleteApp.UseVisualStyleBackColor = false;
            this.btnDeleteApp.Click += new System.EventHandler(this.btnDeleteApp_Click);
            // 
            // btnRejectApp
            // 
            this.btnRejectApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.btnRejectApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRejectApp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnRejectApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectApp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRejectApp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnRejectApp.Location = new System.Drawing.Point(880, 74);
            this.btnRejectApp.Name = "btnRejectApp";
            this.btnRejectApp.Size = new System.Drawing.Size(140, 36);
            this.btnRejectApp.TabIndex = 5;
            this.btnRejectApp.Text = "Отклонить";
            this.btnRejectApp.UseVisualStyleBackColor = false;
            this.btnRejectApp.Click += new System.EventHandler(this.btnRejectApp_Click);
            // 
            // btnApproveApp
            // 
            this.btnApproveApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnApproveApp.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApproveApp.FlatAppearance.BorderSize = 0;
            this.btnApproveApp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveApp.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApproveApp.ForeColor = System.Drawing.Color.White;
            this.btnApproveApp.Location = new System.Drawing.Point(660, 74);
            this.btnApproveApp.Name = "btnApproveApp";
            this.btnApproveApp.Size = new System.Drawing.Size(210, 36);
            this.btnApproveApp.TabIndex = 4;
            this.btnApproveApp.Text = "Одобрить и создать договор";
            this.btnApproveApp.UseVisualStyleBackColor = false;
            this.btnApproveApp.Click += new System.EventHandler(this.btnApproveApp_Click);
            // 
            // btnCalcScoring
            // 
            this.btnCalcScoring.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.btnCalcScoring.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCalcScoring.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnCalcScoring.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalcScoring.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalcScoring.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnCalcScoring.Location = new System.Drawing.Point(475, 74);
            this.btnCalcScoring.Name = "btnCalcScoring";
            this.btnCalcScoring.Size = new System.Drawing.Size(175, 36);
            this.btnCalcScoring.TabIndex = 3;
            this.btnCalcScoring.Text = "Проверить скоринг";
            this.btnCalcScoring.UseVisualStyleBackColor = false;
            this.btnCalcScoring.Click += new System.EventHandler(this.btnCalcScoring_Click);
            // 
            // txtDecisionNote
            // 
            this.txtDecisionNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDecisionNote.Location = new System.Drawing.Point(16, 78);
            this.txtDecisionNote.Name = "txtDecisionNote";
            this.txtDecisionNote.Size = new System.Drawing.Size(440, 24);
            this.txtDecisionNote.TabIndex = 2;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNote.Location = new System.Drawing.Point(16, 58);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(159, 15);
            this.lblNote.TabIndex = 1;
            this.lblNote.Text = "Заключение / примечание:";
            // 
            // lblSelectedAppInfo
            // 
            this.lblSelectedAppInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedAppInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblSelectedAppInfo.Location = new System.Drawing.Point(16, 28);
            this.lblSelectedAppInfo.Name = "lblSelectedAppInfo";
            this.lblSelectedAppInfo.Size = new System.Drawing.Size(1120, 22);
            this.lblSelectedAppInfo.TabIndex = 0;
            this.lblSelectedAppInfo.Text = "Выберите заявку в таблице выше.";
            // 
            // dgvApplications
            // 
            this.dgvApplications.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvApplications.Location = new System.Drawing.Point(14, 76);
            this.dgvApplications.Name = "dgvApplications";
            this.dgvApplications.Size = new System.Drawing.Size(1156, 365);
            this.dgvApplications.TabIndex = 1;
            this.dgvApplications.SelectionChanged += new System.EventHandler(this.dgvApplications_SelectionChanged);
            // 
            // pnlAppTop
            // 
            this.pnlAppTop.BackColor = System.Drawing.Color.White;
            this.pnlAppTop.Controls.Add(this.btnAppShowAll);
            this.pnlAppTop.Controls.Add(this.btnAppSearch);
            this.pnlAppTop.Controls.Add(this.cmbAppStatusFilter);
            this.pnlAppTop.Controls.Add(this.lblStatusFlt);
            this.pnlAppTop.Controls.Add(this.txtAppSearch);
            this.pnlAppTop.Controls.Add(this.lblSearch);
            this.pnlAppTop.Location = new System.Drawing.Point(14, 12);
            this.pnlAppTop.Name = "pnlAppTop";
            this.pnlAppTop.Size = new System.Drawing.Size(1156, 54);
            this.pnlAppTop.TabIndex = 0;
            // 
            // btnAppShowAll
            // 
            this.btnAppShowAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(241)))), ((int)(((byte)(248)))));
            this.btnAppShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAppShowAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.btnAppShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppShowAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAppShowAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnAppShowAll.Location = new System.Drawing.Point(705, 12);
            this.btnAppShowAll.Name = "btnAppShowAll";
            this.btnAppShowAll.Size = new System.Drawing.Size(120, 30);
            this.btnAppShowAll.TabIndex = 5;
            this.btnAppShowAll.Text = "Сбросить";
            this.btnAppShowAll.UseVisualStyleBackColor = false;
            this.btnAppShowAll.Click += new System.EventHandler(this.btnAppShowAll_Click);
            // 
            // btnAppSearch
            // 
            this.btnAppSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnAppSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAppSearch.FlatAppearance.BorderSize = 0;
            this.btnAppSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAppSearch.ForeColor = System.Drawing.Color.White;
            this.btnAppSearch.Location = new System.Drawing.Point(585, 12);
            this.btnAppSearch.Name = "btnAppSearch";
            this.btnAppSearch.Size = new System.Drawing.Size(110, 30);
            this.btnAppSearch.TabIndex = 4;
            this.btnAppSearch.Text = "Найти";
            this.btnAppSearch.UseVisualStyleBackColor = false;
            this.btnAppSearch.Click += new System.EventHandler(this.btnAppSearch_Click);
            // 
            // cmbAppStatusFilter
            // 
            this.cmbAppStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAppStatusFilter.FormattingEnabled = true;
            this.cmbAppStatusFilter.Items.AddRange(new object[] {
            "Все заявки",
            "Ожидает рассмотрения",
            "Одобрена",
            "Отклонена"});
            this.cmbAppStatusFilter.Location = new System.Drawing.Point(370, 14);
            this.cmbAppStatusFilter.Name = "cmbAppStatusFilter";
            this.cmbAppStatusFilter.Size = new System.Drawing.Size(195, 25);
            this.cmbAppStatusFilter.TabIndex = 3;
            // 
            // lblStatusFlt
            // 
            this.lblStatusFlt.AutoSize = true;
            this.lblStatusFlt.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusFlt.Location = new System.Drawing.Point(310, 17);
            this.lblStatusFlt.Name = "lblStatusFlt";
            this.lblStatusFlt.Size = new System.Drawing.Size(45, 15);
            this.lblStatusFlt.TabIndex = 2;
            this.lblStatusFlt.Text = "Статус:";
            // 
            // txtAppSearch
            // 
            this.txtAppSearch.Location = new System.Drawing.Point(70, 14);
            this.txtAppSearch.Name = "txtAppSearch";
            this.txtAppSearch.Size = new System.Drawing.Size(220, 24);
            this.txtAppSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(14, 17);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(47, 15);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Поиск:";
            // 
            // tabContracts
            // 
            this.tabContracts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabContracts.Controls.Add(this.grpSchedule);
            this.tabContracts.Controls.Add(this.dgvContracts);
            this.tabContracts.Location = new System.Drawing.Point(4, 26);
            this.tabContracts.Name = "tabContracts";
            this.tabContracts.Size = new System.Drawing.Size(1192, 606);
            this.tabContracts.TabIndex = 1;
            this.tabContracts.Text = "  2. Кредитные договоры  ";
            // 
            // grpSchedule
            // 
            this.grpSchedule.BackColor = System.Drawing.Color.White;
            this.grpSchedule.Controls.Add(this.btnExportContract);
            this.grpSchedule.Controls.Add(this.dgvPayments);
            this.grpSchedule.Controls.Add(this.btnMarkPaymentPaid);
            this.grpSchedule.Controls.Add(this.lblContractDetails);
            this.grpSchedule.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpSchedule.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.grpSchedule.Location = new System.Drawing.Point(14, 276);
            this.grpSchedule.Name = "grpSchedule";
            this.grpSchedule.Size = new System.Drawing.Size(1156, 322);
            this.grpSchedule.TabIndex = 1;
            this.grpSchedule.TabStop = false;
            this.grpSchedule.Text = "  ГРАФИК АННУИТЕТНЫХ ПЛАТЕЖЕЙ  ";
            // 
            // dgvPayments
            // 
            this.dgvPayments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPayments.Location = new System.Drawing.Point(16, 62);
            this.dgvPayments.Name = "dgvPayments";
            this.dgvPayments.Size = new System.Drawing.Size(1124, 244);
            this.dgvPayments.TabIndex = 2;
            // 
            // btnMarkPaymentPaid
            // 
            this.btnMarkPaymentPaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnMarkPaymentPaid.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkPaymentPaid.FlatAppearance.BorderSize = 0;
            this.btnMarkPaymentPaid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkPaymentPaid.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMarkPaymentPaid.ForeColor = System.Drawing.Color.White;
            this.btnMarkPaymentPaid.Location = new System.Drawing.Point(910, 24);
            this.btnMarkPaymentPaid.Name = "btnMarkPaymentPaid";
            this.btnMarkPaymentPaid.Size = new System.Drawing.Size(230, 32);
            this.btnMarkPaymentPaid.TabIndex = 1;
            this.btnMarkPaymentPaid.Text = "Зафиксировать оплату";
            this.btnMarkPaymentPaid.UseVisualStyleBackColor = false;
            this.btnMarkPaymentPaid.Click += new System.EventHandler(this.btnMarkPaymentPaid_Click);
            // 
            // lblContractDetails
            // 
            this.lblContractDetails.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblContractDetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblContractDetails.Location = new System.Drawing.Point(16, 28);
            this.lblContractDetails.Name = "lblContractDetails";
            this.lblContractDetails.Size = new System.Drawing.Size(621, 26);
            this.lblContractDetails.TabIndex = 0;
            this.lblContractDetails.Text = "Выберите договор для просмотра графика платежей.";
            // 
            // dgvContracts
            // 
            this.dgvContracts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvContracts.Location = new System.Drawing.Point(14, 14);
            this.dgvContracts.Name = "dgvContracts";
            this.dgvContracts.Size = new System.Drawing.Size(1156, 250);
            this.dgvContracts.TabIndex = 0;
            this.dgvContracts.SelectionChanged += new System.EventHandler(this.dgvContracts_SelectionChanged);
            // 
            // tabClients
            // 
            this.tabClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabClients.Controls.Add(this.grpClientCard);
            this.tabClients.Controls.Add(this.dgvClients);
            this.tabClients.Location = new System.Drawing.Point(4, 26);
            this.tabClients.Name = "tabClients";
            this.tabClients.Size = new System.Drawing.Size(1192, 606);
            this.tabClients.TabIndex = 2;
            this.tabClients.Text = "  3. Клиенты и ПДн  ";
            // 
            // grpClientCard
            // 
            this.grpClientCard.BackColor = System.Drawing.Color.White;
            this.grpClientCard.Controls.Add(this.txtClPassport);
            this.grpClientCard.Controls.Add(this.txtClPhone);
            this.grpClientCard.Controls.Add(this.btnSaveClient);
            this.grpClientCard.Controls.Add(this.btnAddClient);
            this.grpClientCard.Controls.Add(this.numClIncome);
            this.grpClientCard.Controls.Add(this.lblCardInc);
            this.grpClientCard.Controls.Add(this.lblCardPhone);
            this.grpClientCard.Controls.Add(this.lblCardPass);
            this.grpClientCard.Controls.Add(this.txtClName);
            this.grpClientCard.Controls.Add(this.lblCardFio);
            this.grpClientCard.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpClientCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.grpClientCard.Location = new System.Drawing.Point(14, 444);
            this.grpClientCard.Name = "grpClientCard";
            this.grpClientCard.Size = new System.Drawing.Size(1156, 152);
            this.grpClientCard.TabIndex = 1;
            this.grpClientCard.TabStop = false;
            this.grpClientCard.Text = "  КАРТОЧКА КЛИЕНТА  ";
            // 
            // btnSaveClient
            // 
            this.btnSaveClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnSaveClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveClient.FlatAppearance.BorderSize = 0;
            this.btnSaveClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveClient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveClient.ForeColor = System.Drawing.Color.White;
            this.btnSaveClient.Location = new System.Drawing.Point(220, 96);
            this.btnSaveClient.Name = "btnSaveClient";
            this.btnSaveClient.Size = new System.Drawing.Size(190, 36);
            this.btnSaveClient.TabIndex = 9;
            this.btnSaveClient.Text = "Сохранить";
            this.btnSaveClient.UseVisualStyleBackColor = false;
            this.btnSaveClient.Click += new System.EventHandler(this.btnSaveClient_Click);
            // 
            // btnAddClient
            // 
            this.btnAddClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(58)))), ((int)(((byte)(102)))));
            this.btnAddClient.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddClient.FlatAppearance.BorderSize = 0;
            this.btnAddClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddClient.ForeColor = System.Drawing.Color.White;
            this.btnAddClient.Location = new System.Drawing.Point(16, 96);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(190, 36);
            this.btnAddClient.TabIndex = 8;
            this.btnAddClient.Text = "Добавить";
            this.btnAddClient.UseVisualStyleBackColor = false;
            this.btnAddClient.Click += new System.EventHandler(this.btnAddClient_Click);
            // 
            // numClIncome
            // 
            this.numClIncome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numClIncome.Location = new System.Drawing.Point(744, 52);
            this.numClIncome.Maximum = new decimal(new int[] {
            5000000,
            0,
            0,
            0});
            this.numClIncome.Name = "numClIncome";
            this.numClIncome.Size = new System.Drawing.Size(150, 23);
            this.numClIncome.TabIndex = 7;
            this.numClIncome.Value = new decimal(new int[] {
            70000,
            0,
            0,
            0});
            // 
            // lblCardInc
            // 
            this.lblCardInc.AutoSize = true;
            this.lblCardInc.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardInc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCardInc.Location = new System.Drawing.Point(744, 32);
            this.lblCardInc.Name = "lblCardInc";
            this.lblCardInc.Size = new System.Drawing.Size(60, 15);
            this.lblCardInc.TabIndex = 6;
            this.lblCardInc.Text = "Доход (₽):";
            // 
            // lblCardPhone
            // 
            this.lblCardPhone.AutoSize = true;
            this.lblCardPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCardPhone.Location = new System.Drawing.Point(548, 32);
            this.lblCardPhone.Name = "lblCardPhone";
            this.lblCardPhone.Size = new System.Drawing.Size(59, 15);
            this.lblCardPhone.TabIndex = 4;
            this.lblCardPhone.Text = "Телефон:";
            // 
            // lblCardPass
            // 
            this.lblCardPass.AutoSize = true;
            this.lblCardPass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardPass.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCardPass.Location = new System.Drawing.Point(352, 32);
            this.lblCardPass.Name = "lblCardPass";
            this.lblCardPass.Size = new System.Drawing.Size(57, 15);
            this.lblCardPass.TabIndex = 2;
            this.lblCardPass.Text = "Паспорт:";
            // 
            // txtClName
            // 
            this.txtClName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtClName.Location = new System.Drawing.Point(16, 52);
            this.txtClName.Name = "txtClName";
            this.txtClName.Size = new System.Drawing.Size(320, 23);
            this.txtClName.TabIndex = 1;
            this.txtClName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtClName_KeyPress);
            // 
            // lblCardFio
            // 
            this.lblCardFio.AutoSize = true;
            this.lblCardFio.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCardFio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblCardFio.Location = new System.Drawing.Point(16, 32);
            this.lblCardFio.Name = "lblCardFio";
            this.lblCardFio.Size = new System.Drawing.Size(37, 15);
            this.lblCardFio.TabIndex = 0;
            this.lblCardFio.Text = "ФИО:";
            // 
            // dgvClients
            // 
            this.dgvClients.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClients.Location = new System.Drawing.Point(14, 16);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.Size = new System.Drawing.Size(1156, 415);
            this.dgvClients.TabIndex = 0;
            this.dgvClients.SelectionChanged += new System.EventHandler(this.dgvClients_SelectionChanged);
            // 
            // tabAdmin
            // 
            this.tabAdmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.tabAdmin.Controls.Add(this.dgvAuditLogs);
            this.tabAdmin.Controls.Add(this.lblAuditTitle);
            this.tabAdmin.Controls.Add(this.btnDeleteUser);
            this.tabAdmin.Controls.Add(this.dgvUsers);
            this.tabAdmin.Controls.Add(this.lblUsersTitle);
            this.tabAdmin.Location = new System.Drawing.Point(4, 26);
            this.tabAdmin.Name = "tabAdmin";
            this.tabAdmin.Size = new System.Drawing.Size(1192, 606);
            this.tabAdmin.TabIndex = 3;
            this.tabAdmin.Text = "  4. Администрирование и ИБ  ";
            // 
            // dgvAuditLogs
            // 
            this.dgvAuditLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAuditLogs.Location = new System.Drawing.Point(14, 302);
            this.dgvAuditLogs.Name = "dgvAuditLogs";
            this.dgvAuditLogs.Size = new System.Drawing.Size(1156, 295);
            this.dgvAuditLogs.TabIndex = 4;
            // 
            // lblAuditTitle
            // 
            this.lblAuditTitle.AutoSize = true;
            this.lblAuditTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAuditTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.lblAuditTitle.Location = new System.Drawing.Point(16, 275);
            this.lblAuditTitle.Name = "lblAuditTitle";
            this.lblAuditTitle.Size = new System.Drawing.Size(229, 19);
            this.lblAuditTitle.TabIndex = 3;
            this.lblAuditTitle.Text = "Журнал аудита ИБ (Audit Logs):";
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnDeleteUser.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(970, 40);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(200, 42);
            this.btnDeleteUser.TabIndex = 2;
            this.btnDeleteUser.Text = "Удалить пользователя";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // dgvUsers
            // 
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.Location = new System.Drawing.Point(14, 40);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.Size = new System.Drawing.Size(940, 220);
            this.dgvUsers.TabIndex = 1;
            // 
            // lblUsersTitle
            // 
            this.lblUsersTitle.AutoSize = true;
            this.lblUsersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.lblUsersTitle.Location = new System.Drawing.Point(16, 12);
            this.lblUsersTitle.Name = "lblUsersTitle";
            this.lblUsersTitle.Size = new System.Drawing.Size(234, 19);
            this.lblUsersTitle.TabIndex = 0;
            this.lblUsersTitle.Text = "Учетные записи пользователей:";
            // 
            // txtClPhone
            // 
            this.txtClPhone.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtClPhone.Location = new System.Drawing.Point(551, 52);
            this.txtClPhone.Mask = "+7 (000) 000-00-00";
            this.txtClPhone.Name = "txtClPhone";
            this.txtClPhone.PromptChar = ' ';
            this.txtClPhone.Size = new System.Drawing.Size(180, 25);
            this.txtClPhone.TabIndex = 10;
            this.txtClPhone.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtClPhone_MaskInputRejected);
            // 
            // txtClPassport
            // 
            this.txtClPassport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtClPassport.Location = new System.Drawing.Point(355, 53);
            this.txtClPassport.Mask = "0000 000000";
            this.txtClPassport.Name = "txtClPassport";
            this.txtClPassport.Size = new System.Drawing.Size(180, 25);
            this.txtClPassport.TabIndex = 11;
            // 
            // btnExportContract
            // 
            this.btnExportContract.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(39)))), ((int)(((byte)(71)))));
            this.btnExportContract.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportContract.FlatAppearance.BorderSize = 0;
            this.btnExportContract.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportContract.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportContract.ForeColor = System.Drawing.Color.White;
            this.btnExportContract.Location = new System.Drawing.Point(659, 24);
            this.btnExportContract.Name = "btnExportContract";
            this.btnExportContract.Size = new System.Drawing.Size(230, 32);
            this.btnExportContract.TabIndex = 3;
            this.btnExportContract.Text = "Скачать договор";
            this.btnExportContract.UseVisualStyleBackColor = false;
            this.btnExportContract.Click += new System.EventHandler(this.btnExportContract_Click);
            // 
            // MainForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "БАНК • АРМ Сотрудника";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tabApplications.ResumeLayout(false);
            this.grpDecision.ResumeLayout(false);
            this.grpDecision.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvApplications)).EndInit();
            this.pnlAppTop.ResumeLayout(false);
            this.pnlAppTop.PerformLayout();
            this.tabContracts.ResumeLayout(false);
            this.grpSchedule.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPayments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).EndInit();
            this.tabClients.ResumeLayout(false);
            this.grpClientCard.ResumeLayout(false);
            this.grpClientCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numClIncome)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.tabAdmin.ResumeLayout(false);
            this.tabAdmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditLogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.MaskedTextBox txtClPhone;
        private System.Windows.Forms.MaskedTextBox txtClPassport;
        private System.Windows.Forms.Button btnExportContract;
    }
}
