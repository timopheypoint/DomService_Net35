using System;
using System.Drawing;
using System.Windows.Forms;
using DomService.Models;
using DomService.Services;

namespace DomService.Forms
{
    public class LoginForm : Form
    {
        private TextBox tbLogin;
        private TextBox tbPassword;
        private Button btnLogin;
        private Label lblStatus;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "ДомСервис — Вход в систему";
            this.Size = new Size(420, 280);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 245, 250);

            Label lblTitle = new Label();
            lblTitle.Text = "Платёжная система ЖКХ\n«ДомСервис»";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Size = new Size(360, 55);

            Label lblLogin = new Label();
            lblLogin.Text = "Логин:";
            lblLogin.Location = new Point(50, 85);
            lblLogin.AutoSize = true;

            tbLogin = new TextBox();
            tbLogin.Location = new Point(50, 105);
            tbLogin.Size = new Size(300, 28);
            tbLogin.Font = new Font("Segoe UI", 11);

            Label lblPass = new Label();
            lblPass.Text = "Пароль:";
            lblPass.Location = new Point(50, 145);
            lblPass.AutoSize = true;

            tbPassword = new TextBox();
            tbPassword.Location = new Point(50, 165);
            tbPassword.Size = new Size(300, 28);
            tbPassword.Font = new Font("Segoe UI", 11);
            tbPassword.UseSystemPasswordChar = true;

            btnLogin = new Button();
            btnLogin.Text = "Войти";
            btnLogin.Location = new Point(50, 205);
            btnLogin.Size = new Size(300, 40);
            btnLogin.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnLogin.BackColor = Color.FromArgb(0, 120, 215);
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Click += new EventHandler(BtnLogin_Click);

            lblStatus = new Label();
            lblStatus.Location = new Point(50, 250);
            lblStatus.Size = new Size(300, 20);
            lblStatus.ForeColor = Color.DarkRed;
            lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            this.AcceptButton = btnLogin;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblLogin);
            this.Controls.Add(tbLogin);
            this.Controls.Add(lblPass);
            this.Controls.Add(tbPassword);
            this.Controls.Add(btnLogin);
            this.Controls.Add(lblStatus);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            User user = DataStore.Authenticate(tbLogin.Text.Trim(), tbPassword.Text);
            if (user == null)
            {
                lblStatus.Text = "Неверный логин или пароль";
                return;
            }

            DataStore.Log("Вход: " + user.FullName + " (" + user.Role + ")");
            tbLogin.Text = "";
            tbPassword.Text = "";
            lblStatus.Text = "";
            this.Hide();

            MainForm main = new MainForm(user);
            // После закрытия главной формы (Выход) — снова показать вход.
            // Процесс не перезапускается, оплаты в памяти сохраняются.
            main.FormClosed += new FormClosedEventHandler(Main_FormClosed);
            main.Show();
        }

        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }
    }
}
