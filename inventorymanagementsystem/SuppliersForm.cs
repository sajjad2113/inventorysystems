using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace inventorymanagementsystem
{
    public partial class SuppliersForm : Form
    {
        string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public SuppliersForm()
        {
            InitializeComponent();

            this.Load += SuppliersForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvSuppliers.CellClick += dgvSuppliers_CellClick;
        }

        private void SuppliersForm_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllSuppliers", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvSuppliers.DataSource = null;
                        dgvSuppliers.Columns.Clear();
                        dgvSuppliers.AutoGenerateColumns = true;
                        dgvSuppliers.DataSource = dt;
                        dgvSuppliers.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("AddSupplier", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Supplier_Name", txtSupplierName.Text);
                        cmd.Parameters.AddWithValue("@Contact_Person", txtContactPerson.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Supplier Added Successfully!");
                LoadSuppliers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateSupplier", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Supplier_ID", int.Parse(txtSupplierId.Text));
                        cmd.Parameters.AddWithValue("@Supplier_Name", txtSupplierName.Text);
                        cmd.Parameters.AddWithValue("@Contact_Person", txtContactPerson.Text);
                        cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Supplier Updated Successfully!");
                LoadSuppliers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("DeleteSupplier", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Supplier_ID", int.Parse(txtSupplierId.Text));

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Supplier Deleted Successfully!");
                LoadSuppliers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Error: " + ex.Message);
            }
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvSuppliers.Rows[e.RowIndex];

                txtSupplierId.Text = Convert.ToString(r.Cells["supplier_id"].Value);
                txtSupplierName.Text = Convert.ToString(r.Cells["supplier_name"].Value);
                txtContactPerson.Text = Convert.ToString(r.Cells["contact_person"].Value);
                txtPhone.Text = Convert.ToString(r.Cells["phone"].Value);
                txtEmail.Text = Convert.ToString(r.Cells["email"].Value);
                txtAddress.Text = Convert.ToString(r.Cells["address"].Value);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtSupplierId.Clear();
            txtSupplierName.Clear();
            txtContactPerson.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();

            txtSupplierName.Focus();
        }
    }
}