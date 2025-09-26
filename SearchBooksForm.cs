using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class SearchBooksForm : Form
    {
        private LibraryManager libraryManager;
        private DataGridView dataGridView;

        public SearchBooksForm(LibraryManager manager)
        {
            libraryManager = manager;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Search Books";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Search Books";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            this.Controls.Add(titleLabel);

            // Search Panel
            Panel searchPanel = new Panel();
            searchPanel.Location = new Point(20, 60);
            searchPanel.Size = new Size(740, 60);
            searchPanel.BackColor = Color.LightGray;
            this.Controls.Add(searchPanel);

            // Search Label
            Label searchLabel = new Label();
            searchLabel.Text = "Search:";
            searchLabel.Font = new Font("Arial", 10);
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(20, 20);
            searchPanel.Controls.Add(searchLabel);

            // Search TextBox
            TextBox searchTextBox = new TextBox();
            searchTextBox.Name = "txtSearch";
            searchTextBox.Size = new Size(300, 25);
            searchTextBox.Location = new Point(80, 18);
            searchTextBox.TextChanged += SearchTextBox_TextChanged;
            searchPanel.Controls.Add(searchTextBox);

            // Genre Filter Label
            Label genreLabel = new Label();
            genreLabel.Text = "Genre:";
            genreLabel.Font = new Font("Arial", 10);
            genreLabel.AutoSize = true;
            genreLabel.Location = new Point(400, 20);
            searchPanel.Controls.Add(genreLabel);

            // Genre ComboBox
            ComboBox genreComboBox = new ComboBox();
            genreComboBox.Name = "cmbGenre";
            genreComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genreComboBox.Size = new Size(150, 25);
            genreComboBox.Location = new Point(450, 18);
            genreComboBox.Items.Add("All Genres");
            genreComboBox.Items.AddRange(Enum.GetNames(typeof(Genre)));
            genreComboBox.SelectedIndex = 0;
            genreComboBox.SelectedIndexChanged += GenreComboBox_SelectedIndexChanged;
            searchPanel.Controls.Add(genreComboBox);

            // DataGridView for search results
            dataGridView = new DataGridView();
            dataGridView.Name = "dgvBooks";
            dataGridView.Location = new Point(20, 140);
            dataGridView.Size = new Size(740, 280);
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.ReadOnly = true;
            dataGridView.AllowUserToAddRows = false;
            this.Controls.Add(dataGridView);

            // Close Button
            Button closeBtn = new Button();
            closeBtn.Text = "Close";
            closeBtn.Font = new Font("Arial", 10);
            closeBtn.Size = new Size(80, 35);
            closeBtn.Location = new Point(680, 440);
            closeBtn.BackColor = Color.LightGray;
            closeBtn.Click += CloseBtn_Click;
            this.Controls.Add(closeBtn);

            // Load all books initially
            LoadBooks();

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
                dataGridView.Columns["BorrowerId"].Visible = false;
            }
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void GenreComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void PerformSearch()
        {
            TextBox searchTextBox = (TextBox)this.Controls["txtSearch"];
            ComboBox genreComboBox = (ComboBox)this.Controls["cmbGenre"];

            string searchTerm = searchTextBox.Text.Trim();
            string selectedGenre = genreComboBox.SelectedItem?.ToString();

            var books = libraryManager.GetAllBooks();

            // Apply text search
            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = libraryManager.SearchBooks(searchTerm);
            }

            // Apply genre filter
            if (selectedGenre != "All Genres" && Enum.TryParse<Genre>(selectedGenre, out Genre genre))
            {
                books = books.Where(b => b.Genre == genre).ToList();
            }

            dataGridView.DataSource = books;
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

