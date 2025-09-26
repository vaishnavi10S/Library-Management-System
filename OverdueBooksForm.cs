using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class OverdueBooksForm : Form
    {
        private LibraryManager libraryManager;
        private DataGridView dataGridView;

        public OverdueBooksForm(LibraryManager manager)
        {
            libraryManager = manager;
            InitializeComponent();
            LoadOverdueBooks();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Overdue Books Report";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Overdue Books Report";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            this.Controls.Add(titleLabel);

            // DataGridView for overdue books
            dataGridView = new DataGridView();
            dataGridView.Name = "dgvBooks";
            dataGridView.Location = new Point(20, 60);
            dataGridView.Size = new Size(740, 350);
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            this.Controls.Add(dataGridView);

            // Buttons Panel
            Panel buttonPanel = new Panel();
            buttonPanel.Location = new Point(20, 430);
            buttonPanel.Size = new Size(740, 40);
            buttonPanel.BackColor = Color.LightGray;
            this.Controls.Add(buttonPanel);

            // Refresh Button
            Button refreshBtn = new Button();
            refreshBtn.Text = "Refresh";
            refreshBtn.Font = new Font("Arial", 10);
            refreshBtn.Size = new Size(80, 30);
            refreshBtn.Location = new Point(20, 5);
            refreshBtn.BackColor = Color.LightBlue;
            refreshBtn.Click += RefreshBtn_Click;
            buttonPanel.Controls.Add(refreshBtn);

            // Close Button
            Button closeBtn = new Button();
            closeBtn.Text = "Close";
            closeBtn.Font = new Font("Arial", 10);
            closeBtn.Size = new Size(80, 30);
            closeBtn.Location = new Point(650, 5);
            closeBtn.BackColor = Color.LightGray;
            closeBtn.Click += CloseBtn_Click;
            buttonPanel.Controls.Add(closeBtn);

            this.ResumeLayout(false);
        }

        private void LoadOverdueBooks()
        {
            dataGridView.DataSource = null;
            dataGridView.Columns.Clear();

            var borrowedBooks = libraryManager.GetBorrowedBooks();
            var overdueBooks = new System.Collections.Generic.List<object>();

            foreach (var kvp in borrowedBooks)
            {
                if (kvp.Value < DateTime.Now) // Book is overdue
                {
                    var book = libraryManager[kvp.Key];
                    if (book != null)
                    {
                        var member = libraryManager.GetAllMembers().FirstOrDefault(m => m.MemberId == book.BorrowerId);
                        var daysOverdue = (DateTime.Now - kvp.Value).Days;
                        var fine = member?.CalculateFine(kvp.Value) ?? 0;

                        overdueBooks.Add(new
                        {
                            ISBN = book.ISBN,
                            Title = book.Title,
                            Author = book.Author,
                            BorrowerId = book.BorrowerId,
                            BorrowerName = member?.Name ?? "Unknown",
                            DueDate = kvp.Value.ToString("yyyy-MM-dd"),
                            DaysOverdue = daysOverdue,
                            Fine = fine.ToString("C2")
                        });
                    }
                }
            }

            dataGridView.DataSource = overdueBooks;

            // Configure columns
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["ISBN"].HeaderText = "ISBN";
                dataGridView.Columns["Title"].HeaderText = "Title";
                dataGridView.Columns["Author"].HeaderText = "Author";
                dataGridView.Columns["BorrowerId"].HeaderText = "Borrower ID";
                dataGridView.Columns["BorrowerName"].HeaderText = "Borrower Name";
                dataGridView.Columns["DueDate"].HeaderText = "Due Date";
                dataGridView.Columns["DaysOverdue"].HeaderText = "Days Overdue";
                dataGridView.Columns["Fine"].HeaderText = "Fine Amount";
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadOverdueBooks();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

