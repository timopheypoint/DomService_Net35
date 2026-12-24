using System;
using System.Drawing;
using System.Windows.Forms;
using DomService.Models;
using DomService.Services;

namespace DomService.Forms
{
    public class AdminForm : Form
    {
        private DataGridView dgvUsers;
        private ListBox lstLog;

        public AdminForm()
        {
            this.Text = "Панель администратора";
            this.Size = new Size(800, 550);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10);

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            // --- Вкладка пользователи ---
            TabPage tabUsers = new TabPage("Операторы и пользователи");

            dgvUsers = new DataGridView();
            dgvUsers.Dock = DockStyle.Top;
            dgvUsers.Height = 280;
            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.Columns.Add("Login", "Логин");
            dgvUsers.Columns.Add("Name", "ФИО");
            dgvUsers.Columns.Add("Role", "Роль");
            dgvUsers.Columns.Add("Status", "Статус");

            RefreshUsers();

            Button btnBlock = new Button();
            btnBlock.Text = "Заблокировать / Разблокировать";
            btnBlock.Location = new Point(15, 300);
            btnBlock.Size = new Size(250, 35);
            btnBlock.Click += new EventHandler(BtnBlock_Click);

            Button btnAdd = new Button();
            btnAdd.Text = "Добавить оператора";
            btnAdd.Location = new Point(280, 300);
            btnAdd.Size = new Size(180, 35);
            btnAdd.Click += new EventHandler(BtnAdd_Click);

            tabUsers.Controls.Add(dgvUsers);
            tabUsers.Controls.Add(btnBlock);
            tabUsers.Controls.Add(btnAdd);

            // --- Вкладка логи ---
            TabPage tabLog = new TabPage("Системный журнал");
            lstLog = new ListBox();
            lstLog.Dock = DockStyle.Fill;
            lstLog.Font = new Font("Consolas", 9);

            for (int i = DataStore.SystemLog.Count - 1; i >= 0; i--)
                lstLog.Items.Add(DataStore.SystemLog[i]);

            tabLog.Controls.Add(lstLog);

            // --- Вкладка тарифы ---
            TabPage tabTariffs = new TabPage("Тарифы / информация");
            Label lblInfo = new Label();
            lblInfo.Text = "Управление тарифами (учебный упрощённый режим).\n\n" +
                           "В реальной системе здесь можно было бы менять ставки\n" +
                           "за кВт·ч, м³ газа и воды.\n\n" +
                           "Текущие демонстрационные начисления заданы в DataStore.";
            lblInfo.Location = new Point(20, 20);
            lblInfo.Size = new Size(700, 200);
            lblInfo.Font = new Font("Segoe UI", 11);
            tabTariffs.Controls.Add(lblInfo);

            tabs.TabPages.Add(tabUsers);
            tabs.TabPages.Add(tabLog);
            tabs.TabPages.Add(tabTariffs);
            this.Controls.Add(tabs);
        }

        private void RefreshUsers()
        {
            dgvUsers.Rows.Clear();
            foreach (User u in DataStore.Users)
            {
                string role = "";
                switch (u.Role)
                {
                    case UserRole.Payer: role = "Плательщик"; break;
                    case UserRole.Operator: role = "Оператор"; break;
                    case UserRole.Admin: role = "Администратор"; break;
                }
                dgvUsers.Rows.Add(u.Login, u.FullName, role, u.IsBlocked ? "Заблокирован" : "Активен");
            }
        }

        private void BtnBlock_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            string login = dgvUsers.CurrentRow.Cells[0].Value != null
                ? dgvUsers.CurrentRow.Cells[0].Value.ToString() : "";

            User user = null;
            foreach (User u in DataStore.Users)
            {
                if (u.Login == login)
                {
                    user = u;
                    break;
                }
            }
            if (user == null || user.Role == UserRole.Admin) return;

            user.IsBlocked = !user.IsBlocked;
            DataStore.Log((user.IsBlocked ? "Заблокирован" : "Разблокирован") + " пользователь " + login);
            RefreshUsers();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string login = "oper" + (DataStore.Users.Count + 1);
            User newUser = new User(login, "12345", "Оператор " + login, UserRole.Operator);
            DataStore.Users.Add(newUser);
            DataStore.Log("Добавлен оператор " + login);
            RefreshUsers();
            MessageBox.Show("Добавлен оператор\nЛогин: " + login + "\nПароль: 12345", "Успех");
        }
    }
}
