using System;
using System.Drawing;
using System.Windows.Forms;
using DomService.Models;
using DomService.Services;

namespace DomService.Forms
{
    public class DebtsForm : Form
    {
        private DataGridView dgvDebts;
        private Label lblSummary;

        public DebtsForm()
        {
            this.Text = "Задолженности по лицевым счетам";
            this.Size = new Size(900, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10);

            lblSummary = new Label();
            lblSummary.Dock = DockStyle.Top;
            lblSummary.Height = 35;
            lblSummary.TextAlign = ContentAlignment.MiddleLeft;
            lblSummary.Padding = new Padding(10, 0, 0, 0);
            lblSummary.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblSummary.BackColor = Color.FromArgb(255, 240, 230);

            dgvDebts = new DataGridView();
            dgvDebts.Dock = DockStyle.Fill;
            dgvDebts.ReadOnly = true;
            dgvDebts.AllowUserToAddRows = false;
            dgvDebts.AllowUserToDeleteRows = false;
            dgvDebts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDebts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDebts.RowHeadersVisible = false;
            dgvDebts.BackgroundColor = Color.White;

            dgvDebts.Columns.Add("Account", "Лицевой счёт");
            dgvDebts.Columns.Add("Owner", "Владелец");
            dgvDebts.Columns.Add("Electricity", "Свет");
            dgvDebts.Columns.Add("Gas", "Газ");
            dgvDebts.Columns.Add("Water", "Вода");
            dgvDebts.Columns.Add("Penalty", "Задолженность / пени");
            dgvDebts.Columns.Add("Total", "Итого");

            FillData();

            this.Controls.Add(dgvDebts);
            this.Controls.Add(lblSummary);
        }

        private void FillData()
        {
            dgvDebts.Rows.Clear();
            int debtorsCount = 0;
            decimal totalAll = 0;

            foreach (Account acc in DataStore.Accounts)
            {
                decimal light = 0, gas = 0, water = 0, penalty = 0;
                foreach (Charge ch in acc.Charges)
                {
                    if (ch.Service == ServiceType.Electricity) light = ch.Amount;
                    else if (ch.Service == ServiceType.Gas) gas = ch.Amount;
                    else if (ch.Service == ServiceType.Water) water = ch.Amount;
                    else if (ch.Service == ServiceType.Penalty) penalty = ch.Amount;
                }
                decimal total = light + gas + water + penalty;
                totalAll += total;

                int idx = dgvDebts.Rows.Add(
                    acc.AccountNumber,
                    acc.OwnerName,
                    light.ToString("N2"),
                    gas.ToString("N2"),
                    water.ToString("N2"),
                    penalty.ToString("N2"),
                    total.ToString("N2")
                );

                if (total > 0)
                {
                    debtorsCount++;
                    dgvDebts.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 235);
                }
                else
                {
                    dgvDebts.Rows[idx].DefaultCellStyle.ForeColor = Color.Gray;
                }
            }

            lblSummary.Text = "  Счетов с задолженностью: " + debtorsCount +
                              "   |   Общая сумма долгов: " + totalAll.ToString("N2") + " руб.";
        }
    }
}
