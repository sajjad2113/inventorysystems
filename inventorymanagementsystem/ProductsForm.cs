
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace inventorymanagementsystem
{
    public partial class ProductsForm : Form
    {
        string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public ProductsForm()
        {
            InitializeComponent();

            this.Load += ProductsForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvProducts.CellClick += dgvProducts_CellClick;
        }

        private void ProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("GetAllProducts", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                dgvProducts.DataSource = null;
                dgvProducts.Columns.Clear();
                dgvProducts.AutoGenerateColumns = true;
                dgvProducts.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("AddProduct", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Supplier_ID", int.Parse(txtSupplierId.Text));
                cmd.Parameters.AddWithValue("@Product_Name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@SKU", txtSKU.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Unit_Price", decimal.Parse(txtUnitPrice.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Product Added Successfully!");
            LoadProducts();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UpdateProduct", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Product_ID", int.Parse(txtProductId.Text));
                cmd.Parameters.AddWithValue("@Supplier_ID", int.Parse(txtSupplierId.Text));
                cmd.Parameters.AddWithValue("@Product_Name", txtProductName.Text);
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text);
                cmd.Parameters.AddWithValue("@SKU", txtSKU.Text);
                cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
                cmd.Parameters.AddWithValue("@Unit_Price", decimal.Parse(txtUnitPrice.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Product Updated Successfully!");
            LoadProducts();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DeleteProduct", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Product_ID", int.Parse(txtProductId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Product Deleted Successfully!");
            LoadProducts();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvProducts.Rows[e.RowIndex];

            txtProductId.Text = Convert.ToString(r.Cells["product_id"].Value);
            txtSupplierId.Text = Convert.ToString(r.Cells["supplier_id"].Value);
            txtProductName.Text = Convert.ToString(r.Cells["product_name"].Value);
            txtDescription.Text = Convert.ToString(r.Cells["description"].Value);
            txtSKU.Text = Convert.ToString(r.Cells["sku"].Value);
            txtCategory.Text = Convert.ToString(r.Cells["category"].Value);
            txtUnitPrice.Text = Convert.ToString(r.Cells["unit_price"].Value);
        }

        private void ClearFields()
        {
            txtProductId.Clear();
            txtSupplierId.Clear();
            txtProductName.Clear();
            txtDescription.Clear();
            txtSKU.Clear();
            txtCategory.Clear();
            txtUnitPrice.Clear();

            txtProductId.Focus();
        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
        }
    }
}
