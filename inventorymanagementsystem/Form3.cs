using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventorymanagementsystem
{
    public partial class orderitemsscreen : Form
    {
        public orderitemsscreen()
        {
            InitializeComponent();
            LoadOrderItems();
        }
        private void LoadOrderItems()
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    string query = "SELECT * FROM dbo.order_items";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = null;
                    dataGridView1.Rows.Clear();
                    dataGridView1.Columns.Clear();

                    dataGridView1.AutoGenerateColumns = true;
                    dataGridView1.DataSource = dt;

                    MessageBox.Show("Rows Loaded: " + dt.Rows.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void buttonadd_Click(object sender, EventArgs e)
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                if (string.IsNullOrWhiteSpace(textBoxoid.Text) ||
                    string.IsNullOrWhiteSpace(textBoxpid.Text) ||
                    string.IsNullOrWhiteSpace(textBoxquantity.Text) ||
                    string.IsNullOrWhiteSpace(textBoxunitprice.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                int orderId = int.Parse(textBoxoid.Text);
                int productId = int.Parse(textBoxpid.Text);
                int quantity = int.Parse(textBoxquantity.Text);
                decimal unitPrice = decimal.Parse(textBoxunitprice.Text);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("AddOrderItem", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Order_ID", orderId);
                        cmd.Parameters.AddWithValue("@Product_ID", productId);
                        cmd.Parameters.AddWithValue("@Quantity", quantity);
                        cmd.Parameters.AddWithValue("@Unit_Price", unitPrice);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order Item Added Successfully!");

                LoadOrderItems();

                textBoxoitemid.Clear();
                textBoxoid.Clear();
                textBoxpid.Clear();
                textBoxquantity.Clear();
                textBoxunitprice.Clear();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttondelete_Click(object sender, EventArgs e)
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                if (string.IsNullOrWhiteSpace(textBoxoitemid.Text))
                {
                    MessageBox.Show("Enter Order Item ID first!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this Order Item?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        string query = "DELETE FROM Order_Items WHERE Order_Item_ID = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id",
                                Convert.ToInt32(textBoxoitemid.Text));

                            con.Open();

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Order Item Deleted Successfully!");

                                LoadOrderItems();

                                textBoxoitemid.Clear();
                                textBoxoid.Clear();
                                textBoxpid.Clear();
                                textBoxquantity.Clear();
                                textBoxunitprice.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Order Item ID not found!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void buttonupdate_Click(object sender, EventArgs e)
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                if (string.IsNullOrWhiteSpace(textBoxoitemid.Text) ||
                    string.IsNullOrWhiteSpace(textBoxoid.Text) ||
                    string.IsNullOrWhiteSpace(textBoxpid.Text) ||
                    string.IsNullOrWhiteSpace(textBoxquantity.Text) ||
                    string.IsNullOrWhiteSpace(textBoxunitprice.Text))
                {
                    MessageBox.Show("Please fill all fields!");
                    return;
                }

                int orderItemId = int.Parse(textBoxoitemid.Text);
                int orderId = int.Parse(textBoxoid.Text);
                int productId = int.Parse(textBoxpid.Text);
                int quantity = int.Parse(textBoxquantity.Text);
                decimal unitPrice = decimal.Parse(textBoxunitprice.Text);

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateOrderItem", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@order_item_id", orderItemId);
                        cmd.Parameters.AddWithValue("@order_id", orderId);
                        cmd.Parameters.AddWithValue("@product_id", productId);
                        cmd.Parameters.AddWithValue("@quantity", quantity);
                        cmd.Parameters.AddWithValue("@unit_price", unitPrice);

                        con.Open();

                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Order Item Updated Successfully!");
                            LoadOrderItems();

                            textBoxoitemid.Clear();
                            textBoxoid.Clear();
                            textBoxpid.Clear();
                            textBoxquantity.Clear();
                            textBoxunitprice.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Order Item ID not found!");
                        }
                    }
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void buttonclear_Click(object sender, EventArgs e)
        {
            textBoxoitemid.Clear();
            textBoxoid.Clear();
            textBoxpid.Clear();
            textBoxquantity.Clear();
            textBoxunitprice.Clear();

            textBoxoitemid.Focus();
        }
    }


}
