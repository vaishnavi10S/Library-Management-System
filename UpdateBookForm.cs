using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class UpdateBookForm : Form
    {
        private LibraryManager libraryManager;
        private Book bookToUpdate;

        public UpdateBookForm(LibraryManager manager, Book book)
        {
            libraryManager = manager;
            bookToUpdate = book;
            InitializeComponent();
            LoadBookData();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Update Book";
            this.Size = new Size(400, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Update Book Information";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(80, 20);
            this.Controls.Add(titleLabel);

            // ISBN Label (Read-only)
            Label isbnLabel = new Label();
            isbnLabel.Text = "ISBN:";
            isbnLabel.Font = new Font("Arial", 10);
            isbnLabel.AutoSize = true;
            isbnLabel.Location = new Point(30, 60);
            this.Controls.Add(isbnLabel);

            TextBox isbnTextBox = new TextBox();
            isbnTextBox.Name = "txtISBN";
            isbnTextBox.Size = new Size(200, 25);
            isbnTextBox.Location = new Point(120, 58);
            isbnTextBox.ReadOnly = true;
            isbnTextBox.BackColor = Color.LightGray;
            this.Controls.Add(isbnTextBox);

            // Title Label
            Label bookTitleLabel = new Label();
            bookTitleLabel.Text = "Title:";
            bookTitleLabel.Font = new Font("Arial", 10);
            bookTitleLabel.AutoSize = true;
            bookTitleLabel.Location = new Point(30, 90);
            this.Controls.Add(bookTitleLabel);

            TextBox titleTextBox = new TextBox();
            titleTextBox.Name = "txtTitle";
            titleTextBox.Size = new Size(200, 25);
            titleTextBox.Location = new Point(120, 88);
            this.Controls.Add(titleTextBox);

            // Author Label
            Label authorLabel = new Label();
            authorLabel.Text = "Author:";
            authorLabel.Font = new Font("Arial", 10);
            authorLabel.AutoSize = true;
            authorLabel.Location = new Point(30, 120);
            this.Controls.Add(authorLabel);

            TextBox authorTextBox = new TextBox();
            authorTextBox.Name = "txtAuthor";
            authorTextBox.Size = new Size(200, 25);
            authorTextBox.Location = new Point(120, 118);
            this.Controls.Add(authorTextBox);

            // Publication Year Label
            Label yearLabel = new Label();
            yearLabel.Text = "Publication Year:";
            yearLabel.Font = new Font("Arial", 10);
            yearLabel.AutoSize = true;
            yearLabel.Location = new Point(30, 150);
            this.Controls.Add(yearLabel);

            TextBox yearTextBox = new TextBox();
            yearTextBox.Name = "txtYear";
            yearTextBox.Size = new Size(200, 25);
            yearTextBox.Location = new Point(120, 148);
            this.Controls.Add(yearTextBox);

            // Genre Label
            Label genreLabel = new Label();
            genreLabel.Text = "Genre:";
            genreLabel.Font = new Font("Arial", 10);
            genreLabel.AutoSize = true;
            genreLabel.Location = new Point(30, 180);
            this.Controls.Add(genreLabel);

            ComboBox genreComboBox = new ComboBox();
            genreComboBox.Name = "cmbGenre";
            genreComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            genreComboBox.Size = new Size(200, 25);
            genreComboBox.Location = new Point(120, 178);
            genreComboBox.Items.AddRange(Enum.GetNames(typeof(Genre)));
            this.Controls.Add(genreComboBox);

            // Update Button
            Button updateBtn = new Button();
            updateBtn.Text = "Update Book";
            updateBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            updateBtn.Size = new Size(100, 35);
            updateBtn.Location = new Point(80, 230);
            updateBtn.BackColor = Color.LightGreen;
            updateBtn.Click += UpdateBtn_Click;
            this.Controls.Add(updateBtn);

            // Cancel Button
            Button cancelBtn = new Button();
            cancelBtn.Text = "Cancel";
            cancelBtn.Font = new Font("Arial", 10);
            cancelBtn.Size = new Size(100, 35);
            cancelBtn.Location = new Point(200, 230);
            cancelBtn.BackColor = Color.LightGray;
            cancelBtn.Click += CancelBtn_Click;
            this.Controls.Add(cancelBtn);

            this.ResumeLayout(false);
        }

        private void LoadBookData()
        {
            TextBox isbnTextBox = (TextBox)this.Controls["txtISBN"];
            TextBox titleTextBox = (TextBox)this.Controls["txtTitle"];
            TextBox authorTextBox = (TextBox)this.Controls["txtAuthor"];
            TextBox yearTextBox = (TextBox)this.Controls["txtYear"];
            ComboBox genreComboBox = (ComboBox)this.Controls["cmbGenre"];

            isbnTextBox.Text = bookToUpdate.ISBN;
            titleTextBox.Text = bookToUpdate.Title;
            authorTextBox.Text = bookToUpdate.Author;
            yearTextBox.Text = bookToUpdate.PublicationYear.ToString();
            genreComboBox.SelectedItem = bookToUpdate.Genre.ToString();
        }

        private void UpdateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox titleTextBox = (TextBox)this.Controls["txtTitle"];
                TextBox authorTextBox = (TextBox)this.Controls["txtAuthor"];
                TextBox yearTextBox = (TextBox)this.Controls["txtYear"];
                ComboBox genreComboBox = (ComboBox)this.Controls["cmbGenre"];

                string title = titleTextBox.Text.Trim();
                string author = authorTextBox.Text.Trim();
                string yearText = yearTextBox.Text.Trim();
                string genreText = genreComboBox.SelectedItem?.ToString();

                // Validation
                if (string.IsNullOrEmpty(title) || string.IsNullOrEmpty(author) || 
                    string.IsNullOrEmpty(yearText) || string.IsNullOrEmpty(genreText))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(yearText, out int year) || year < 1000 || year > DateTime.Now.Year)
                {
                    MessageBox.Show("Please enter a valid publication year.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!Enum.TryParse<Genre>(genreText, out Genre genre))
                {
                    MessageBox.Show("Please select a valid genre.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Book updatedBook = new Book(bookToUpdate.ISBN, title, author, year, genre);
                libraryManager.UpdateBook(bookToUpdate.ISBN, updatedBook);
                libraryManager.SaveToFile("books.txt", "members.txt");

                MessageBox.Show("Book updated successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Update Book Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

