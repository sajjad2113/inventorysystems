namespace inventorymanagementsystem
{
    partial class ProductsForm
    {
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
            lblTitle = new Label();
            pnlForm = new Panel();
            lblProductId = new Label();
            txtProductId = new TextBox();
            lblSupplierId = new Label();
            txtSupplierId = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblSKU = new Label();
            txtSKU = new TextBox();
            lblCategory = new Label();
            txtCategory = new TextBox();
            lblUnitPrice = new Label();
            txtUnitPrice = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvProducts = new DataGridView();
            colProductId = new DataGridViewTextBoxColumn();
            colSupplierId = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colDescription = new DataGridViewTextBoxColumn();
            colSKU = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colUnitPrice = new DataGridViewTextBoxColumn();
            pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 24F);
            lblTitle.Location = new Point(15, 25);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(213, 65);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Products";
            // 
            // pnlForm
            // 
            pnlForm.BorderStyle = BorderStyle.FixedSingle;
            pnlForm.Controls.Add(lblProductId);
            pnlForm.Controls.Add(txtProductId);
            pnlForm.Controls.Add(lblSupplierId);
            pnlForm.Controls.Add(txtSupplierId);
            pnlForm.Controls.Add(lblProductName);
            pnlForm.Controls.Add(txtProductName);
            pnlForm.Controls.Add(lblDescription);
            pnlForm.Controls.Add(txtDescription);
            pnlForm.Controls.Add(lblSKU);
            pnlForm.Controls.Add(txtSKU);
            pnlForm.Controls.Add(lblCategory);
            pnlForm.Controls.Add(txtCategory);
            pnlForm.Controls.Add(lblUnitPrice);
            pnlForm.Controls.Add(txtUnitPrice);
            pnlForm.Controls.Add(btnAdd);
            pnlForm.Controls.Add(btnUpdate);
            pnlForm.Controls.Add(btnDelete);
            pnlForm.Controls.Add(btnClear);
            pnlForm.Location = new Point(19, 100);
            pnlForm.Margin = new Padding(4, 4, 4, 4);
            pnlForm.Name = "pnlForm";
            pnlForm.Size = new Size(1212, 314);
            pnlForm.TabIndex = 1;
            // 
            // lblProductId
            // 
            lblProductId.AutoSize = true;
            lblProductId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblProductId.Location = new Point(25, 31);
            lblProductId.Margin = new Padding(4, 0, 4, 0);
            lblProductId.Name = "lblProductId";
            lblProductId.Size = new Size(118, 28);
            lblProductId.TabIndex = 0;
            lblProductId.Text = "Product ID:";
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(219, 25);
            txtProductId.Margin = new Padding(4, 4, 4, 4);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(362, 31);
            txtProductId.TabIndex = 0;
            // 
            // lblSupplierId
            // 
            lblSupplierId.AutoSize = true;
            lblSupplierId.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSupplierId.Location = new Point(25, 86);
            lblSupplierId.Margin = new Padding(4, 0, 4, 0);
            lblSupplierId.Name = "lblSupplierId";
            lblSupplierId.Size = new Size(122, 28);
            lblSupplierId.TabIndex = 1;
            lblSupplierId.Text = "Supplier ID:";
            // 
            // txtSupplierId
            // 
            txtSupplierId.Location = new Point(219, 80);
            txtSupplierId.Margin = new Padding(4, 4, 4, 4);
            txtSupplierId.Name = "txtSupplierId";
            txtSupplierId.Size = new Size(362, 31);
            txtSupplierId.TabIndex = 1;
            // 
            // lblProductName
            // 
            lblProductName.AutoSize = true;
            lblProductName.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblProductName.Location = new Point(25, 141);
            lblProductName.Margin = new Padding(4, 0, 4, 0);
            lblProductName.Name = "lblProductName";
            lblProductName.Size = new Size(153, 28);
            lblProductName.TabIndex = 2;
            lblProductName.Text = "Product Name:";
            // 
            // txtProductName
            // 
            txtProductName.Location = new Point(219, 135);
            txtProductName.Margin = new Padding(4, 4, 4, 4);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(362, 31);
            txtProductName.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblDescription.Location = new Point(25, 196);
            lblDescription.Margin = new Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(126, 28);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(219, 190);
            txtDescription.Margin = new Padding(4, 4, 4, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(362, 31);
            txtDescription.TabIndex = 3;
            // 
            // lblSKU
            // 
            lblSKU.AutoSize = true;
            lblSKU.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblSKU.Location = new Point(638, 31);
            lblSKU.Margin = new Padding(4, 0, 4, 0);
            lblSKU.Name = "lblSKU";
            lblSKU.Size = new Size(55, 28);
            lblSKU.TabIndex = 4;
            lblSKU.Text = "SKU:";
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(828, 25);
            txtSKU.Margin = new Padding(4, 4, 4, 4);
            txtSKU.Name = "txtSKU";
            txtSKU.Size = new Size(362, 31);
            txtSKU.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblCategory.Location = new Point(638, 86);
            lblCategory.Margin = new Padding(4, 0, 4, 0);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(103, 28);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Category:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(828, 80);
            txtCategory.Margin = new Padding(4, 4, 4, 4);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(362, 31);
            txtCategory.TabIndex = 5;
            // 
            // lblUnitPrice
            // 
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            lblUnitPrice.Location = new Point(638, 141);
            lblUnitPrice.Margin = new Padding(4, 0, 4, 0);
            lblUnitPrice.Name = "lblUnitPrice";
            lblUnitPrice.Size = new Size(110, 28);
            lblUnitPrice.TabIndex = 6;
            lblUnitPrice.Text = "Unit Price:";
            // 
            // txtUnitPrice
            // 
            txtUnitPrice.Location = new Point(828, 135);
            txtUnitPrice.Margin = new Padding(4, 4, 4, 4);
            txtUnitPrice.Name = "txtUnitPrice";
            txtUnitPrice.Size = new Size(362, 31);
            txtUnitPrice.TabIndex = 6;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Gainsboro;
            btnAdd.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAdd.Location = new Point(25, 245);
            btnAdd.Margin = new Padding(4, 4, 4, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(162, 48);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Gainsboro;
            btnUpdate.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnUpdate.Location = new Point(205, 245);
            btnUpdate.Margin = new Padding(4, 4, 4, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(162, 48);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Gainsboro;
            btnDelete.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnDelete.Location = new Point(385, 245);
            btnDelete.Margin = new Padding(4, 4, 4, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(162, 48);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gainsboro;
            btnClear.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnClear.Location = new Point(565, 245);
            btnClear.Margin = new Padding(4, 4, 4, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(162, 48);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeRows = false;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colProductId, colSupplierId, colProductName, colDescription, colSKU, colCategory, colUnitPrice });
            dgvProducts.Location = new Point(19, 431);
            dgvProducts.Margin = new Padding(4, 4, 4, 4);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 62;
            dgvProducts.RowTemplate.Height = 29;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1212, 375);
            dgvProducts.TabIndex = 2;
            // 
            // colProductId
            // 
            colProductId.HeaderText = "Product ID";
            colProductId.MinimumWidth = 8;
            colProductId.Name = "colProductId";
            colProductId.ReadOnly = true;
            colProductId.Width = 87;
            // 
            // colSupplierId
            // 
            colSupplierId.HeaderText = "Supplier ID";
            colSupplierId.MinimumWidth = 8;
            colSupplierId.Name = "colSupplierId";
            colSupplierId.ReadOnly = true;
            // 
            // colProductName
            // 
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 8;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            colProductName.Width = 145;
            // 
            // colDescription
            // 
            colDescription.HeaderText = "Description";
            colDescription.MinimumWidth = 8;
            colDescription.Name = "colDescription";
            colDescription.ReadOnly = true;
            colDescription.Width = 232;
            // 
            // colSKU
            // 
            colSKU.HeaderText = "SKU";
            colSKU.MinimumWidth = 8;
            colSKU.Name = "colSKU";
            colSKU.ReadOnly = true;
            colSKU.Width = 117;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 8;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 155;
            // 
            // colUnitPrice
            // 
            colUnitPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colUnitPrice.HeaderText = "Unit Price";
            colUnitPrice.MinimumWidth = 8;
            colUnitPrice.Name = "colUnitPrice";
            colUnitPrice.ReadOnly = true;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1250, 831);
            Controls.Add(dgvProducts);
            Controls.Add(pnlForm);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 4, 4, 4);
            Name = "ProductsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Products";
            pnlForm.ResumeLayout(false);
            pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label lblSupplierId;
        private System.Windows.Forms.TextBox txtSupplierId;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblSKU;
        private System.Windows.Forms.TextBox txtSKU;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.TextBox txtCategory;
        private System.Windows.Forms.Label lblUnitPrice;
        private System.Windows.Forms.TextBox txtUnitPrice;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSKU;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCategory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnitPrice;
    }
}