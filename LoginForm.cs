using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class LoginForm : Form
    {
        private LibraryManager libraryManager;

        public LoginForm()
        {
            InitializeComponent();
            libraryManager = new LibraryManager();
            libraryManager.LoadFromFile("books.txt", "members.txt");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Login - Library Management System";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Member Login";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(150, 30);
            this.Controls.Add(titleLabel);

            // Member ID Label
            Label memberIdLabel = new Label();
            memberIdLabel.Text = "Member ID:";
            memberIdLabel.Font = new Font("Arial", 10);
            memberIdLabel.AutoSize = true;
            memberIdLabel.Location = new Point(50, 80);
            this.Controls.Add(memberIdLabel);

            // Member ID TextBox
            TextBox memberIdTextBox = new TextBox();
            memberIdTextBox.Name = "txtMemberId";
            memberIdTextBox.Size = new Size(200, 25);
            memberIdTextBox.Location = new Point(150, 78);
            this.Controls.Add(memberIdTextBox);

            // Name Label
            Label nameLabel = new Label();
            nameLabel.Text = "Name:";
            nameLabel.Font = new Font("Arial", 10);
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(50, 120);
            this.Controls.Add(nameLabel);

            // Name TextBox
            TextBox nameTextBox = new TextBox();
            nameTextBox.Name = "txtName";
            nameTextBox.Size = new Size(200, 25);
            nameTextBox.Location = new Point(150, 118);
            this.Controls.Add(nameTextBox);

            // Login Button
            Button loginBtn = new Button();
            loginBtn.Text = "Login";
            loginBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            loginBtn.Size = new Size(100, 35);
            loginBtn.Location = new Point(100, 170);
            loginBtn.BackColor = Color.LightGreen;
            loginBtn.Click += LoginBtn_Click;
            this.Controls.Add(loginBtn);

            // Cancel Button
            Button cancelBtn = new Button();
            cancelBtn.Text = "Cancel";
            cancelBtn.Font = new Font("Arial", 10);
            cancelBtn.Size = new Size(100, 35);
            cancelBtn.Location = new Point(220, 170);
            cancelBtn.BackColor = Color.LightGray;
            cancelBtn.Click += CancelBtn_Click;
            this.Controls.Add(cancelBtn);

            this.ResumeLayout(false);
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox memberIdTextBox = (TextBox)this.Controls["txtMemberId"];
                TextBox nameTextBox = (TextBox)this.Controls["txtName"];

                string memberId = memberIdTextBox.Text.Trim();
                string name = nameTextBox.Text.Trim();

                if (string.IsNullOrEmpty(memberId) || string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Please enter both Member ID and Name.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if member exists
                var member = libraryManager.GetMember(memberId);
                if (member.Name.ToLower() == name.ToLower())
                {
                    MessageBox.Show($"Welcome back, {member.Name}!", "Login Successful", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Open Dashboard
                    DashboardForm dashboard = new DashboardForm(libraryManager, member);
                    this.Hide();
                    dashboard.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid credentials. Please check your Member ID and Name.", 
                        "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (InvalidMemberException ex)
            {
                MessageBox.Show(ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

