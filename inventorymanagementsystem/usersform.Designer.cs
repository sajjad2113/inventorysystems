
namespace inventorymanagementsystem
{
    partial class usersform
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnInventory = new System.Windows.Forms.Button();
            this.btnOrderItems = new System.Windows.Forms.Button();
            this.btnOrders = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnShipments = new System.Windows.Forms.Button();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnLocations = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();

            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();

            this.lblUserId = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.lblPassword = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();

            this.txtUserId = new System.Windows.Forms.TextBox();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();

            this.cmbRole = new System.Windows.Forms.ComboBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.dgvUsers = new System.Windows.Forms.DataGridView();

            this.pnlSidebar.SuspendLayout();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.SuspendLayout();

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.White;
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnInventory);
            this.pnlSidebar.Controls.Add(this.btnOrderItems);
            this.pnlSidebar.Controls.Add(this.btnOrders);
            this.pnlSidebar.Controls.Add(this.btnProducts);
            this.pnlSidebar.Controls.Add(this.btnShipments);
            this.pnlSidebar.Controls.Add(this.btnSuppliers);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.btnLocations);
            this.pnlSidebar.Controls.Add(this.btnExit);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(175, 630);
            this.pnlSidebar.TabIndex = 0;

            // Sidebar Buttons
            ConfigureSidebarButton(btnDashboard, "btnDashboard", "Dashboard", 14, 0);
            ConfigureSidebarButton(btnInventory, "btnInventory", "Inventory", 68, 1);
            ConfigureSidebarButton(btnOrderItems, "btnOrderItems", "Order Items", 122, 2);
            ConfigureSidebarButton(btnOrders, "btnOrders", "Orders", 176, 3);
            ConfigureSidebarButton(btnProducts, "btnProducts", "Products", 230, 4);
            ConfigureSidebarButton(btnShipments, "btnShipments", "Shipments", 284, 5);
            ConfigureSidebarButton(btnSuppliers, "btnSuppliers", "Suppliers", 338, 6);
            ConfigureSidebarButton(btnUsers, "btnUsers", "Users", 392, 7);
            ConfigureSidebarButton(btnLocations, "btnLocations", "Locations", 446, 8);
            ConfigureSidebarButton(btnExit, "btnExit", "Exit", 500, 9);

            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUsers.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnUsers.FlatAppearance.BorderSize = 2;

            
            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 26F);
            this.lblTitle.Location = new System.Drawing.Point(195, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(110, 47);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Users";

            // pnlForm
            this.pnlForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlForm.Controls.Add(this.lblUserId);
            this.pnlForm.Controls.Add(this.txtUserId);
            this.pnlForm.Controls.Add(this.lblUsername);
            this.pnlForm.Controls.Add(this.txtUsername);
            this.pnlForm.Controls.Add(this.lblPassword);
            this.pnlForm.Controls.Add(this.txtPassword);
            this.pnlForm.Controls.Add(this.lblFullName);
            this.pnlForm.Controls.Add(this.txtFullName);
            this.pnlForm.Controls.Add(this.lblRole);
            this.pnlForm.Controls.Add(this.cmbRole);
            this.pnlForm.Controls.Add(this.btnAdd);
            this.pnlForm.Controls.Add(this.btnUpdate);
            this.pnlForm.Controls.Add(this.btnDelete);
            this.pnlForm.Controls.Add(this.btnClear);
            this.pnlForm.Location = new System.Drawing.Point(195, 70);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(970, 208);
            this.pnlForm.TabIndex = 2;

            // Labels
            ConfigureLabel(lblUserId, "lblUserId", "User ID:", 18, 22);
            ConfigureLabel(lblUsername, "lblUsername", "Username:", 18, 65);
            ConfigureLabel(lblPassword, "lblPassword", "Password:", 18, 108);
            ConfigureLabel(lblFullName, "lblFullName", "Full Name:", 505, 22);
            ConfigureLabel(lblRole, "lblRole", "Role:", 505, 65);

            // Textboxes
            ConfigureTextBox(txtUserId, "txtUserId", 175, 16, 1);
            this.txtUserId.ReadOnly = true;

            ConfigureTextBox(txtUsername, "txtUsername", 175, 59, 2);
            ConfigureTextBox(txtPassword, "txtPassword", 175, 102, 3);
            this.txtPassword.UseSystemPasswordChar = true;

            ConfigureTextBox(txtFullName, "txtFullName", 662, 16, 4);

            // cmbRole
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRole.Items.AddRange(new object[] { "Admin", "Staff" });
            this.cmbRole.Location = new System.Drawing.Point(662, 59);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(290, 23);
            this.cmbRole.TabIndex = 5;

            // Action Buttons
            ConfigureActionButton(btnAdd, "btnAdd", "Add", 18, 6);
            ConfigureActionButton(btnUpdate, "btnUpdate", "Update", 163, 7);
            ConfigureActionButton(btnDelete, "btnDelete", "Delete", 308, 8);
            ConfigureActionButton(btnClear, "btnClear", "Clear", 453, 9);

           

            // dgvUsers
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToResizeRows = false;
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.dgvUsers.ColumnHeadersDefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(235, 235, 235);
            this.dgvUsers.ColumnHeadersDefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            this.dgvUsers.ColumnHeadersDefaultCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvUsers.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvUsers.Location = new System.Drawing.Point(195, 292);
            this.dgvUsers.MultiSelect = false;
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersVisible = false;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.Size = new System.Drawing.Size(970, 320);
            this.dgvUsers.TabIndex = 3;
       

            // UsersForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1180, 630);
            this.Controls.Add(this.dgvUsers);
            this.Controls.Add(this.pnlForm);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "UsersForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inventory Management System";
          

            this.pnlSidebar.ResumeLayout(false);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Helper Methods
        private void ConfigureSidebarButton(System.Windows.Forms.Button b, string name, string text, int y, int tab)
        {
            b.BackColor = System.Drawing.Color.White;
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            b.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            b.FlatAppearance.BorderSize = 1;
            b.Font = new System.Drawing.Font("Segoe UI", 9F);
            b.Location = new System.Drawing.Point(-1, y);
            b.Name = name;
            b.Size = new System.Drawing.Size(165, 45);
            b.TabIndex = tab;
            b.Text = text;
            b.UseVisualStyleBackColor = false;
        }

        private void ConfigureLabel(System.Windows.Forms.Label l, string name, string text, int x, int y)
        {
            l.AutoSize = true;
            l.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            l.Location = new System.Drawing.Point(x, y);
            l.Name = name;
            l.Text = text;
        }

        private void ConfigureTextBox(System.Windows.Forms.TextBox t, string name, int x, int y, int tab)
        {
            t.Font = new System.Drawing.Font("Segoe UI", 9F);
            t.Location = new System.Drawing.Point(x, y);
            t.Name = name;
            t.Size = new System.Drawing.Size(290, 23);
            t.TabIndex = tab;
        }

        private void ConfigureActionButton(System.Windows.Forms.Button b, string name, string text, int x, int tab)
        {
            b.BackColor = System.Drawing.Color.FromArgb(225, 225, 225);
            b.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            b.FlatAppearance.BorderColor = System.Drawing.Color.DimGray;
            b.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            b.Location = new System.Drawing.Point(x, 150);
            b.Name = name;
            b.Size = new System.Drawing.Size(132, 40);
            b.TabIndex = tab;
            b.Text = text;
            b.UseVisualStyleBackColor = false;
        }

        // Controls
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnInventory;
        private System.Windows.Forms.Button btnOrderItems;
        private System.Windows.Forms.Button btnOrders;
        private System.Windows.Forms.Button btnProducts;
        private System.Windows.Forms.Button btnShipments;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnLocations;
        private System.Windows.Forms.Button btnExit;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlForm;

        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblRole;

        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtFullName;

        private System.Windows.Forms.ComboBox cmbRole;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.DataGridView dgvUsers;
    }
}
