namespace inventorymanagementsystem
{
    partial class ShipmentsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.lblShipmentId = new System.Windows.Forms.Label();
            this.txtShipmentId = new System.Windows.Forms.TextBox();
            this.lblOrderId = new System.Windows.Forms.Label();
            this.txtOrderId = new System.Windows.Forms.TextBox();
            this.lblTrackingNo = new System.Windows.Forms.Label();
            this.txtTrackingNo = new System.Windows.Forms.TextBox();
            this.lblCarrier = new System.Windows.Forms.Label();
            this.txtCarrier = new System.Windows.Forms.TextBox();
            this.lblShipmentDate = new System.Windows.Forms.Label();
            this.txtShipmentDate = new System.Windows.Forms.TextBox();
            this.lblEstDelivery = new System.Windows.Forms.Label();
            this.txtEstDelivery = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dgvShipments = new System.Windows.Forms.DataGridView();
            this.colShipmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrderId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrackingNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCarrier = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShipmentDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstDelivery = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShipments)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F);
            this.lblTitle.Location = new System.Drawing.Point(12, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(177, 45);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Shipments";
            // 
            // pnlForm
            // 
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblShipmentId);
            this.pnlForm.Controls.Add(this.txtShipmentId);
            this.pnlForm.Controls.Add(this.lblOrderId);
            this.pnlForm.Controls.Add(this.txtOrderId);
            this.pnlForm.Controls.Add(this.lblTrackingNo);
            this.pnlForm.Controls.Add(this.txtTrackingNo);
            this.pnlForm.Controls.Add(this.lblCarrier);
            this.pnlForm.Controls.Add(this.txtCarrier);
            this.pnlForm.Controls.Add(this.lblShipmentDate);
            this.pnlForm.Controls.Add(this.txtShipmentDate);
            this.pnlForm.Controls.Add(this.lblEstDelivery);
            this.pnlForm.Controls.Add(this.txtEstDelivery);
            this.pnlForm.Controls.Add(this.lblStatus);
            this.pnlForm.Controls.Add(this.txtStatus);
            this.pnlForm.Controls.Add(this.btnAdd);
            this.pnlForm.Controls.Add(this.btnUpdate);
            this.pnlForm.Controls.Add(this.btnDelete);
            this.pnlForm.Controls.Add(this.btnClear);
            this.pnlForm.Location = new System.Drawing.Point(15, 80);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(970, 252);
            this.pnlForm.TabIndex = 1;
            // 
            // lblShipmentId
            // 
            this.lblShipmentId.AutoSize = true;
            this.lblShipmentId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblShipmentId.Location = new System.Drawing.Point(20, 25);
            this.lblShipmentId.Name = "lblShipmentId";
            this.lblShipmentId.Text = "Shipment ID:";
            // 
            // txtShipmentId
            // 
            this.txtShipmentId.Location = new System.Drawing.Point(175, 20);
            this.txtShipmentId.Name = "txtShipmentId";
            this.txtShipmentId.Size = new System.Drawing.Size(290, 27);
            this.txtShipmentId.TabIndex = 0;
            // 
            // lblOrderId
            // 
            this.lblOrderId.AutoSize = true;
            this.lblOrderId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblOrderId.Location = new System.Drawing.Point(20, 69);
            this.lblOrderId.Name = "lblOrderId";
            this.lblOrderId.Text = "Order ID:";
            // 
            // txtOrderId
            // 
            this.txtOrderId.Location = new System.Drawing.Point(175, 64);
            this.txtOrderId.Name = "txtOrderId";
            this.txtOrderId.Size = new System.Drawing.Size(290, 27);
            this.txtOrderId.TabIndex = 1;
            // 
            // lblTrackingNo
            // 
            this.lblTrackingNo.AutoSize = true;
            this.lblTrackingNo.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTrackingNo.Location = new System.Drawing.Point(20, 113);
            this.lblTrackingNo.Name = "lblTrackingNo";
            this.lblTrackingNo.Text = "Tracking No:";
            // 
            // txtTrackingNo
            // 
            this.txtTrackingNo.Location = new System.Drawing.Point(175, 108);
            this.txtTrackingNo.Name = "txtTrackingNo";
            this.txtTrackingNo.Size = new System.Drawing.Size(290, 27);
            this.txtTrackingNo.TabIndex = 2;
            // 
            // lblCarrier
            // 
            this.lblCarrier.AutoSize = true;
            this.lblCarrier.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblCarrier.Location = new System.Drawing.Point(20, 157);
            this.lblCarrier.Name = "lblCarrier";
            this.lblCarrier.Text = "Carrier:";
            // 
            // txtCarrier
            // 
            this.txtCarrier.Location = new System.Drawing.Point(175, 152);
            this.txtCarrier.Name = "txtCarrier";
            this.txtCarrier.Size = new System.Drawing.Size(290, 27);
            this.txtCarrier.TabIndex = 3;
            // 
            // lblShipmentDate
            // 
            this.lblShipmentDate.AutoSize = true;
            this.lblShipmentDate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblShipmentDate.Location = new System.Drawing.Point(510, 25);
            this.lblShipmentDate.Name = "lblShipmentDate";
            this.lblShipmentDate.Text = "Shipment Date:";
            // 
            // txtShipmentDate
            // 
            this.txtShipmentDate.Location = new System.Drawing.Point(662, 20);
            this.txtShipmentDate.Name = "txtShipmentDate";
            this.txtShipmentDate.Size = new System.Drawing.Size(290, 27);
            this.txtShipmentDate.TabIndex = 4;
            // 
            // lblEstDelivery
            // 
            this.lblEstDelivery.AutoSize = true;
            this.lblEstDelivery.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblEstDelivery.Location = new System.Drawing.Point(510, 69);
            this.lblEstDelivery.Name = "lblEstDelivery";
            this.lblEstDelivery.Text = "Est. Delivery:";
            // 
            // txtEstDelivery
            // 
            this.txtEstDelivery.Location = new System.Drawing.Point(662, 64);
            this.txtEstDelivery.Name = "txtEstDelivery";
            this.txtEstDelivery.Size = new System.Drawing.Size(290, 27);
            this.txtEstDelivery.TabIndex = 5;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(510, 113);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Status:";
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(662, 108);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.Size = new System.Drawing.Size(290, 27);
            this.txtStatus.TabIndex = 6;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Gainsboro;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAdd.Location = new System.Drawing.Point(20, 196);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(130, 38);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.Gainsboro;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.Location = new System.Drawing.Point(164, 196);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(130, 38);
            this.btnUpdate.TabIndex = 8;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.Gainsboro;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnDelete.Location = new System.Drawing.Point(308, 196);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(130, 38);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gainsboro;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(452, 196);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(130, 38);
            this.btnClear.TabIndex = 10;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvShipments
            // 
            this.dgvShipments.AllowUserToAddRows = false;
            this.dgvShipments.AllowUserToDeleteRows = false;
            this.dgvShipments.AllowUserToResizeRows = false;
            this.dgvShipments.BackgroundColor = System.Drawing.Color.White;
            this.dgvShipments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShipments.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colShipmentId,
            this.colOrderId,
            this.colTrackingNo,
            this.colCarrier,
            this.colShipmentDate,
            this.colEstDelivery,
            this.colStatus});
            this.dgvShipments.Location = new System.Drawing.Point(15, 345);
            this.dgvShipments.MultiSelect = false;
            this.dgvShipments.Name = "dgvShipments";
            this.dgvShipments.ReadOnly = true;
            this.dgvShipments.RowHeadersVisible = false;
            this.dgvShipments.RowTemplate.Height = 29;
            this.dgvShipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShipments.Size = new System.Drawing.Size(970, 300);
            this.dgvShipments.TabIndex = 11;
            // 
            // colShipmentId
            // 
            this.colShipmentId.HeaderText = "ID";
            this.colShipmentId.Name = "colShipmentId";
            this.colShipmentId.ReadOnly = true;
            this.colShipmentId.Width = 87;
            // 
            // colOrderId
            // 
            this.colOrderId.HeaderText = "Order ID";
            this.colOrderId.Name = "colOrderId";
            this.colOrderId.ReadOnly = true;
            this.colOrderId.Width = 100;
            // 
            // colTrackingNo
            // 
            this.colTrackingNo.HeaderText = "Tracking No";
            this.colTrackingNo.Name = "colTrackingNo";
            this.colTrackingNo.ReadOnly = true;
            this.colTrackingNo.Width = 145;
            // 
            // colCarrier
            // 
            this.colCarrier.HeaderText = "Carrier";
            this.colCarrier.Name = "colCarrier";
            this.colCarrier.ReadOnly = true;
            this.colCarrier.Width = 155;
            // 
            // colShipmentDate
            // 
            this.colShipmentDate.HeaderText = "Shipment Date";
            this.colShipmentDate.Name = "colShipmentDate";
            this.colShipmentDate.ReadOnly = true;
            this.colShipmentDate.Width = 160;
            // 
            // colEstDelivery
            // 
            this.colEstDelivery.HeaderText = "Est. Delivery";
            this.colEstDelivery.Name = "colEstDelivery";
            this.colEstDelivery.ReadOnly = true;
            this.colEstDelivery.Width = 160;
            // 
            // colStatus
            // 
            this.colStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // ShipmentsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 665);
            this.Controls.Add(this.dgvShipments);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.lblTitle);
            this.Name = "ShipmentsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Shipments";
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShipments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblShipmentId;
        private System.Windows.Forms.TextBox txtShipmentId;
        private System.Windows.Forms.Label lblOrderId;
        private System.Windows.Forms.TextBox txtOrderId;
        private System.Windows.Forms.Label lblTrackingNo;
        private System.Windows.Forms.TextBox txtTrackingNo;
        private System.Windows.Forms.Label lblCarrier;
        private System.Windows.Forms.TextBox txtCarrier;
        private System.Windows.Forms.Label lblShipmentDate;
        private System.Windows.Forms.TextBox txtShipmentDate;
        private System.Windows.Forms.Label lblEstDelivery;
        private System.Windows.Forms.TextBox txtEstDelivery;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvShipments;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShipmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrderId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTrackingNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCarrier;
        private System.Windows.Forms.DataGridViewTextBoxColumn colShipmentDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstDelivery;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}