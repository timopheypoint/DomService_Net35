using System;
using System.Drawing;
using System.Windows.Forms;
using DomService.Models;
using DomService.Services;

namespace DomService.Forms
{
    public class MainForm : Form
    {
        private User _currentUser;
        private AudioService _audio;
        private PaymentController _controller;
        private DocumentService _docService;

        private TextBox tbAccount;
        private Button btnFind;
        private DataGridView dgvCharges;
        private DataGridView dgvAccounts;
        private Label lblOwner;
        private Label lblAddress;
        private Label lblTotal;
        private Label lblStatus;
        private Button btnPay;
        private Button btnHelp;
        private Button btnReceipt;
        private Button btnHistory;
        private Button btnDebts;
        private Button btnCancel;
        private Button btnAdmin;
        private Button btnLogout;
        private RichTextBox rtbDoc;
        private PictureBox picProgress;
        private Timer tmrAnimation;
        private ProgressBar progressBar;
        private Panel pnlMain;
        private Panel pnlLeft;
        private Label lblAccountsTitle;

        private Account _currentAccount;
        private int _animFrame;

        public MainForm(User user)
        {
            _currentUser = user;
            _audio = new AudioService();
            _controller = new PaymentController(_audio);
            InitializeComponent();
            ApplyRolePermissions();
            this.KeyPreview = true;
            this.KeyDown += new KeyEventHandler(MainForm_KeyDown);

            // Плательщик: сразу загружаем его счёт
            if (_currentUser.Role == UserRole.Payer && !string.IsNullOrEmpty(_currentUser.AccountNumber))
            {
                tbAccount.Text = _currentUser.AccountNumber;
                tbAccount.ReadOnly = true;
                btnFind.Enabled = false;
                LoadAccount(_currentUser.AccountNumber);
            }
            else if (_currentUser.Role == UserRole.Operator || _currentUser.Role == UserRole.Admin)
            {
                FillAccountsList();
            }
        }

        private void InitializeComponent()
        {
            this.Text = "ДомСервис — " + _currentUser.FullName + " (" + RoleName(_currentUser.Role) + ")";
            this.Size = new Size(1000, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 248, 252);
            this.Font = new Font("Segoe UI", 10);

            // === Верхняя панель ===
            Panel pnlTop = new Panel();
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Height = 50;
            pnlTop.BackColor = Color.FromArgb(0, 90, 160);

            Label lblTitle = new Label();
            lblTitle.Text = "Платёжная система ЖКХ «ДомСервис»";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.Location = new Point(15, 12);
            lblTitle.AutoSize = true;

            btnLogout = new Button();
            btnLogout.Text = "Выход";
            btnLogout.Location = new Point(880, 10);
            btnLogout.Size = new Size(90, 30);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = Color.FromArgb(180, 50, 50);
            btnLogout.Click += new EventHandler(BtnLogout_Click);

            pnlTop.Controls.Add(lblTitle);
            pnlTop.Controls.Add(btnLogout);

            // === Левая панель (список счетов для оператора/админа) ===
            pnlLeft = new Panel();
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Width = 280;
            pnlLeft.BackColor = Color.FromArgb(235, 240, 245);
            pnlLeft.Visible = false;
            pnlLeft.Padding = new Padding(8);

            lblAccountsTitle = new Label();
            lblAccountsTitle.Text = "Все лицевые счета";
            lblAccountsTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblAccountsTitle.Dock = DockStyle.Top;
            lblAccountsTitle.Height = 30;
            lblAccountsTitle.TextAlign = ContentAlignment.MiddleLeft;

            dgvAccounts = new DataGridView();
            dgvAccounts.Dock = DockStyle.Fill;
            dgvAccounts.ReadOnly = true;
            dgvAccounts.AllowUserToAddRows = false;
            dgvAccounts.AllowUserToDeleteRows = false;
            dgvAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAccounts.MultiSelect = false;
            dgvAccounts.RowHeadersVisible = false;
            dgvAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAccounts.BackgroundColor = Color.White;
            dgvAccounts.Columns.Add("Num", "Счёт");
            dgvAccounts.Columns.Add("Owner", "Владелец");
            dgvAccounts.Columns.Add("Debt", "Долг");
            dgvAccounts.Columns[0].FillWeight = 40;
            dgvAccounts.Columns[1].FillWeight = 40;
            dgvAccounts.Columns[2].FillWeight = 20;
            dgvAccounts.CellClick += new DataGridViewCellEventHandler(DgvAccounts_CellClick);

            pnlLeft.Controls.Add(dgvAccounts);
            pnlLeft.Controls.Add(lblAccountsTitle);

            // === Основная панель ===
            pnlMain = new Panel();
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Padding = new Padding(15);

            Label lblAcc = new Label();
            lblAcc.Text = "Лицевой счёт:";
            lblAcc.Location = new Point(15, 15);
            lblAcc.AutoSize = true;

            tbAccount = new TextBox();
            tbAccount.Location = new Point(130, 12);
            tbAccount.Size = new Size(180, 28);
            tbAccount.Font = new Font("Segoe UI", 11);

            btnFind = new Button();
            btnFind.Text = "Найти";
            btnFind.Location = new Point(320, 10);
            btnFind.Size = new Size(90, 32);
            btnFind.BackColor = Color.FromArgb(0, 120, 215);
            btnFind.ForeColor = Color.White;
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.Click += new EventHandler(BtnFind_Click);

            lblOwner = new Label();
            lblOwner.Text = "Владелец: —";
            lblOwner.Location = new Point(15, 55);
            lblOwner.Size = new Size(450, 22);

            lblAddress = new Label();
            lblAddress.Text = "Адрес: —";
            lblAddress.Location = new Point(15, 78);
            lblAddress.Size = new Size(450, 22);

            // Таблица начислений / задолженностей
            Label lblCharges = new Label();
            lblCharges.Text = "Начисления и задолженность:";
            lblCharges.Location = new Point(15, 105);
            lblCharges.AutoSize = true;
            lblCharges.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            dgvCharges = new DataGridView();
            dgvCharges.Location = new Point(15, 130);
            dgvCharges.Size = new Size(520, 200);
            dgvCharges.AllowUserToAddRows = false;
            dgvCharges.AllowUserToDeleteRows = false;
            dgvCharges.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCharges.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCharges.BackgroundColor = Color.White;
            dgvCharges.RowHeadersVisible = false;

            DataGridViewCheckBoxColumn colSelect = new DataGridViewCheckBoxColumn();
            colSelect.Name = "colSelect";
            colSelect.HeaderText = "Оплатить";
            colSelect.Width = 70;
            dgvCharges.Columns.Add(colSelect);

            DataGridViewTextBoxColumn colService = new DataGridViewTextBoxColumn();
            colService.Name = "colService";
            colService.HeaderText = "Услуга";
            colService.ReadOnly = true;
            dgvCharges.Columns.Add(colService);

            DataGridViewTextBoxColumn colPeriod = new DataGridViewTextBoxColumn();
            colPeriod.Name = "colPeriod";
            colPeriod.HeaderText = "Период";
            colPeriod.ReadOnly = true;
            dgvCharges.Columns.Add(colPeriod);

            DataGridViewTextBoxColumn colAmount = new DataGridViewTextBoxColumn();
            colAmount.Name = "colAmount";
            colAmount.HeaderText = "Сумма, руб.";
            colAmount.ReadOnly = true;
            dgvCharges.Columns.Add(colAmount);

            dgvCharges.CellValueChanged += new DataGridViewCellEventHandler(DgvCharges_CellValueChanged);
            dgvCharges.CurrentCellDirtyStateChanged += new EventHandler(DgvCharges_CurrentCellDirtyStateChanged);

            lblTotal = new Label();
            lblTotal.Text = "Итого к оплате: 0,00 руб.";
            lblTotal.Location = new Point(15, 340);
            lblTotal.Size = new Size(520, 30);
            lblTotal.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(0, 100, 0);

            btnPay = new Button();
            btnPay.Text = "Оплатить";
            btnPay.Location = new Point(15, 380);
            btnPay.Size = new Size(160, 45);
            btnPay.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnPay.BackColor = Color.FromArgb(0, 150, 80);
            btnPay.ForeColor = Color.White;
            btnPay.FlatStyle = FlatStyle.Flat;
            btnPay.Click += new EventHandler(BtnPay_Click);

            btnHelp = new Button();
            btnHelp.Text = "Справка (F1)";
            btnHelp.Location = new Point(190, 380);
            btnHelp.Size = new Size(140, 45);
            btnHelp.FlatStyle = FlatStyle.Flat;
            btnHelp.Click += new EventHandler(BtnHelp_Click);

            btnReceipt = new Button();
            btnReceipt.Text = "Образец квитанции";
            btnReceipt.Location = new Point(345, 380);
            btnReceipt.Size = new Size(160, 45);
            btnReceipt.FlatStyle = FlatStyle.Flat;
            btnReceipt.Click += new EventHandler(BtnReceipt_Click);

            btnHistory = new Button();
            btnHistory.Text = "История платежей";
            btnHistory.Location = new Point(15, 440);
            btnHistory.Size = new Size(150, 40);
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Visible = false;
            btnHistory.Click += new EventHandler(BtnHistory_Click);

            btnDebts = new Button();
            btnDebts.Text = "Все задолженности";
            btnDebts.Location = new Point(175, 440);
            btnDebts.Size = new Size(150, 40);
            btnDebts.FlatStyle = FlatStyle.Flat;
            btnDebts.BackColor = Color.FromArgb(255, 230, 200);
            btnDebts.Visible = false;
            btnDebts.Click += new EventHandler(BtnDebts_Click);

            btnCancel = new Button();
            btnCancel.Text = "Отменить оплату";
            btnCancel.Location = new Point(335, 440);
            btnCancel.Size = new Size(150, 40);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Visible = false;
            btnCancel.Click += new EventHandler(BtnCancel_Click);

            btnAdmin = new Button();
            btnAdmin.Text = "Админ-панель";
            btnAdmin.Location = new Point(495, 440);
            btnAdmin.Size = new Size(130, 40);
            btnAdmin.FlatStyle = FlatStyle.Flat;
            btnAdmin.Visible = false;
            btnAdmin.Click += new EventHandler(BtnAdmin_Click);

            lblStatus = new Label();
            lblStatus.Text = "Готово к работе.";
            lblStatus.Location = new Point(15, 500);
            lblStatus.Size = new Size(600, 25);
            lblStatus.ForeColor = Color.DarkSlateGray;

            // Правая панель: анимация + документы
            picProgress = new PictureBox();
            picProgress.Location = new Point(560, 130);
            picProgress.Size = new Size(280, 80);
            picProgress.BorderStyle = BorderStyle.FixedSingle;
            picProgress.BackColor = Color.White;
            picProgress.Visible = false;

            progressBar = new ProgressBar();
            progressBar.Location = new Point(560, 220);
            progressBar.Size = new Size(280, 25);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Visible = false;

            rtbDoc = new RichTextBox();
            rtbDoc.Location = new Point(560, 260);
            rtbDoc.Size = new Size(280, 250);
            rtbDoc.ReadOnly = true;
            rtbDoc.Visible = false;
            rtbDoc.Font = new Font("Consolas", 9);
            rtbDoc.BorderStyle = BorderStyle.FixedSingle;

            tmrAnimation = new Timer();
            tmrAnimation.Interval = 150;
            tmrAnimation.Tick += new EventHandler(TmrAnimation_Tick);

            pnlMain.Controls.Add(lblAcc);
            pnlMain.Controls.Add(tbAccount);
            pnlMain.Controls.Add(btnFind);
            pnlMain.Controls.Add(lblOwner);
            pnlMain.Controls.Add(lblAddress);
            pnlMain.Controls.Add(lblCharges);
            pnlMain.Controls.Add(dgvCharges);
            pnlMain.Controls.Add(lblTotal);
            pnlMain.Controls.Add(btnPay);
            pnlMain.Controls.Add(btnHelp);
            pnlMain.Controls.Add(btnReceipt);
            pnlMain.Controls.Add(btnHistory);
            pnlMain.Controls.Add(btnDebts);
            pnlMain.Controls.Add(btnCancel);
            pnlMain.Controls.Add(btnAdmin);
            pnlMain.Controls.Add(lblStatus);
            pnlMain.Controls.Add(picProgress);
            pnlMain.Controls.Add(progressBar);
            pnlMain.Controls.Add(rtbDoc);

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlLeft);
            this.Controls.Add(pnlTop);

            _docService = new DocumentService(rtbDoc);
        }

        private void ApplyRolePermissions()
        {
            if (_currentUser.Role == UserRole.Operator || _currentUser.Role == UserRole.Admin)
            {
                // Оператор и админ: просмотр счетов, история, задолженности — БЕЗ оплаты
                pnlLeft.Visible = true;
                btnHistory.Visible = true;
                btnDebts.Visible = true;
                btnCancel.Visible = true;
                btnPay.Visible = false;
                btnPay.Enabled = false;
                lblStatus.Text = "Режим просмотра. Выберите счёт слева. Оплата доступна только плательщикам.";
            }
            if (_currentUser.Role == UserRole.Admin)
                btnAdmin.Visible = true;

            if (_currentUser.Role == UserRole.Payer)
            {
                btnPay.Visible = true;
                btnPay.Enabled = true;
                lblStatus.Text = "Ваш лицевой счёт загружен. Выберите услуги и нажмите «Оплатить».";
            }
        }

        private string RoleName(UserRole r)
        {
            switch (r)
            {
                case UserRole.Payer: return "Плательщик";
                case UserRole.Operator: return "Оператор";
                case UserRole.Admin: return "Администратор";
                default: return "";
            }
        }

        // === Список счетов (оператор/админ) ===

        private void FillAccountsList()
        {
            dgvAccounts.Rows.Clear();
            foreach (Account acc in DataStore.Accounts)
            {
                decimal debt = acc.GetTotalDebt();
                int idx = dgvAccounts.Rows.Add(
                    acc.AccountNumber,
                    acc.OwnerName,
                    debt.ToString("N2")
                );
                dgvAccounts.Rows[idx].Tag = acc;
                if (debt > 0)
                    dgvAccounts.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                else
                    dgvAccounts.Rows[idx].DefaultCellStyle.ForeColor = Color.Gray;
            }
        }

        private void DgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Account acc = dgvAccounts.Rows[e.RowIndex].Tag as Account;
            if (acc == null) return;
            tbAccount.Text = acc.AccountNumber;
            LoadAccount(acc.AccountNumber);
        }

        // === Загрузка счёта ===

        private void BtnFind_Click(object sender, EventArgs e)
        {
            LoadAccount(tbAccount.Text.Trim());
        }

        private void LoadAccount(string num)
        {
            if (string.IsNullOrEmpty(num))
            {
                _audio.PlayError();
                lblStatus.Text = "Введите номер лицевого счёта";
                return;
            }

            _currentAccount = _controller.FindAccount(num);
            if (_currentAccount == null)
            {
                lblOwner.Text = "Владелец: —";
                lblAddress.Text = "Адрес: —";
                dgvCharges.Rows.Clear();
                lblTotal.Text = "Итого к оплате: 0,00 руб.";
                lblStatus.Text = "Счёт не найден";
                return;
            }

            lblOwner.Text = "Владелец: " + _currentAccount.OwnerName;
            lblAddress.Text = "Адрес: " + _currentAccount.Address;
            FillChargesGrid();
            lblStatus.Text = "Счёт загружен. Выберите услуги с задолженностью и нажмите «Оплатить».";
        }

        private void FillChargesGrid()
        {
            dgvCharges.Rows.Clear();
            if (_currentAccount == null) return;

            foreach (Charge ch in _currentAccount.Charges)
            {
                int idx = dgvCharges.Rows.Add();
                bool hasDebt = ch.Amount > 0;
                dgvCharges.Rows[idx].Cells[0].Value = hasDebt;
                dgvCharges.Rows[idx].Cells[1].Value = ServiceTypeHelper.ToRussian(ch.Service);
                dgvCharges.Rows[idx].Cells[2].Value = ch.Period;
                dgvCharges.Rows[idx].Cells[3].Value = ch.Amount.ToString("N2");
                dgvCharges.Rows[idx].Tag = ch;

                if (!hasDebt)
                {
                    dgvCharges.Rows[idx].DefaultCellStyle.ForeColor = Color.Gray;
                    dgvCharges.Rows[idx].Cells[0].ReadOnly = true;
                    dgvCharges.Rows[idx].Cells[0].Value = false;
                }
                else
                {
                    dgvCharges.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 238);
                }
            }
            UpdateTotal();
        }

        private void UpdateTotal()
        {
            if (_currentAccount == null) return;

            decimal total = 0;
            foreach (DataGridViewRow row in dgvCharges.Rows)
            {
                Charge ch = row.Tag as Charge;
                if (ch != null)
                {
                    bool selected = false;
                    if (row.Cells[0].Value != null)
                        selected = Convert.ToBoolean(row.Cells[0].Value);
                    ch.IsSelected = selected;
                    if (selected)
                        total += ch.Amount;
                }
            }
            lblTotal.Text = "Итого к оплате: " + total.ToString("N2") + " руб.";
        }

        private void DgvCharges_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            UpdateTotal();
        }

        private void DgvCharges_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvCharges.IsCurrentCellDirty)
                dgvCharges.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        // === Оплата ===

        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (_currentAccount == null)
            {
                _audio.PlayError();
                lblStatus.Text = "Сначала выберите или найдите лицевой счёт";
                return;
            }

            UpdateTotal();
            bool hasSelected = false;
            foreach (Charge c in _currentAccount.Charges)
            {
                if (c.IsSelected && c.Amount > 0)
                {
                    hasSelected = true;
                    break;
                }
            }
            if (!hasSelected)
            {
                _audio.PlayError();
                lblStatus.Text = "Нет задолженности для оплаты или ничего не выбрано";
                return;
            }

            StartPaymentAnimation();
        }

        private void StartPaymentAnimation()
        {
            btnPay.Enabled = false;
            picProgress.Visible = true;
            progressBar.Visible = true;
            progressBar.Value = 0;
            _animFrame = 0;
            tmrAnimation.Start();
            lblStatus.Text = "Выполняется оплата...";
        }

        private void TmrAnimation_Tick(object sender, EventArgs e)
        {
            _animFrame++;
            int val = _animFrame * 8;
            if (val > 100) val = 100;
            progressBar.Value = val;

            string[] frames = new string[] {
                "Обработка \u2591\u2591\u2591\u2591\u2591",
                "Обработка \u2593\u2591\u2591\u2591\u2591",
                "Обработка \u2593\u2593\u2591\u2591\u2591",
                "Обработка \u2593\u2593\u2593\u2591\u2591",
                "Обработка \u2593\u2593\u2593\u2593\u2591",
                "Обработка \u2593\u2593\u2593\u2593\u2593"
            };

            using (Graphics g = picProgress.CreateGraphics())
            {
                g.Clear(Color.White);
                g.DrawString(frames[_animFrame % frames.Length],
                    new Font("Consolas", 14), Brushes.DarkBlue, 20, 25);
            }

            if (_animFrame >= 13)
            {
                tmrAnimation.Stop();
                progressBar.Value = 100;
                FinishPayment();
            }
        }

        private void FinishPayment()
        {
            PaymentRecord record = _controller.Pay(_currentAccount, _currentUser.Login);
            btnPay.Enabled = true;
            picProgress.Visible = false;
            progressBar.Visible = false;

            if (record == null)
            {
                lblStatus.Text = "Ошибка оплаты";
                return;
            }

            FillChargesGrid();
            // обновить список счетов слева
            if (pnlLeft.Visible)
                FillAccountsList();

            lblStatus.Text = "Оплата успешно выполнена. Квитанция № " + record.Id;
            rtbDoc.Visible = true;
            rtbDoc.Text = BuildReceiptText(record);
        }

        private string BuildReceiptText(PaymentRecord rec)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();
            sb.AppendLine("================================");
            sb.AppendLine("     КВИТАНЦИЯ ОБ ОПЛАТЕ");
            sb.AppendLine("         «ДомСервис»");
            sb.AppendLine("================================");
            sb.AppendLine("№ " + rec.Id);
            sb.AppendLine("Дата: " + rec.Date.ToString("dd.MM.yyyy HH:mm"));
            sb.AppendLine();
            sb.AppendLine("Лицевой счёт: " + rec.AccountNumber);
            sb.AppendLine("Плательщик:   " + rec.OwnerName);
            sb.AppendLine();
            sb.AppendLine("Услуги:");
            foreach (string s in rec.Services)
                sb.AppendLine("  - " + s);
            sb.AppendLine();
            sb.AppendLine("ИТОГО: " + rec.Amount.ToString("N2") + " руб.");
            sb.AppendLine();
            sb.AppendLine("Оператор: " + rec.OperatorLogin);
            sb.AppendLine("================================");
            sb.AppendLine("Спасибо за оплату!");
            return sb.ToString();
        }

        private void BtnHelp_Click(object sender, EventArgs e)
        {
            _docService.ShowInstruction();
            rtbDoc.Visible = true;
        }

        private void BtnReceipt_Click(object sender, EventArgs e)
        {
            _docService.ShowReceiptSample();
            rtbDoc.Visible = true;
        }

        private void BtnDebts_Click(object sender, EventArgs e)
        {
            DebtsForm debts = new DebtsForm();
            debts.ShowDialog(this);
            // после закрытия обновить список
            if (pnlLeft.Visible)
                FillAccountsList();
            if (_currentAccount != null)
                FillChargesGrid();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            if (DataStore.Payments.Count == 0)
            {
                _audio.PlayError();
                lblStatus.Text = "Нет платежей для отмены";
                return;
            }
            PaymentRecord last = null;
            for (int i = DataStore.Payments.Count - 1; i >= 0; i--)
            {
                if (!DataStore.Payments[i].IsCancelled)
                {
                    last = DataStore.Payments[i];
                    break;
                }
            }
            if (last == null)
            {
                _audio.PlayError();
                lblStatus.Text = "Нет активных платежей для отмены";
                return;
            }
            bool ok = _controller.CancelPayment(last.Id);
            if (ok)
            {
                _audio.PlayBeep();
                lblStatus.Text = "Отменена оплата № " + last.Id + " на сумму " + last.Amount.ToString("N2") + " руб.";
            }
            else
            {
                _audio.PlayError();
                lblStatus.Text = "Не удалось отменить оплату";
            }
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            HistoryForm hist = new HistoryForm();
            hist.ShowDialog(this);
        }

        private void BtnAdmin_Click(object sender, EventArgs e)
        {
            AdminForm admin = new AdminForm();
            admin.ShowDialog(this);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            // Просто закрываем форму — LoginForm снова покажется, данные в памяти остаются
            this.Close();
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (!tbAccount.ReadOnly)
                        LoadAccount(tbAccount.Text.Trim());
                    e.Handled = true;
                    break;
                case Keys.F1:
                    BtnHelp_Click(null, EventArgs.Empty);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    rtbDoc.Visible = false;
                    picProgress.Visible = false;
                    progressBar.Visible = false;
                    tmrAnimation.Stop();
                    lblStatus.Text = "Операция отменена";
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    foreach (DataGridViewRow row in dgvCharges.Rows)
                        row.Cells[0].Value = false;
                    UpdateTotal();
                    e.Handled = true;
                    break;
            }
        }
    }
}
