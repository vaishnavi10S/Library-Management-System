using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class BookManagementForm : Form
    {
        private LibraryManager libraryManager;
        private DataGridView dataGridView;

        public BookManagementForm(LibraryManager manager)
        {
            libraryManager = manager;
            InitializeComponent();
            LoadBooks();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Book Management";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Book Catalog";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            this.Controls.Add(titleLabel);

            // DataGridView for books
            dataGridView = new DataGridView();
            dataGridView.Name = "dgvBooks";
            dataGridView.Location = new Point(20, 60);
            dataGridView.Size = new Size(840, 400);
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            this.Controls.Add(dataGridView);

            // Buttons Panel
            Panel buttonPanel = new Panel();
            buttonPanel.Location = new Point(20, 480);
            buttonPanel.Size = new Size(840, 60);
            buttonPanel.BackColor = Color.LightGray;
            this.Controls.Add(buttonPanel);

            // Add Book Button
            Button addBtn = new Button();
            addBtn.Text = "Add Book";
            addBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            addBtn.Size = new Size(100, 35);
            addBtn.Location = new Point(20, 15);
            addBtn.BackColor = Color.LightGreen;
            addBtn.Click += AddBtn_Click;
            buttonPanel.Controls.Add(addBtn);

            // Update Book Button
            Button updateBtn = new Button();
            updateBtn.Text = "Update Book";
            updateBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            updateBtn.Size = new Size(100, 35);
            updateBtn.Location = new Point(140, 15);
            updateBtn.BackColor = Color.LightYellow;
            updateBtn.Click += UpdateBtn_Click;
            buttonPanel.Controls.Add(updateBtn);

            // Delete Book Button
            Button deleteBtn = new Button();
            deleteBtn.Text = "Delete Book";
            deleteBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            deleteBtn.Size = new Size(100, 35);
            deleteBtn.Location = new Point(260, 15);
            deleteBtn.BackColor = Color.LightCoral;
            deleteBtn.Click += DeleteBtn_Click;
            buttonPanel.Controls.Add(deleteBtn);

            // Refresh Button
            Button refreshBtn = new Button();
            refreshBtn.Text = "Refresh";
            refreshBtn.Font = new Font("Arial", 10);
            refreshBtn.Size = new Size(80, 35);
            refreshBtn.Location = new Point(380, 15);
            refreshBtn.BackColor = Color.LightBlue;
            refreshBtn.Click += RefreshBtn_Click;
            buttonPanel.Controls.Add(refreshBtn);

            // Close Button
            Button closeBtn = new Button();
            closeBtn.Text = "Close";
            closeBtn.Font = new Font("Arial", 10);
            closeBtn.Size = new Size(80, 35);
            closeBtn.Location = new Point(740, 15);
            closeBtn.BackColor = Color.LightGray;
            closeBtn.Click += CloseBtn_Click;
            buttonPanel.Controls.Add(closeBtn);

            this.ResumeLayout(false);
        }

        private void LoadBooks()
        {
            dataGridView.DataSource = null;
            dataGridView.Columns.Clear();

            var books = libraryManager.GetAllBooks();
            dataGridView.DataSource = books;

            // Configure columns
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["ISBN"].HeaderText = "ISBN";
                dataGridView.Columns["Title"].HeaderText = "Title";
                dataGridView.Columns["Author"].HeaderText = "Author";
                dataGridView.Columns["PublicationYear"].HeaderText = "Year";
                dataGridView.Columns["Genre"].HeaderText = "Genre";
                dataGridView.Columns["IsAvailable"].HeaderText = "Available";
                dataGridView.Columns["BorrowerId"].HeaderText = "Borrower ID";

                // Hide some columns that are not needed for display
                if (dataGridView.Columns.Contains("BorrowerId"))
                    dataGridView.Columns["BorrowerId"].Visible = false;
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            AddBookForm addForm = new AddBookForm(libraryManager);
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadBooks();
            }
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var selectedBook = (Book)dataGridView.SelectedRows[0].DataBoundItem;
                UpdateBookForm updateForm = new UpdateBookForm(libraryManager, selectedBook);
                if (updateForm.ShowDialog() == DialogResult.OK)
                {
                    LoadBooks();
                }
            }
            else
            {
                MessageBox.Show("Please select a book to update.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                var selectedBook = (Book)dataGridView.SelectedRows[0].DataBoundItem;
                
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the book '{selectedBook.Title}'?", 
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        libraryManager.DeleteBook(selectedBook.ISBN);
                        libraryManager.SaveToFile("books.txt", "members.txt");
                        LoadBooks();
                        MessageBox.Show("Book deleted successfully!", "Success", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting book: {ex.Message}", "Error", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a book to delete.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

