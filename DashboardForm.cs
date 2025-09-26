using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class DashboardForm : Form
    {
        private LibraryManager libraryManager;
        private Member currentMember;

        public DashboardForm(LibraryManager manager, Member member)
        {
            libraryManager = manager;
            currentMember = member;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = $"Dashboard - Welcome {currentMember.Name}";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Welcome Label
            Label welcomeLabel = new Label();
            welcomeLabel.Text = $"Welcome, {currentMember.Name}!";
            welcomeLabel.Font = new Font("Arial", 18, FontStyle.Bold);
            welcomeLabel.ForeColor = Color.DarkBlue;
            welcomeLabel.AutoSize = true;
            welcomeLabel.Location = new Point(50, 30);
            this.Controls.Add(welcomeLabel);

            // Member Info Label
            Label infoLabel = new Label();
            infoLabel.Text = $"Member ID: {currentMember.MemberId} | Type: {currentMember.Type} | Books Borrowed: {currentMember.BorrowedBooks.Count}/{currentMember.GetMaxBooks()}";
            infoLabel.Font = new Font("Arial", 10);
            infoLabel.ForeColor = Color.DarkSlateGray;
            infoLabel.AutoSize = true;
            infoLabel.Location = new Point(50, 60);
            this.Controls.Add(infoLabel);

            // Menu Strip
            MenuStrip menuStrip = new MenuStrip();
            menuStrip.BackColor = Color.LightGray;

            // Books Menu
            ToolStripMenuItem booksMenu = new ToolStripMenuItem("Books");
            ToolStripMenuItem viewBooksItem = new ToolStripMenuItem("View All Books");
            ToolStripMenuItem searchBooksItem = new ToolStripMenuItem("Search Books");
            ToolStripMenuItem addBookItem = new ToolStripMenuItem("Add Book");
            ToolStripMenuItem borrowBookItem = new ToolStripMenuItem("Borrow Book");
            ToolStripMenuItem returnBookItem = new ToolStripMenuItem("Return Book");

            viewBooksItem.Click += ViewBooksItem_Click;
            searchBooksItem.Click += SearchBooksItem_Click;
            addBookItem.Click += AddBookItem_Click;
            borrowBookItem.Click += BorrowBookItem_Click;
            returnBookItem.Click += ReturnBookItem_Click;

            booksMenu.DropDownItems.Add(viewBooksItem);
            booksMenu.DropDownItems.Add(searchBooksItem);
            booksMenu.DropDownItems.Add(new ToolStripSeparator());
            booksMenu.DropDownItems.Add(addBookItem);
            booksMenu.DropDownItems.Add(borrowBookItem);
            booksMenu.DropDownItems.Add(returnBookItem);

            // Members Menu
            ToolStripMenuItem membersMenu = new ToolStripMenuItem("Members");
            ToolStripMenuItem viewMembersItem = new ToolStripMenuItem("View All Members");
            ToolStripMenuItem addMemberItem = new ToolStripMenuItem("Add Member");

            viewMembersItem.Click += ViewMembersItem_Click;
            addMemberItem.Click += AddMemberItem_Click;

            membersMenu.DropDownItems.Add(viewMembersItem);
            membersMenu.DropDownItems.Add(addMemberItem);

            // Reports Menu
            ToolStripMenuItem reportsMenu = new ToolStripMenuItem("Reports");
            ToolStripMenuItem borrowedBooksItem = new ToolStripMenuItem("Borrowed Books");
            ToolStripMenuItem overdueBooksItem = new ToolStripMenuItem("Overdue Books");

            borrowedBooksItem.Click += BorrowedBooksItem_Click;
            overdueBooksItem.Click += OverdueBooksItem_Click;

            reportsMenu.DropDownItems.Add(borrowedBooksItem);
            reportsMenu.DropDownItems.Add(overdueBooksItem);

            // Exit Menu
            ToolStripMenuItem exitMenu = new ToolStripMenuItem("Exit");
            exitMenu.Click += ExitMenu_Click;

            menuStrip.Items.Add(booksMenu);
            menuStrip.Items.Add(membersMenu);
            menuStrip.Items.Add(reportsMenu);
            menuStrip.Items.Add(exitMenu);

            this.Controls.Add(menuStrip);

            // Main Panel for content
            Panel mainPanel = new Panel();
            mainPanel.Name = "mainPanel";
            mainPanel.Location = new Point(50, 100);
            mainPanel.Size = new Size(700, 450);
            mainPanel.BackColor = Color.White;
            mainPanel.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(mainPanel);

            // Show welcome message
            ShowWelcomeMessage();

            this.ResumeLayout(false);
        }

        private void ShowWelcomeMessage()
        {
            Panel mainPanel = (Panel)this.Controls["mainPanel"];
            mainPanel.Controls.Clear();

            Label welcomeMsg = new Label();
            welcomeMsg.Text = "Welcome to the Library Management System!\n\n" +
                             "Use the menu above to:\n" +
                             "• View and search books\n" +
                             "• Borrow and return books\n" +
                             "• Manage members\n" +
                             "• View reports";
            welcomeMsg.Font = new Font("Arial", 12);
            welcomeMsg.AutoSize = true;
            welcomeMsg.Location = new Point(50, 50);
            mainPanel.Controls.Add(welcomeMsg);
        }

        private void ViewBooksItem_Click(object sender, EventArgs e)
        {
            BookManagementForm bookForm = new BookManagementForm(libraryManager);
            bookForm.ShowDialog();
        }

        private void SearchBooksItem_Click(object sender, EventArgs e)
        {
            SearchBooksForm searchForm = new SearchBooksForm(libraryManager);
            searchForm.ShowDialog();
        }

        private void AddBookItem_Click(object sender, EventArgs e)
        {
            AddBookForm addBookForm = new AddBookForm(libraryManager);
            addBookForm.ShowDialog();
        }

        private void BorrowBookItem_Click(object sender, EventArgs e)
        {
            BorrowBookForm borrowForm = new BorrowBookForm(libraryManager, currentMember);
            borrowForm.ShowDialog();
        }

        private void ReturnBookItem_Click(object sender, EventArgs e)
        {
            ReturnBookForm returnForm = new ReturnBookForm(libraryManager, currentMember);
            returnForm.ShowDialog();
        }

        private void ViewMembersItem_Click(object sender, EventArgs e)
        {
            MemberManagementForm memberForm = new MemberManagementForm(libraryManager);
            memberForm.ShowDialog();
        }

        private void AddMemberItem_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void BorrowedBooksItem_Click(object sender, EventArgs e)
        {
            BorrowedBooksForm borrowedForm = new BorrowedBooksForm(libraryManager);
            borrowedForm.ShowDialog();
        }

        private void OverdueBooksItem_Click(object sender, EventArgs e)
        {
            OverdueBooksForm overdueForm = new OverdueBooksForm(libraryManager);
            overdueForm.ShowDialog();
        }

        private void ExitMenu_Click(object sender, EventArgs e)
        {
            libraryManager.SaveToFile("books.txt", "members.txt");
            Application.Exit();
        }
    }
}

