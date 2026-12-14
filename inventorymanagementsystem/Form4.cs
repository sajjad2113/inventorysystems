using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace inventorymanagementsystem
{
    public partial class ordersscreen : Form
    {
        public ordersscreen()
        {
            InitializeComponent();
            LoadOrders();
        }
        private void LoadOrders()
        {

            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllOrders", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dataGridView1.DataSource = null;
                        dataGridView1.Columns.Clear();

                        dataGridView1.AutoGenerateColumns = true;
                        dataGridView1.DataSource = dt;

                        dataGridView1.Refresh();
                        dataGridView1.Visible = true;

                        MessageBox.Show(
                            "Rows: " + dt.Rows.Count +
                            "\nColumns: " + dt.Columns.Count
                        );
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void buttonadd_Click(object sender, EventArgs e)
        {
            String connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                DateTime orderDate;

                if (!DateTime.TryParseExact(
                    textBoxodate.Text.Trim(),
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out orderDate))
                {
                    MessageBox.Show("Enter date like: 25-11-2026");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("AddOrder", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@created_by_user_id", Convert.ToInt32(textBoxuserid.Text));
                        cmd.Parameters.AddWithValue("@order_date", orderDate);
                        cmd.Parameters.AddWithValue("@order_type", textBoxotype.Text);
                        cmd.Parameters.AddWithValue("@status", textBoxstatus.Text);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Order Added Successfully!");

                        LoadOrders();

                        textBoxoid.Clear();
                        textBoxuserid.Clear();
                        textBoxodate.Clear();
                        textBoxotype.Clear();
                        textBoxstatus.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void buttonUPDATE_Click(object sender, EventArgs e)
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                if (string.IsNullOrWhiteSpace(textBoxoid.Text))
                {
                    MessageBox.Show("Enter Order ID first!");
                    return;
                }

                DateTime orderDate;

                if (!DateTime.TryParseExact(
                    textBoxodate.Text.Trim(),
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out orderDate))
                {
                    MessageBox.Show("Enter date like: 25-11-2026");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateOrder", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@order_id", Convert.ToInt32(textBoxoid.Text));
                        cmd.Parameters.AddWithValue("@created_by_user_id", Convert.ToInt32(textBoxuserid.Text));
                        cmd.Parameters.AddWithValue("@order_date", orderDate);
                        cmd.Parameters.AddWithValue("@order_type", textBoxotype.Text);
                        cmd.Parameters.AddWithValue("@status", textBoxstatus.Text);

                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Order Updated Successfully!");

                            LoadOrders();

                            textBoxoid.Clear();
                            textBoxuserid.Clear();
                            textBoxodate.Clear();
                            textBoxotype.Clear();
                            textBoxstatus.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Order ID not found!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void buttonDELETE_Click(object sender, EventArgs e)
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                if (string.IsNullOrWhiteSpace(textBoxoid.Text))
                {
                    MessageBox.Show("Enter Order ID first!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this Order?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        using (SqlCommand cmd = new SqlCommand("DeleteOrder", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue(
                                "@order_id",
                                Convert.ToInt32(textBoxoid.Text)
                            );

                            con.Open();

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Order Deleted Successfully!");

                                LoadOrders();

                                textBoxoid.Clear();
                                textBoxuserid.Clear();
                                textBoxodate.Clear();
                                textBoxotype.Clear();
                                textBoxstatus.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Order ID not found!");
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
        private void buttonCLEAR_Click(object sender, EventArgs e)
        {
            textBoxoid.Clear();
            textBoxuserid.Clear();
            textBoxodate.Clear();
            textBoxotype.Clear();
            textBoxstatus.Clear();

            textBoxoid.Focus();
        }
    }

}
