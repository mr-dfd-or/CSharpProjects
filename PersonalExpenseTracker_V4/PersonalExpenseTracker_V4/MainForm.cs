using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalExpenseTracker_V4
{
    public partial class MainForm : Form
    {
        private TextBox txtAmount;
        private TextBox txtCategory;
        private TextBox txtNote;
        private ComboBox cmbType;
        private DateTimePicker dtpDate;
        private DataGridView dgvTransactions;
        private Label lblTotal;

        public MainForm()
        {
            BuildInterface();
        }

        private void BuildInterface()
        {
            this.Text = "Personal Expense Tracker V4";
            this.Size = new Size(1000, 700);
            this.MinimumSize = new Size(850, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            TableLayoutPanel main = new TableLayoutPanel();
            main.Dock = DockStyle.Fill;
            main.Padding = new Padding(15);
            main.ColumnCount = 1;
            main.RowCount = 3;

            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 200));
            main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            main.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

            this.Controls.Add(main);

            // INPUT SECTION

            GroupBox input = new GroupBox();
            input.Text = "Transaction Details";
            input.Dock = DockStyle.Fill;

            TableLayoutPanel fields = new TableLayoutPanel();
            fields.Dock = DockStyle.Fill;
            fields.Padding = new Padding(10);
            fields.ColumnCount = 4;
            fields.RowCount = 4;

            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

            for (int i = 0; i < 4; i++)
                fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25));

            AddField(fields, "Amount:", 0, 0);
            txtAmount = new TextBox();
            txtAmount.Dock = DockStyle.Fill;
            fields.Controls.Add(txtAmount, 1, 0);

            AddField(fields, "Category:", 0, 1);
            txtCategory = new TextBox();
            txtCategory.Dock = DockStyle.Fill;
            fields.Controls.Add(txtCategory, 1, 1);

            AddField(fields, "Type:", 2, 0);
            cmbType = new ComboBox();
            cmbType.Dock = DockStyle.Fill;
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.Add("Expense");
            cmbType.Items.Add("Income");
            cmbType.SelectedIndex = 0;
            fields.Controls.Add(cmbType, 3, 0);

            AddField(fields, "Date:", 2, 1);
            dtpDate = new DateTimePicker();
            dtpDate.Dock = DockStyle.Fill;
            dtpDate.Format = DateTimePickerFormat.Short;
            fields.Controls.Add(dtpDate, 3, 1);

            AddField(fields, "Note:", 0, 2);
            txtNote = new TextBox();
            txtNote.Dock = DockStyle.Fill;
            fields.Controls.Add(txtNote, 1, 2);
            fields.SetColumnSpan(txtNote, 3);

            Button btnAdd = new Button();
            btnAdd.Text = "Add Transaction";
            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Click += AddTransaction;
            fields.Controls.Add(btnAdd, 3, 3);

            input.Controls.Add(fields);
            main.Controls.Add(input, 0, 0);

            // TRANSACTION TABLE

            dgvTransactions = new DataGridView();
            dgvTransactions.Dock = DockStyle.Fill;
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.ReadOnly = true;
            dgvTransactions.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.MultiSelect = false;

            dgvTransactions.Columns.Add("Type", "Type");
            dgvTransactions.Columns.Add("Amount", "Amount");
            dgvTransactions.Columns.Add("Category", "Category");
            dgvTransactions.Columns.Add("Note", "Note");
            dgvTransactions.Columns.Add("Date", "Date");

            main.Controls.Add(dgvTransactions, 0, 1);

            // BOTTOM SECTION

            FlowLayoutPanel bottom = new FlowLayoutPanel();
            bottom.Dock = DockStyle.Fill;
            bottom.FlowDirection = FlowDirection.LeftToRight;

            Button btnDelete = new Button();
            btnDelete.Text = "Delete Selected";
            btnDelete.AutoSize = true;
            btnDelete.Click += DeleteTransaction;

            lblTotal = new Label();
            lblTotal.Text = "Total Expenses: 0.00";
            lblTotal.AutoSize = true;
            lblTotal.Margin = new Padding(30, 8, 0, 0);

            bottom.Controls.Add(btnDelete);
            bottom.Controls.Add(lblTotal);

            main.Controls.Add(bottom, 0, 2);
        }

        private void AddField(
            TableLayoutPanel panel,
            string text,
            int column,
            int row)
        {
            Label label = new Label();
            label.Text = text;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;

            panel.Controls.Add(label, column, row);
        }

        private void AddTransaction(object sender, EventArgs e)
        {
            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount)
                || amount <= 0)
            {
                MessageBox.Show("Enter a valid amount.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCategory.Text))
            {
                MessageBox.Show("Enter a category.");
                return;
            }

            dgvTransactions.Rows.Add(
                cmbType.Text,
                amount.ToString("F2"),
                txtCategory.Text,
                txtNote.Text,
                dtpDate.Value.ToShortDateString()
            );

            txtAmount.Clear();
            txtCategory.Clear();
            txtNote.Clear();

            CalculateTotal();
        }

        private void DeleteTransaction(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a transaction first.");
                return;
            }

            foreach (DataGridViewRow row in dgvTransactions.SelectedRows)
            {
                dgvTransactions.Rows.Remove(row);
            }

            CalculateTotal();
        }

        private void CalculateTotal()
        {
            decimal total = 0;

            foreach (DataGridViewRow row in dgvTransactions.Rows)
            {
                if (Convert.ToString(row.Cells["Type"].Value) == "Expense")
                {
                    decimal amount;

                    if (decimal.TryParse(
                        Convert.ToString(row.Cells["Amount"].Value),
                        out amount))
                    {
                        total += amount;
                    }
                }
            }

            lblTotal.Text = "Total Expenses: " + total.ToString("F2");
        }
    }
}