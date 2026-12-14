
using System;
using System.Data;
using System.Security.Cryptography;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace inventorymanagementsystem
{
    public partial class usersform : Form
    {
        private readonly string connectionString =
            @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public usersform()
        {
            InitializeComponent();

            // Button events
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            // Grid event
            dgvUsers.CellClick += dgvUsers_CellClick;

            // Load users when form opens
            this.Load += usersform_Load;
        }

        private void usersform_Load(object sender, EventArgs e)
        {
            LoadUsers();
            cmbRole.SelectedIndex = -1;
        }

        // Load users from database
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllUsers", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dgvUsers.DataSource = dt;

                            if (dgvUsers.Columns.Contains("password_hash"))
                                dgvUsers.Columns["password_hash"].Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        // Hash password before saving
        private string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            return "PBKDF2$100000$" +
                   Convert.ToBase64String(salt) + "$" +
                   Convert.ToBase64String(hash);
        }

        // Add user
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text == "" ||
                txtFullName.Text.Trim() == "" ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                string passwordHash = HashPassword(txtPassword.Text);

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("AddUser", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@password_hash", passwordHash);
                        cmd.Parameters.AddWithValue("@full_name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User added successfully!");
                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

        // Update user
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtUserId.Text == "")
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            if (txtUsername.Text.Trim() == "" ||
                txtFullName.Text.Trim() == "" ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            try
            {
                int userId = Convert.ToInt32(txtUserId.Text);
                string passwordHash;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();

                    // Keep old password if password field is empty
                    if (txtPassword.Text == "")
                    {
                        using (SqlCommand getCmd = new SqlCommand(
                            "SELECT password_hash FROM Users WHERE user_id = @user_id", con))
                        {
                            getCmd.Parameters.AddWithValue("@user_id", userId);
                            object result = getCmd.ExecuteScalar();

                            if (result == null)
                            {
                                MessageBox.Show("User not found.");
                                return;
                            }

                            passwordHash = result.ToString();
                        }
                    }
                    else
                    {
                        passwordHash = HashPassword(txtPassword.Text);
                    }

                    using (SqlCommand cmd = new SqlCommand("UpdateUser", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@user_id", userId);
                        cmd.Parameters.AddWithValue("@username", txtUsername.Text.Trim());
                        cmd.Parameters.AddWithValue("@password_hash", passwordHash);
                        cmd.Parameters.AddWithValue("@full_name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User updated successfully!");
                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user: " + ex.Message);
            }
        }

        // Delete user
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtUserId.Text == "")
            {
                MessageBox.Show("Please select a user first.");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Are you sure you want to delete this user?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (answer != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("DeleteUser", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue(
                            "@user_id", Convert.ToInt32(txtUserId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("User deleted successfully!");
                LoadUsers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting user: " + ex.Message);
            }
        }

        // Select user from DataGridView
        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            txtUserId.Text = row.Cells["user_id"].Value?.ToString();
            txtUsername.Text = row.Cells["username"].Value?.ToString();
            txtFullName.Text = row.Cells["full_name"].Value?.ToString();
            cmbRole.Text = row.Cells["role"].Value?.ToString();

            // Password is not loaded into the textbox
            txtPassword.Clear();
        }

        // Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtUserId.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cmbRole.SelectedIndex = -1;
            dgvUsers.ClearSelection();
        }
    }
}
