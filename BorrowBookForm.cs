using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class BorrowBookForm : Form
    {
        private LibraryManager libraryManager;
        private Member currentMember;
        private DataGridView dataGridView;

        public BorrowBookForm(LibraryManager manager, Member member)
        {
            libraryManager = manager;
            currentMember = member;
            InitializeComponent();
            LoadAvailableBooks();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Borrow Book";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Borrow Book";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            this.Controls.Add(titleLabel);

            // Member Info Label
            Label memberInfoLabel = new Label();
            memberInfoLabel.Text = $"Member: {currentMember.Name} ({currentMember.MemberId}) | Books Borrowed: {currentMember.BorrowedBooks.Count}/{currentMember.GetMaxBooks()}";
            memberInfoLabel.Font = new Font("Arial", 10);
            memberInfoLabel.ForeColor = Color.DarkSlateGray;
            memberInfoLabel.AutoSize = true;
            memberInfoLabel.Location = new Point(20, 50);
            this.Controls.Add(memberInfoLabel);

            // Available Books Label
            Label availableLabel = new Label();
            availableLabel.Text = "Available Books:";
            availableLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            availableLabel.AutoSize = true;
            availableLabel.Location = new Point(20, 80);
            this.Controls.Add(availableLabel);

            // DataGridView for available books
            dataGridView = new DataGridView();
            dataGridView.Name = "dgvBooks";
            dataGridView.Location = new Point(20, 110);
            dataGridView.Size = new Size(740, 300);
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

            // Borrow Button
            Button borrowBtn = new Button();
            borrowBtn.Text = "Borrow Selected Book";
            borrowBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            borrowBtn.Size = new Size(150, 30);
            borrowBtn.Location = new Point(20, 5);
            borrowBtn.BackColor = Color.LightGreen;
            borrowBtn.Click += BorrowBtn_Click;
            buttonPanel.Controls.Add(borrowBtn);

            // Refresh Button
            Button refreshBtn = new Button();
            refreshBtn.Text = "Refresh";
            refreshBtn.Font = new Font("Arial", 10);
            refreshBtn.Size = new Size(80, 30);
            refreshBtn.Location = new Point(190, 5);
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

        private void LoadAvailableBooks()
        {
            dataGridView.DataSource = null;
            dataGridView.Columns.Clear();

            var availableBooks = libraryManager.GetAllBooks().Where(b => b.IsAvailable).ToList();
            dataGridView.DataSource = availableBooks;

            // Configure columns
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["ISBN"].HeaderText = "ISBN";
                dataGridView.Columns["Title"].HeaderText = "Title";
                dataGridView.Columns["Author"].HeaderText = "Author";
                dataGridView.Columns["PublicationYear"].HeaderText = "Year";
                dataGridView.Columns["Genre"].HeaderText = "Genre";
                dataGridView.Columns["IsAvailable"].Visible = false;
                dataGridView.Columns["BorrowerId"].Visible = false;
            }
        }

        private void BorrowBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var selectedBook = (Book)dataGridView.SelectedRows[0].DataBoundItem;
                
                try
                {
                    // Check if member has reached borrowing limit
                    if (currentMember.BorrowedBooks.Count >= currentMember.GetMaxBooks())
                    {
                        MessageBox.Show($"You have reached your borrowing limit of {currentMember.GetMaxBooks()} books.", 
                            "Borrowing Limit Reached", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    libraryManager.BorrowBook(selectedBook.ISBN, currentMember.MemberId);
                    libraryManager.SaveToFile("books.txt", "members.txt");

                    MessageBox.Show($"Book '{selectedBook.Title}' borrowed successfully!\nDue Date: {DateTime.Now.AddDays(14):yyyy-MM-dd}", 
                        "Borrow Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadAvailableBooks();
                }
                catch (BookNotAvailableException ex)
                {
                    MessageBox.Show(ex.Message, "Borrow Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (BorrowingLimitExceededException ex)
                {
                    MessageBox.Show(ex.Message, "Borrow Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred: {ex.Message}", "Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a book to borrow.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadAvailableBooks();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

