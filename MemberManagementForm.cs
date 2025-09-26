using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class MemberManagementForm : Form
    {
        private LibraryManager libraryManager;
        private DataGridView dataGridView;

        public MemberManagementForm(LibraryManager manager)
        {
            libraryManager = manager;
            InitializeComponent();
            LoadMembers();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Member Management";
            this.Size = new Size(800, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Member Management";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(20, 20);
            this.Controls.Add(titleLabel);

            // DataGridView for members
            dataGridView = new DataGridView();
            dataGridView.Name = "dgvMembers";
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

            // Add Member Button
            Button addBtn = new Button();
            addBtn.Text = "Add Member";
            addBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            addBtn.Size = new Size(100, 30);
            addBtn.Location = new Point(20, 5);
            addBtn.BackColor = Color.LightGreen;
            addBtn.Click += AddBtn_Click;
            buttonPanel.Controls.Add(addBtn);

            // Refresh Button
            Button refreshBtn = new Button();
            refreshBtn.Text = "Refresh";
            refreshBtn.Font = new Font("Arial", 10);
            refreshBtn.Size = new Size(80, 30);
            refreshBtn.Location = new Point(140, 5);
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

        private void LoadMembers()
        {
            dataGridView.DataSource = null;
            dataGridView.Columns.Clear();

            var members = libraryManager.GetAllMembers();
            dataGridView.DataSource = members;

            // Configure columns
            if (dataGridView.Columns.Count > 0)
            {
                dataGridView.Columns["MemberId"].HeaderText = "Member ID";
                dataGridView.Columns["Name"].HeaderText = "Name";
                dataGridView.Columns["Email"].HeaderText = "Email";
                dataGridView.Columns["Phone"].HeaderText = "Phone";
                dataGridView.Columns["Type"].HeaderText = "Type";
                dataGridView.Columns["JoinDate"].HeaderText = "Join Date";
                dataGridView.Columns["BorrowedBooks"].Visible = false;
                dataGridView.Columns["MaxBooksAllowed"].Visible = false;
            }
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            if (registerForm.ShowDialog() == DialogResult.OK)
            {
                LoadMembers();
            }
        }

        private void RefreshBtn_Click(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

