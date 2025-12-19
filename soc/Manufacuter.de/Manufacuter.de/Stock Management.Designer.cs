namespace Manufacuter.de
{
    partial class Stock_Management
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
            this.label3 = new System.Windows.Forms.Label();
            this.txtProductionCap = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvStock = new System.Windows.Forms.DataGridView();
            this.btnDecreaseStock = new System.Windows.Forms.Button();
            this.btnIncreaseStock = new System.Windows.Forms.Button();
            this.numStockChange = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbStockBlanket = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnBlanketModels = new System.Windows.Forms.Button();
            this.btnProductionOrders = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockChange)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label3.Location = new System.Drawing.Point(16, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 16);
            this.label3.TabIndex = 10;
            this.label3.Text = "Capacity";
            // 
            // txtProductionCap
            // 
            this.txtProductionCap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.txtProductionCap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProductionCap.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtProductionCap.Location = new System.Drawing.Point(118, 139);
            this.txtProductionCap.Multiline = true;
            this.txtProductionCap.Name = "txtProductionCap";
            this.txtProductionCap.Size = new System.Drawing.Size(150, 22);
            this.txtProductionCap.TabIndex = 9;
            // 
            // btnAdd
            // 
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAdd.Location = new System.Drawing.Point(147, 183);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(120, 44);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvStock
            // 
            this.dgvStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStock.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.dgvStock.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStock.Location = new System.Drawing.Point(294, 53);
            this.dgvStock.Name = "dgvStock";
            this.dgvStock.RowHeadersVisible = false;
            this.dgvStock.RowHeadersWidth = 51;
            this.dgvStock.RowTemplate.Height = 24;
            this.dgvStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStock.Size = new System.Drawing.Size(672, 309);
            this.dgvStock.TabIndex = 6;
            // 
            // btnDecreaseStock
            // 
            this.btnDecreaseStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnDecreaseStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnDecreaseStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDecreaseStock.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnDecreaseStock.Location = new System.Drawing.Point(147, 302);
            this.btnDecreaseStock.Name = "btnDecreaseStock";
            this.btnDecreaseStock.Size = new System.Drawing.Size(120, 43);
            this.btnDecreaseStock.TabIndex = 5;
            this.btnDecreaseStock.Text = "DecreaseStock";
            this.btnDecreaseStock.UseVisualStyleBackColor = true;
            this.btnDecreaseStock.Click += new System.EventHandler(this.btnDecreaseStock_Click);
            // 
            // btnIncreaseStock
            // 
            this.btnIncreaseStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnIncreaseStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnIncreaseStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIncreaseStock.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnIncreaseStock.Location = new System.Drawing.Point(147, 243);
            this.btnIncreaseStock.Name = "btnIncreaseStock";
            this.btnIncreaseStock.Size = new System.Drawing.Size(120, 42);
            this.btnIncreaseStock.TabIndex = 4;
            this.btnIncreaseStock.Text = "IncreaseStock";
            this.btnIncreaseStock.UseVisualStyleBackColor = true;
            this.btnIncreaseStock.Click += new System.EventHandler(this.btnIncreaseStock_Click);
            // 
            // numStockChange
            // 
            this.numStockChange.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.numStockChange.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numStockChange.DecimalPlaces = 2;
            this.numStockChange.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.numStockChange.Location = new System.Drawing.Point(118, 99);
            this.numStockChange.Name = "numStockChange";
            this.numStockChange.Size = new System.Drawing.Size(149, 22);
            this.numStockChange.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label2.Location = new System.Drawing.Point(16, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Quantity";
            // 
            // cmbStockBlanket
            // 
            this.cmbStockBlanket.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.cmbStockBlanket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbStockBlanket.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.cmbStockBlanket.FormattingEnabled = true;
            this.cmbStockBlanket.Location = new System.Drawing.Point(118, 53);
            this.cmbStockBlanket.Name = "cmbStockBlanket";
            this.cmbStockBlanket.Size = new System.Drawing.Size(149, 24);
            this.cmbStockBlanket.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(14, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Blanket";
            // 
            // btnBlanketModels
            // 
            this.btnBlanketModels.Location = new System.Drawing.Point(12, 224);
            this.btnBlanketModels.Name = "btnBlanketModels";
            this.btnBlanketModels.Size = new System.Drawing.Size(105, 54);
            this.btnBlanketModels.TabIndex = 2;
            this.btnBlanketModels.Text = "Blanket Models";
            this.btnBlanketModels.UseVisualStyleBackColor = true;
            this.btnBlanketModels.Visible = false;
            this.btnBlanketModels.Click += new System.EventHandler(this.btnBlanketModels_Click);
            // 
            // btnProductionOrders
            // 
            this.btnProductionOrders.Location = new System.Drawing.Point(10, 284);
            this.btnProductionOrders.Name = "btnProductionOrders";
            this.btnProductionOrders.Size = new System.Drawing.Size(114, 54);
            this.btnProductionOrders.TabIndex = 3;
            this.btnProductionOrders.Text = "Production Orders";
            this.btnProductionOrders.UseVisualStyleBackColor = true;
            this.btnProductionOrders.Visible = false;
            this.btnProductionOrders.Click += new System.EventHandler(this.btnProductionOrders_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label4.Location = new System.Drawing.Point(6, 7);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(209, 32);
            this.label4.TabIndex = 11;
            this.label4.Text = "Manage Stocks";
            // 
            // Stock_Management
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(63)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(978, 374);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnProductionOrders);
            this.Controls.Add(this.txtProductionCap);
            this.Controls.Add(this.btnBlanketModels);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvStock);
            this.Controls.Add(this.btnDecreaseStock);
            this.Controls.Add(this.btnIncreaseStock);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.numStockChange);
            this.Controls.Add(this.cmbStockBlanket);
            this.Controls.Add(this.label2);
            this.DoubleBuffered = true;
            this.Name = "Stock_Management";
            this.Text = "Stock_Management";
            this.Load += new System.EventHandler(this.Stock_Management_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStockChange)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cmbStockBlanket;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvStock;
        private System.Windows.Forms.Button btnDecreaseStock;
        private System.Windows.Forms.Button btnIncreaseStock;
        private System.Windows.Forms.NumericUpDown numStockChange;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnBlanketModels;
        private System.Windows.Forms.Button btnProductionOrders;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.TextBox txtProductionCap;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}