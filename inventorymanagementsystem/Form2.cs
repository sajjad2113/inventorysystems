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
using System.Globalization;

namespace inventorymanagementsystem
{
    public partial class inventoryscreen : Form
    {
        public inventoryscreen()
        {
            InitializeComponent();
            LoadInventory();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LoadInventory()
        {

            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("GetAllInventory", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();

                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        MessageBox.Show("Rows Loaded: " + dt.Rows.Count);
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
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            try
            {
                DateTime lastUpdated;

                if (!DateTime.TryParseExact(
                    textBoxlastup.Text.Trim(),
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out lastUpdated))
                {
                    MessageBox.Show("Enter date like: 25-11-2026");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("AddInventory", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Product_ID", Convert.ToInt32(textBoxpid.Text));
                        cmd.Parameters.AddWithValue("@Location_ID", Convert.ToInt32(textBoxlocid.Text));
                        cmd.Parameters.AddWithValue("@Quantity_On_Hand", Convert.ToInt32(textBoxqohand.Text));
                        cmd.Parameters.AddWithValue("@Last_Updated", lastUpdated);

                        con.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Inventory Added Successfully!");

                        LoadInventory();

                        textBoxinventoryid.Clear();
                        textBoxpid.Clear();
                        textBoxlocid.Clear();
                        textBoxqohand.Clear();
                        textBoxlastup.Clear();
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
                DateTime lastUpdated;

                if (!DateTime.TryParseExact(
                    textBoxlastup.Text.Trim(),
                    "dd-MM-yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out lastUpdated))
                {
                    MessageBox.Show("Enter date like: 25-11-2026");
                    return;
                }

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    using (SqlCommand cmd = new SqlCommand("UpdateInventory", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Inventory_ID", Convert.ToInt32(textBoxinventoryid.Text));
                        cmd.Parameters.AddWithValue("@Product_ID", Convert.ToInt32(textBoxpid.Text));
                        cmd.Parameters.AddWithValue("@Location_ID", Convert.ToInt32(textBoxlocid.Text));
                        cmd.Parameters.AddWithValue("@Quantity_On_Hand", Convert.ToInt32(textBoxqohand.Text));
                        cmd.Parameters.AddWithValue("@Last_Updated", lastUpdated);

                        con.Open();

                        int rows = cmd.ExecuteNonQuery();

                        if (rows > 0)
                        {
                            MessageBox.Show("Inventory Updated Successfully!");

                            LoadInventory();

                            textBoxinventoryid.Clear();
                            textBoxpid.Clear();
                            textBoxlocid.Clear();
                            textBoxqohand.Clear();
                            textBoxlastup.Clear();
                        }
                        else
                        {
                            MessageBox.Show("Inventory ID not found!");
                        }
                    }
                }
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
                if (string.IsNullOrWhiteSpace(textBoxinventoryid.Text))
                {
                    MessageBox.Show("Enter Inventory ID first!");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this inventory record?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        using (SqlCommand cmd = new SqlCommand("DeleteInventory", con))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.AddWithValue(
                                "@Inventory_ID",
                                Convert.ToInt32(textBoxinventoryid.Text)
                            );

                            con.Open();

                            int rows = cmd.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("Inventory Deleted Successfully!");

                                LoadInventory();

                                textBoxinventoryid.Clear();
                                textBoxpid.Clear();
                                textBoxlocid.Clear();
                                textBoxqohand.Clear();
                                textBoxlastup.Clear();
                            }
                            else
                            {
                                MessageBox.Show("Inventory ID not found!");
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
            textBoxinventoryid.Clear();
            textBoxpid.Clear();
            textBoxlocid.Clear();
            textBoxqohand.Clear();
            textBoxlastup.Clear();

            textBoxinventoryid.Focus();
        }
    }
    }
