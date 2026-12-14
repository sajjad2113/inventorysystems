namespace inventorymanagementsystem
{
    partial class orderitemsscreen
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
            label5 = new Label();
            label6 = new Label();
            textBoxoitemid = new TextBox();
            textBoxoid = new TextBox();
            textBoxpid = new TextBox();
            textBoxquantity = new TextBox();
            textBoxunitprice = new TextBox();
            panel1 = new Panel();
            buttonclear = new Button();
            buttondelete = new Button();
            buttonupdate = new Button();
            buttonadd = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(341, 3);
            label1.Name = "label1";
            label1.Size = new Size(446, 74);
            label1.TabIndex = 0;
            label1.Text = "ORDERS ITEMS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(129, 164);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 0;
            label2.Text = "orders id id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(129, 210);
            label3.Name = "label3";
            label3.Size = new Size(101, 25);
            label3.TabIndex = 0;
            label3.Text = "ORDERS Id";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(129, 261);
            label4.Name = "label4";
            label4.Size = new Size(95, 25);
            label4.TabIndex = 0;
            label4.Text = "product id";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(584, 164);
            label5.Name = "label5";
            label5.Size = new Size(77, 25);
            label5.TabIndex = 0;
            label5.Text = "quantity";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(584, 210);
            label6.Name = "label6";
            label6.Size = new Size(85, 25);
            label6.TabIndex = 0;
            label6.Text = "unit price";
            // 
            // textBoxoitemid
            // 
            textBoxoitemid.Location = new Point(307, 162);
            textBoxoitemid.Name = "textBoxoitemid";
            textBoxoitemid.Size = new Size(234, 31);
            textBoxoitemid.TabIndex = 1;
            // 
            // textBoxoid
            // 
            textBoxoid.Location = new Point(307, 219);
            textBoxoid.Name = "textBoxoid";
            textBoxoid.Size = new Size(234, 31);
            textBoxoid.TabIndex = 1;
            // 
            // textBoxpid
            // 
            textBoxpid.Location = new Point(307, 261);
            textBoxpid.Name = "textBoxpid";
            textBoxpid.Size = new Size(234, 31);
            textBoxpid.TabIndex = 1;
            // 
            // textBoxquantity
            // 
            textBoxquantity.Location = new Point(765, 162);
            textBoxquantity.Name = "textBoxquantity";
            textBoxquantity.Size = new Size(234, 31);
            textBoxquantity.TabIndex = 1;
            // 
            // textBoxunitprice
            // 
            textBoxunitprice.Location = new Point(765, 219);
            textBoxunitprice.Name = "textBoxunitprice";
            textBoxunitprice.Size = new Size(234, 31);
            textBoxunitprice.TabIndex = 1;
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonclear);
            panel1.Controls.Add(buttondelete);
            panel1.Controls.Add(buttonupdate);
            panel1.Controls.Add(buttonadd);
            panel1.Location = new Point(51, 80);
            panel1.Name = "panel1";
            panel1.Size = new Size(1040, 374);
            panel1.TabIndex = 2;
            // 
            // buttonclear
            // 
            buttonclear.Location = new Point(745, 262);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(112, 34);
            buttonclear.TabIndex = 3;
            buttonclear.Text = "clear";
            buttonclear.UseVisualStyleBackColor = true;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttondelete
            // 
            buttondelete.Location = new Point(533, 262);
            buttondelete.Name = "buttondelete";
            buttondelete.Size = new Size(112, 34);
            buttondelete.TabIndex = 3;
            buttondelete.Text = "delete";
            buttondelete.UseVisualStyleBackColor = true;
            buttondelete.Click += buttondelete_Click;
            // 
            // buttonupdate
            // 
            buttonupdate.Location = new Point(340, 262);
            buttonupdate.Name = "buttonupdate";
            buttonupdate.Size = new Size(112, 34);
            buttonupdate.TabIndex = 3;
            buttonupdate.Text = "update";
            buttonupdate.UseVisualStyleBackColor = true;
            buttonupdate.Click += buttonupdate_Click;
            // 
            // buttonadd
            // 
            buttonadd.Location = new Point(147, 262);
            buttonadd.Name = "buttonadd";
            buttonadd.Size = new Size(112, 34);
            buttonadd.TabIndex = 3;
            buttonadd.Text = "ADD";
            buttonadd.UseVisualStyleBackColor = true;
            buttonadd.Click += buttonadd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.Location = new Point(245, 460);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(814, 225);
            dataGridView1.TabIndex = 3;
            // 
            // Column1
            // 
            Column1.HeaderText = "order item id";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "order ID";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "product id";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // Column4
            // 
            Column4.HeaderText = "Quantity";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.Width = 150;
            // 
            // Column5
            // 
            Column5.HeaderText = "unitprice";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            Column5.Width = 150;
            // 
            // orderitemsscreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1427, 798);
            Controls.Add(dataGridView1);
            Controls.Add(textBoxpid);
            Controls.Add(textBoxunitprice);
            Controls.Add(textBoxquantity);
            Controls.Add(textBoxoid);
            Controls.Add(textBoxoitemid);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "orderitemsscreen";
            Text = "orders items";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBoxoitemid;
        private TextBox textBoxoid;
        private TextBox textBoxpid;
        private TextBox textBoxquantity;
        private TextBox textBoxunitprice;
        private Panel panel1;
        private Button buttonclear;
        private Button buttondelete;
        private Button buttonupdate;
        private Button buttonadd;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
    }
}