namespace inventorymanagementsystem
{
    partial class inventoryscreen
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            textBoxinventoryid = new TextBox();
            textBoxpid = new TextBox();
            textBoxlocid = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBoxqohand = new TextBox();
            textBoxlastup = new TextBox();
            buttonadd = new Button();
            buttonupdate = new Button();
            buttondelete = new Button();
            buttonCLEAR = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(356, 9);
            label1.Name = "label1";
            label1.Size = new Size(469, 96);
            label1.TabIndex = 0;
            label1.Text = "INVENTORY";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(109, 127);
            label2.Name = "label2";
            label2.Size = new Size(110, 25);
            label2.TabIndex = 0;
            label2.Text = "Inventory ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(109, 190);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 0;
            label3.Text = "Product ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(109, 245);
            label4.Name = "label4";
            label4.Size = new Size(102, 25);
            label4.TabIndex = 0;
            label4.Text = "Location ID";
            // 
            // textBoxinventoryid
            // 
            textBoxinventoryid.Location = new Point(238, 127);
            textBoxinventoryid.Name = "textBoxinventoryid";
            textBoxinventoryid.Size = new Size(227, 31);
            textBoxinventoryid.TabIndex = 1;
            // 
            // textBoxpid
            // 
            textBoxpid.Location = new Point(238, 192);
            textBoxpid.Name = "textBoxpid";
            textBoxpid.Size = new Size(227, 31);
            textBoxpid.TabIndex = 1;
            // 
            // textBoxlocid
            // 
            textBoxlocid.Location = new Point(238, 239);
            textBoxlocid.Name = "textBoxlocid";
            textBoxlocid.Size = new Size(227, 31);
            textBoxlocid.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(509, 140);
            label5.Name = "label5";
            label5.Size = new Size(154, 25);
            label5.TabIndex = 0;
            label5.Text = "Quantity on Hand";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(509, 208);
            label6.Name = "label6";
            label6.Size = new Size(115, 25);
            label6.TabIndex = 0;
            label6.Text = "Last updated";
            // 
            // textBoxqohand
            // 
            textBoxqohand.Location = new Point(669, 137);
            textBoxqohand.Name = "textBoxqohand";
            textBoxqohand.Size = new Size(227, 31);
            textBoxqohand.TabIndex = 1;
            // 
            // textBoxlastup
            // 
            textBoxlastup.Location = new Point(669, 202);
            textBoxlastup.Name = "textBoxlastup";
            textBoxlastup.Size = new Size(227, 31);
            textBoxlastup.TabIndex = 1;
            // 
            // buttonadd
            // 
            buttonadd.Location = new Point(240, 326);
            buttonadd.Name = "buttonadd";
            buttonadd.Size = new Size(112, 34);
            buttonadd.TabIndex = 2;
            buttonadd.Text = "ADD";
            buttonadd.UseVisualStyleBackColor = true;
            buttonadd.Click += buttonadd_Click;
            // 
            // buttonupdate
            // 
            buttonupdate.Location = new Point(408, 326);
            buttonupdate.Name = "buttonupdate";
            buttonupdate.Size = new Size(112, 34);
            buttonupdate.TabIndex = 2;
            buttonupdate.Text = "UPDATE";
            buttonupdate.UseVisualStyleBackColor = true;
            buttonupdate.Click += buttonupdate_Click;
            // 
            // buttondelete
            // 
            buttondelete.Location = new Point(583, 326);
            buttondelete.Name = "buttondelete";
            buttondelete.Size = new Size(112, 34);
            buttondelete.TabIndex = 2;
            buttondelete.Text = "DELETE";
            buttondelete.UseVisualStyleBackColor = true;
            buttondelete.Click += buttondelete_Click;
            // 
            // buttonCLEAR
            // 
            buttonCLEAR.Location = new Point(750, 326);
            buttonCLEAR.Name = "buttonCLEAR";
            buttonCLEAR.Size = new Size(112, 34);
            buttonCLEAR.TabIndex = 2;
            buttonCLEAR.Text = "CLEAR";
            buttonCLEAR.UseVisualStyleBackColor = true;
            buttonCLEAR.Click += buttonCLEAR_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
           
            dataGridView1.Location = new Point(86, 375);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(810, 322);
            dataGridView1.TabIndex = 3;
            // 
            // Column1
            // 
            Column1.HeaderText = "inventory ID";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "product ID";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "location ID";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // Column4
            // 
            Column4.HeaderText = "Quantity on hand";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.Width = 150;
            // 
            // Column5
            // 
            Column5.HeaderText = "Last updated";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            Column5.Width = 150;
            // 
            // inventoryscreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1153, 721);
            Controls.Add(dataGridView1);
            Controls.Add(buttonCLEAR);
            Controls.Add(buttondelete);
            Controls.Add(buttonupdate);
            Controls.Add(buttonadd);
            Controls.Add(textBoxlocid);
            Controls.Add(textBoxlastup);
            Controls.Add(textBoxqohand);
            Controls.Add(textBoxpid);
            Controls.Add(textBoxinventoryid);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "inventoryscreen";
            Text = "INVENTORY";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox textBoxinventoryid;
        private TextBox textBoxpid;
        private TextBox textBoxlocid;
        private Label label5;
        private Label label6;
        private TextBox textBoxqohand;
        private TextBox textBoxlastup;
        private Button buttonadd;
        private Button buttonupdate;
        private Button buttondelete;
        private Button buttonCLEAR;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
    }
}