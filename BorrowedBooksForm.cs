using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class BorrowedBooksForm : Form
    {
        private LibraryManager libraryManager;
        private DataGridView dataGridView;

        public BorrowedBooksForm(LibraryManager manager)
        {
            libraryManager = manager;
            InitializeComponent();
            LoadBorrowedBooks();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Borrowed Books Report";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Currently Borrowed Books";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            this.Controls.Add(titleLabel);

            // DataGridView for borrowed books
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

        private void LoadBorrowedBooks()
        {
            dataGridView.DataSource = null;
            dataGridView.Columns.Clear();

            var borrowedBooks = libraryManager.GetAllBooks()
                .Where(b => !b.IsAvailable)
                .ToList();
            
            dataGridView.DataSource = borrowedBooks;

            // Configure columns
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["ISBN"].HeaderText = "ISBN";
                dataGridView.Columns["Title"].HeaderText = "Title";
                dataGridView.Columns["Author"].HeaderText = "Author";
                dataGridView.Columns["PublicationYear"].HeaderText = "Year";
                dataGridView.Columns["Genre"].HeaderText = "Genre";
                dataGridView.Columns["BorrowerId"].HeaderText = "Borrower ID";
                dataGridView.Columns["IsAvailable"].Visible = false;
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadBorrowedBooks();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

