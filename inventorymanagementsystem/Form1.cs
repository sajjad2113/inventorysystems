
using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System;

using System.Windows.Forms;
namespace inventorymanagementsystem
{
    public partial class dashboardscreen : Form
    {
        public dashboardscreen()
        {
            InitializeComponent();
        }

        private int GetCount(string tableName)
        {
            string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

            using SqlConnection con = new SqlConnection(connStr);
            using SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM " + tableName, con);

            con.Open();

            return (int)cmd.ExecuteScalar();
        }

        private void buttonDashboard_Click(object sender, EventArgs e)
        {

        }

        private void LoadDashboardCounts()
        {
            try
            {
                label2.Text = GetCount("Inventory").ToString();
                label5.Text = GetCount("Orders").ToString();
                label14.Text = GetCount("Products").ToString();
                label8.Text = GetCount("Suppliers").ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message);
            }
        }

        private void dashboardscreen_Load(object sender, EventArgs e)
        {
            LoadDashboardCounts();
        }

        private void buttonInventory_Click(object sender, EventArgs e)
        {
            inventoryscreen i1 = new inventoryscreen();
            i1.Show();
        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonordersitems_Click(object sender, EventArgs e)
        {
            orderitemsscreen o1 = new orderitemsscreen();
            o1.Show();
        }

        private void buttonOrders_Click(object sender, EventArgs e)
        {
            ordersscreen o2 = new ordersscreen();
            o2.Show();
        }

        private void buttonProducts_Click(object sender, EventArgs e)
        {
            ProductsForm p1 = new ProductsForm();
            p1.Show();
        }

        private void buttonshipments_Click(object sender, EventArgs e)
        {
            ShipmentsForm s1 = new ShipmentsForm();
            s1.Show();
        }

        private void buttonSuppliers_Click(object sender, EventArgs e)
        {
            SuppliersForm s2 = new SuppliersForm();
            s2.Show();
        }

        private void buttonUSERS_Click(object sender, EventArgs e)
        {
            usersform u1 = new usersform();
            u1.Show();
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
