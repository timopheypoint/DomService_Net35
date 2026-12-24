using System;
using System.Drawing;
using System.Windows.Forms;
using DomService.Models;
using DomService.Services;

namespace DomService.Forms
{
    public class HistoryForm : Form
    {
        public HistoryForm()
        {
            this.Text = "История платежей";
            this.Size = new Size(750, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10);

            if (DataStore.Payments.Count == 0)
            {
                Label lbl = new Label();
                lbl.Text = "Платежей пока нет";
                lbl.Dock = DockStyle.Fill;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Font = new Font("Segoe UI", 12);
                this.Controls.Add(lbl);
                return;
            }

            DataGridView dgv = new DataGridView();
            dgv.Dock = DockStyle.Fill;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;

            dgv.Columns.Add("Id", "№");
            dgv.Columns.Add("Date", "Дата");
            dgv.Columns.Add("Account", "Счёт");
            dgv.Columns.Add("Owner", "Плательщик");
            dgv.Columns.Add("Amount", "Сумма, ₽");
            dgv.Columns.Add("Operator", "Оператор");
            dgv.Columns.Add("Status", "Статус");

            // в обратном порядке (новые сверху)
            for (int i = DataStore.Payments.Count - 1; i >= 0; i--)
            {
                PaymentRecord p = DataStore.Payments[i];
                dgv.Rows.Add(
                    p.Id,
                    p.Date.ToString("dd.MM.yyyy HH:mm"),
                    p.AccountNumber,
                    p.OwnerName,
                    p.Amount.ToString("N2"),
                    p.OperatorLogin,
                    p.IsCancelled ? "Отменён" : "Оплачен"
                );
            }

            this.Controls.Add(dgv);
        }
    }
}
