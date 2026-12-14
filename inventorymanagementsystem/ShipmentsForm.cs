
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using System.Globalization;

namespace inventorymanagementsystem
{
    public partial class ShipmentsForm : Form
    {
        string connStr = @"Server=DESKTOP-USFABSL;Database=WarehouseManagementDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public ShipmentsForm()
        {
            InitializeComponent();

            this.Load += ShipmentsForm_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            dgvShipments.CellClick += dgvShipments_CellClick;
        }

        private void ShipmentsForm_Load(object sender, EventArgs e)
        {
            LoadShipments();
        }

        private void LoadShipments()
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("GetAllShipments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                dgvShipments.DataSource = null;
                dgvShipments.Columns.Clear();
                dgvShipments.AutoGenerateColumns = true;
                dgvShipments.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("AddShipment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Order_ID", int.Parse(txtOrderId.Text));
                cmd.Parameters.AddWithValue("@Tracking_Number", txtTrackingNo.Text);
                cmd.Parameters.AddWithValue("@Carrier", txtCarrier.Text);

                string[] date1 = txtShipmentDate.Text.Trim().Split('-');
                DateTime shipmentDate = new DateTime(
                    int.Parse(date1[2]),
                    int.Parse(date1[1]),
                    int.Parse(date1[0])
                );

                string[] date2 = txtEstDelivery.Text.Trim().Split('-');
                DateTime estimatedDelivery = new DateTime(
                    int.Parse(date2[2]),
                    int.Parse(date2[1]),
                    int.Parse(date2[0])
                );

                cmd.Parameters.Add("@Shipment_Date", SqlDbType.DateTime2).Value = shipmentDate;
                cmd.Parameters.Add("@Estimated_Delivery", SqlDbType.DateTime2).Value = estimatedDelivery;

                cmd.Parameters.AddWithValue("@Shipment_Status", txtStatus.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Shipment Added Successfully!");

            LoadShipments();
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UpdateShipment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Shipment_ID", int.Parse(txtShipmentId.Text));
                cmd.Parameters.AddWithValue("@Order_ID", int.Parse(txtOrderId.Text));
                cmd.Parameters.AddWithValue("@Tracking_Number", txtTrackingNo.Text);
                cmd.Parameters.AddWithValue("@Carrier", txtCarrier.Text);

                cmd.Parameters.AddWithValue("@Shipment_Date",
                    DateTime.ParseExact(txtShipmentDate.Text, "dd-MM-yyyy",
                    CultureInfo.InvariantCulture));

                cmd.Parameters.AddWithValue("@Estimated_Delivery",
                    DateTime.ParseExact(txtEstDelivery.Text, "dd-MM-yyyy",
                    CultureInfo.InvariantCulture));

                cmd.Parameters.AddWithValue("@Shipment_Status", txtStatus.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Shipment Updated Successfully!");
            LoadShipments();
            ClearFields();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DeleteShipment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Shipment_ID", int.Parse(txtShipmentId.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Shipment Deleted Successfully!");
            LoadShipments();
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void dgvShipments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow r = dgvShipments.Rows[e.RowIndex];

            txtShipmentId.Text = Convert.ToString(r.Cells["shipment_id"].Value);
            txtOrderId.Text = Convert.ToString(r.Cells["order_id"].Value);
            txtTrackingNo.Text = Convert.ToString(r.Cells["tracking_number"].Value);
            txtCarrier.Text = Convert.ToString(r.Cells["carrier"].Value);

            txtShipmentDate.Text = Convert.ToDateTime(
                r.Cells["shipment_date"].Value).ToString("dd-MM-yyyy");

            txtEstDelivery.Text = Convert.ToDateTime(
                r.Cells["estimated_delivery"].Value).ToString("dd-MM-yyyy");

            txtStatus.Text = Convert.ToString(r.Cells["shipment_status"].Value);
        }

        private void ClearFields()
        {
            txtShipmentId.Clear();
            txtOrderId.Clear();
            txtTrackingNo.Clear();
            txtCarrier.Clear();
            txtShipmentDate.Clear();
            txtEstDelivery.Clear();
            txtStatus.Clear();

            txtShipmentId.Focus();
        }
    }
}
