using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem
{
    public partial class RegisterForm : Form
    {
        private LibraryManager libraryManager;

        public RegisterForm()
        {
            InitializeComponent();
            libraryManager = new LibraryManager();
            libraryManager.LoadFromFile("books.txt", "members.txt");
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form properties
            this.Text = "Register - Library Management System";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Title Label
            Label titleLabel = new Label();
            titleLabel.Text = "New Member Registration";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.ForeColor = Color.DarkBlue;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(150, 20);
            this.Controls.Add(titleLabel);

            // Member ID Label
            Label memberIdLabel = new Label();
            memberIdLabel.Text = "Member ID:";
            memberIdLabel.Font = new Font("Arial", 10);
            memberIdLabel.AutoSize = true;
            memberIdLabel.Location = new Point(50, 60);
            this.Controls.Add(memberIdLabel);

            TextBox memberIdTextBox = new TextBox();
            memberIdTextBox.Name = "txtMemberId";
            memberIdTextBox.Size = new Size(200, 25);
            memberIdTextBox.Location = new Point(200, 58);
            this.Controls.Add(memberIdTextBox);

            // Name Label
            Label nameLabel = new Label();
            nameLabel.Text = "Name:";
            nameLabel.Font = new Font("Arial", 10);
            nameLabel.AutoSize = true;
            nameLabel.Location = new Point(50, 90);
            this.Controls.Add(nameLabel);

            TextBox nameTextBox = new TextBox();
            nameTextBox.Name = "txtName";
            nameTextBox.Size = new Size(200, 25);
            nameTextBox.Location = new Point(200, 88);
            this.Controls.Add(nameTextBox);

            // Email Label
            Label emailLabel = new Label();
            emailLabel.Text = "Email:";
            emailLabel.Font = new Font("Arial", 10);
            emailLabel.AutoSize = true;
            emailLabel.Location = new Point(50, 120);
            this.Controls.Add(emailLabel);

            TextBox emailTextBox = new TextBox();
            emailTextBox.Name = "txtEmail";
            emailTextBox.Size = new Size(200, 25);
            emailTextBox.Location = new Point(200, 118);
            this.Controls.Add(emailTextBox);

            // Phone Label
            Label phoneLabel = new Label();
            phoneLabel.Text = "Phone:";
            phoneLabel.Font = new Font("Arial", 10);
            phoneLabel.AutoSize = true;
            phoneLabel.Location = new Point(50, 150);
            this.Controls.Add(phoneLabel);

            TextBox phoneTextBox = new TextBox();
            phoneTextBox.Name = "txtPhone";
            phoneTextBox.Size = new Size(200, 25);
            phoneTextBox.Location = new Point(200, 148);
            this.Controls.Add(phoneTextBox);

            // Membership Type Label
            Label typeLabel = new Label();
            typeLabel.Text = "Membership Type:";
            typeLabel.Font = new Font("Arial", 10);
            typeLabel.AutoSize = true;
            typeLabel.Location = new Point(50, 180);
            this.Controls.Add(typeLabel);

            ComboBox typeComboBox = new ComboBox();
            typeComboBox.Name = "cmbType";
            typeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            typeComboBox.Size = new Size(200, 25);
            typeComboBox.Location = new Point(200, 178);
            typeComboBox.Items.AddRange(new string[] { "Student", "Adult", "Senior" });
            this.Controls.Add(typeComboBox);

            // Additional Info Label (for Student/Senior)
            Label additionalLabel = new Label();
            additionalLabel.Name = "lblAdditional";
            additionalLabel.Text = "Student ID:";
            additionalLabel.Font = new Font("Arial", 10);
            additionalLabel.AutoSize = true;
            additionalLabel.Location = new Point(50, 210);
            this.Controls.Add(additionalLabel);

            TextBox additionalTextBox = new TextBox();
            additionalTextBox.Name = "txtAdditional";
            additionalTextBox.Size = new Size(200, 25);
            additionalTextBox.Location = new Point(200, 208);
            this.Controls.Add(additionalTextBox);

            // Register Button
            Button registerBtn = new Button();
            registerBtn.Text = "Register";
            registerBtn.Font = new Font("Arial", 10, FontStyle.Bold);
            registerBtn.Size = new Size(100, 35);
            registerBtn.Location = new Point(150, 260);
            registerBtn.BackColor = Color.LightGreen;
            registerBtn.Click += RegisterBtn_Click;
            this.Controls.Add(registerBtn);

            // Cancel Button
            Button cancelBtn = new Button();
            cancelBtn.Text = "Cancel";
            cancelBtn.Font = new Font("Arial", 10);
            cancelBtn.Size = new Size(100, 35);
            cancelBtn.Location = new Point(270, 260);
            cancelBtn.BackColor = Color.LightGray;
            cancelBtn.Click += CancelBtn_Click;
            this.Controls.Add(cancelBtn);

            // Event handler for membership type change
            typeComboBox.SelectedIndexChanged += TypeComboBox_SelectedIndexChanged;

            this.ResumeLayout(false);
        }

        private void TypeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox typeComboBox = (ComboBox)this.Controls["cmbType"];
            Label additionalLabel = (Label)this.Controls["lblAdditional"];
            TextBox additionalTextBox = (TextBox)this.Controls["txtAdditional"];

            switch (typeComboBox.SelectedItem?.ToString())
            {
                case "Student":
                    additionalLabel.Text = "Student ID:";
                    additionalTextBox.Visible = true;
                    break;
                case "Adult":
                    additionalLabel.Text = "Occupation:";
                    additionalTextBox.Visible = true;
                    break;
                case "Senior":
                    additionalLabel.Text = "Date of Birth (yyyy-mm-dd):";
                    additionalTextBox.Visible = true;
                    break;
                default:
                    additionalTextBox.Visible = false;
                    break;
            }
        }

        private void RegisterBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TextBox memberIdTextBox = (TextBox)this.Controls["txtMemberId"];
                TextBox nameTextBox = (TextBox)this.Controls["txtName"];
                TextBox emailTextBox = (TextBox)this.Controls["txtEmail"];
                TextBox phoneTextBox = (TextBox)this.Controls["txtPhone"];
                ComboBox typeComboBox = (ComboBox)this.Controls["cmbType"];
                TextBox additionalTextBox = (TextBox)this.Controls["txtAdditional"];

                string memberId = memberIdTextBox.Text.Trim();
                string name = nameTextBox.Text.Trim();
                string email = emailTextBox.Text.Trim();
                string phone = phoneTextBox.Text.Trim();
                string type = typeComboBox.SelectedItem?.ToString();
                string additional = additionalTextBox.Text.Trim();

                // Validation
                if (string.IsNullOrEmpty(memberId) || string.IsNullOrEmpty(name) || 
                    string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) || 
                    string.IsNullOrEmpty(type))
                {
                    MessageBox.Show("Please fill in all required fields.", "Validation Error", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Member newMember = null;

                switch (type)
                {
                    case "Student":
                        if (string.IsNullOrEmpty(additional))
                        {
                            MessageBox.Show("Please enter Student ID.", "Validation Error", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        newMember = new StudentMember(memberId, name, email, phone, additional, "University");
                        break;
                    case "Adult":
                        newMember = new AdultMember(memberId, name, email, phone, additional);
                        break;
                    case "Senior":
                        if (string.IsNullOrEmpty(additional))
                        {
                            MessageBox.Show("Please enter Date of Birth.", "Validation Error", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        if (DateTime.TryParse(additional, out DateTime dob))
                        {
                            newMember = new SeniorMember(memberId, name, email, phone, dob);
                        }
                        else
                        {
                            MessageBox.Show("Please enter a valid date format (yyyy-mm-dd).", 
                                "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                        break;
                }

                libraryManager.AddMember(newMember);
                libraryManager.SaveToFile("books.txt", "members.txt");

                MessageBox.Show($"Registration successful! Welcome, {name}!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (InvalidMemberException ex)
            {
                MessageBox.Show(ex.Message, "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

