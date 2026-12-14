namespace inventorymanagementsystem
{
    partial class ordersscreen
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
            textBoxoid = new TextBox();
            buttonadd = new Button();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            label3 = new Label();
            textBoxuserid = new TextBox();
            label4 = new Label();
            textBoxodate = new TextBox();
            label5 = new Label();
            label6 = new Label();
            textBoxotype = new TextBox();
            textBoxstatus = new TextBox();
            buttonUPDATE = new Button();
            buttonDELETE = new Button();
            buttonCLEAR = new Button();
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
            label1.Font = new Font("Segoe UI Black", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(430, -2);
            label1.Name = "label1";
            label1.Size = new Size(256, 74);
            label1.TabIndex = 0;
            label1.Text = "ORDERS";
            // 
            // textBoxoid
            // 
            textBoxoid.Location = new Point(238, 85);
            textBoxoid.Name = "textBoxoid";
            textBoxoid.Size = new Size(150, 31);
            textBoxoid.TabIndex = 1;
            // 
            // buttonadd
            // 
            buttonadd.Location = new Point(237, 265);
            buttonadd.Name = "buttonadd";
            buttonadd.Size = new Size(112, 34);
            buttonadd.TabIndex = 2;
            buttonadd.Text = "ADD";
            buttonadd.UseVisualStyleBackColor = true;
            buttonadd.Click += buttonadd_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dataGridView1.Location = new Point(123, 390);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(818, 225);
            dataGridView1.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 88);
            label2.Name = "label2";
            label2.Size = new Size(78, 25);
            label2.TabIndex = 0;
            label2.Text = "order ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 135);
            label3.Name = "label3";
            label3.Size = new Size(156, 25);
            label3.TabIndex = 0;
            label3.Text = "created by user ID";
            // 
            // textBoxuserid
            // 
            textBoxuserid.Location = new Point(238, 132);
            textBoxuserid.Name = "textBoxuserid";
            textBoxuserid.Size = new Size(150, 31);
            textBoxuserid.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(76, 186);
            label4.Name = "label4";
            label4.Size = new Size(97, 25);
            label4.TabIndex = 0;
            label4.Text = "order Date";
            // 
            // textBoxodate
            // 
            textBoxodate.Location = new Point(238, 186);
            textBoxodate.Name = "textBoxodate";
            textBoxodate.Size = new Size(150, 31);
            textBoxodate.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(524, 85);
            label5.Name = "label5";
            label5.Size = new Size(95, 25);
            label5.TabIndex = 0;
            label5.Text = "order type";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(524, 132);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 0;
            label6.Text = "status";
            // 
            // textBoxotype
            // 
            textBoxotype.Location = new Point(624, 85);
            textBoxotype.Name = "textBoxotype";
            textBoxotype.Size = new Size(150, 31);
            textBoxotype.TabIndex = 1;
            // 
            // textBoxstatus
            // 
            textBoxstatus.Location = new Point(624, 132);
            textBoxstatus.Name = "textBoxstatus";
            textBoxstatus.Size = new Size(150, 31);
            textBoxstatus.TabIndex = 1;
            // 
            // buttonUPDATE
            // 
            buttonUPDATE.Location = new Point(398, 265);
            buttonUPDATE.Name = "buttonUPDATE";
            buttonUPDATE.Size = new Size(124, 34);
            buttonUPDATE.TabIndex = 2;
            buttonUPDATE.Text = "UPDATE";
            buttonUPDATE.UseVisualStyleBackColor = true;
            buttonUPDATE.Click += buttonUPDATE_Click;
            // 
            // buttonDELETE
            // 
            buttonDELETE.Location = new Point(577, 265);
            buttonDELETE.Name = "buttonDELETE";
            buttonDELETE.Size = new Size(124, 34);
            buttonDELETE.TabIndex = 2;
            buttonDELETE.Text = "DELETE";
            buttonDELETE.UseVisualStyleBackColor = true;
            buttonDELETE.Click += buttonDELETE_Click;
            // 
            // buttonCLEAR
            // 
            buttonCLEAR.Location = new Point(747, 265);
            buttonCLEAR.Name = "buttonCLEAR";
            buttonCLEAR.Size = new Size(124, 34);
            buttonCLEAR.TabIndex = 2;
            buttonCLEAR.Text = "CLEAR";
            buttonCLEAR.UseVisualStyleBackColor = true;
            buttonCLEAR.Click += buttonCLEAR_Click;
            // 
            // Column1
            // 
            Column1.HeaderText = "ORDER_ID";
            Column1.MinimumWidth = 8;
            Column1.Name = "Column1";
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "CREATED_BY_USER ID";
            Column2.MinimumWidth = 8;
            Column2.Name = "Column2";
            Column2.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "ORDER_DATE";
            Column3.MinimumWidth = 8;
            Column3.Name = "Column3";
            Column3.Width = 150;
            // 
            // Column4
            // 
            Column4.HeaderText = "ORDER_TYPE";
            Column4.MinimumWidth = 8;
            Column4.Name = "Column4";
            Column4.Width = 150;
            // 
            // Column5
            // 
            Column5.HeaderText = "STATUS";
            Column5.MinimumWidth = 8;
            Column5.Name = "Column5";
            Column5.Width = 150;
            // 
            // ordersscreen
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1188, 627);
            Controls.Add(dataGridView1);
            Controls.Add(buttonCLEAR);
            Controls.Add(buttonDELETE);
            Controls.Add(buttonUPDATE);
            Controls.Add(buttonadd);
            Controls.Add(textBoxodate);
            Controls.Add(textBoxstatus);
            Controls.Add(textBoxuserid);
            Controls.Add(textBoxotype);
            Controls.Add(textBoxoid);
            Controls.Add(label4);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ordersscreen";
            Text = "orders";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBoxoid;
        private Button buttonadd;
        private DataGridView dataGridView1;
        private Label label2;
        private Label label3;
        private TextBox textBoxuserid;
        private Label label4;
        private TextBox textBoxodate;
        private Label label5;
        private Label label6;
        private TextBox textBoxotype;
        private TextBox textBoxstatus;
        private Button buttonUPDATE;
        private Button buttonDELETE;
        private Button buttonCLEAR;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
    }
}