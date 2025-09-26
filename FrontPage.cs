using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class FrontPage : Form
    {
        public FrontPage()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Library Management System - Welcome";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "Welcome to Library Management System";
            titleLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(150, 100);
            this.Controls.Add(titleLabel);

            // Subtitle Label
            Label subtitleLabel = new Label();
            subtitleLabel.Text = "Manage your library catalog and members efficiently";
            subtitleLabel.Font = new Font("Arial", 14);
            subtitleLabel.ForeColor = Color.DarkSlateGray;
            subtitleLabel.AutoSize = true;
            subtitleLabel.Location = new Point(200, 150);
            this.Controls.Add(subtitleLabel);

            // Login Button
            Button loginBtn = new Button();
            loginBtn.Text = "Login";
            loginBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            loginBtn.Size = new Size(150, 50);
            loginBtn.Location = new Point(200, 250);
            loginBtn.BackColor = Color.LightGreen;
            loginBtn.Click += LoginBtn_Click;
            this.Controls.Add(loginBtn);

            // Register Button
            Button registerBtn = new Button();
            registerBtn.Text = "Register";
            registerBtn.Font = new Font("Arial", 12, FontStyle.Bold);
            registerBtn.Size = new Size(150, 50);
            registerBtn.Location = new Point(400, 250);
            registerBtn.BackColor = Color.LightCoral;
            registerBtn.Click += RegisterBtn_Click;
            this.Controls.Add(registerBtn);

            // Exit Button
            Button exitBtn = new Button();
            exitBtn.Text = "Exit";
            exitBtn.Font = new Font("Arial", 12);
            exitBtn.Size = new Size(100, 40);
            exitBtn.Location = new Point(350, 350);
            exitBtn.BackColor = Color.LightGray;
            exitBtn.Click += ExitBtn_Click;
            this.Controls.Add(exitBtn);

            this.ResumeLayout(false);
        }

        private void LoginBtn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            this.Hide();
            loginForm.ShowDialog();
            this.Show();
        }

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            this.Hide();
            registerForm.ShowDialog();
            this.Show();
        }

        private void ExitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}

