namespace Manufacuter.de
{
    partial class BlanketModelsForm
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
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.priceNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.materialTextBox = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.modelNameTextBox = new System.Windows.Forms.Label();
            this.btnStockManagement = new System.Windows.Forms.Button();
            this.btnProductionOrders = new System.Windows.Forms.Button();
            this.btnManageProducts = new System.Windows.Forms.Button();
            this.blanketsDataGridView = new System.Windows.Forms.DataGridView();
            this.panelSideBar = new System.Windows.Forms.Panel();
            this.btnAddBlankets = new System.Windows.Forms.Button();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.blanketsDataGridView)).BeginInit();
            this.panelSideBar.SuspendLayout();
            this.panelDesktop.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDelete
            // 
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnDelete.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnDelete.Location = new System.Drawing.Point(215, 357);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 30);
            this.btnDelete.TabIndex = 10;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClear
            // 
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnClear.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnClear.Location = new System.Drawing.Point(215, 312);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 30);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "Clear Fields";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnUpdate.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnUpdate.Location = new System.Drawing.Point(215, 266);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 30);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.UpdateButton_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnAdd.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAdd.Location = new System.Drawing.Point(215, 223);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 6;
            this.btnAdd.Text = "Add New";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // priceNumericUpDown
            // 
            this.priceNumericUpDown.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.priceNumericUpDown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.priceNumericUpDown.DecimalPlaces = 2;
            this.priceNumericUpDown.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.priceNumericUpDown.Location = new System.Drawing.Point(141, 154);
            this.priceNumericUpDown.Name = "priceNumericUpDown";
            this.priceNumericUpDown.Size = new System.Drawing.Size(165, 22);
            this.priceNumericUpDown.TabIndex = 5;
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblPrice.Location = new System.Drawing.Point(25, 154);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(41, 16);
            this.lblPrice.TabIndex = 4;
            this.lblPrice.Text = "Price:";
            // 
            // txtMaterial
            // 
            this.txtMaterial.BackColor = System.Drawing.Color.White;
            this.txtMaterial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaterial.ForeColor = System.Drawing.Color.Black;
            this.txtMaterial.Location = new System.Drawing.Point(141, 108);
            this.txtMaterial.Name = "txtMaterial";
            this.txtMaterial.Size = new System.Drawing.Size(165, 22);
            this.txtMaterial.TabIndex = 3;
            // 
            // materialTextBox
            // 
            this.materialTextBox.AutoSize = true;
            this.materialTextBox.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.materialTextBox.Location = new System.Drawing.Point(25, 111);
            this.materialTextBox.Name = "materialTextBox";
            this.materialTextBox.Size = new System.Drawing.Size(58, 16);
            this.materialTextBox.TabIndex = 2;
            this.materialTextBox.Text = "Material:";
            // 
            // txtModelName
            // 
            this.txtModelName.BackColor = System.Drawing.Color.White;
            this.txtModelName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModelName.ForeColor = System.Drawing.Color.Black;
            this.txtModelName.Location = new System.Drawing.Point(141, 66);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(165, 22);
            this.txtModelName.TabIndex = 1;
            // 
            // modelNameTextBox
            // 
            this.modelNameTextBox.AutoSize = true;
            this.modelNameTextBox.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.modelNameTextBox.Location = new System.Drawing.Point(25, 66);
            this.modelNameTextBox.Name = "modelNameTextBox";
            this.modelNameTextBox.Size = new System.Drawing.Size(88, 16);
            this.modelNameTextBox.TabIndex = 0;
            this.modelNameTextBox.Text = "Model Name:";
            // 
            // btnStockManagement
            // 
            this.btnStockManagement.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnStockManagement.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnStockManagement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStockManagement.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnStockManagement.Location = new System.Drawing.Point(0, 192);
            this.btnStockManagement.Name = "btnStockManagement";
            this.btnStockManagement.Size = new System.Drawing.Size(206, 65);
            this.btnStockManagement.TabIndex = 3;
            this.btnStockManagement.Text = "Stock Management";
            this.btnStockManagement.UseVisualStyleBackColor = true;
            this.btnStockManagement.Click += new System.EventHandler(this.btClickStockManagement);
            // 
            // btnProductionOrders
            // 
            this.btnProductionOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnProductionOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnProductionOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProductionOrders.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnProductionOrders.Location = new System.Drawing.Point(0, 128);
            this.btnProductionOrders.Name = "btnProductionOrders";
            this.btnProductionOrders.Size = new System.Drawing.Size(206, 65);
            this.btnProductionOrders.TabIndex = 4;
            this.btnProductionOrders.Text = "Production Orders";
            this.btnProductionOrders.UseVisualStyleBackColor = true;
            this.btnProductionOrders.Click += new System.EventHandler(this.btClickProductionOrders);
            // 
            // btnManageProducts
            // 
            this.btnManageProducts.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnManageProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnManageProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageProducts.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnManageProducts.Location = new System.Drawing.Point(0, 64);
            this.btnManageProducts.Name = "btnManageProducts";
            this.btnManageProducts.Size = new System.Drawing.Size(206, 65);
            this.btnManageProducts.TabIndex = 5;
            this.btnManageProducts.Text = "Manage Products";
            this.btnManageProducts.UseVisualStyleBackColor = true;
            this.btnManageProducts.Click += new System.EventHandler(this.btClickManageProducts);
            // 
            // blanketsDataGridView
            // 
            this.blanketsDataGridView.AllowUserToOrderColumns = true;
            this.blanketsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.blanketsDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.blanketsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.blanketsDataGridView.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.blanketsDataGridView.Location = new System.Drawing.Point(352, 65);
            this.blanketsDataGridView.Name = "blanketsDataGridView";
            this.blanketsDataGridView.RowHeadersVisible = false;
            this.blanketsDataGridView.RowHeadersWidth = 51;
            this.blanketsDataGridView.RowTemplate.Height = 24;
            this.blanketsDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.blanketsDataGridView.Size = new System.Drawing.Size(632, 398);
            this.blanketsDataGridView.TabIndex = 9;
            this.blanketsDataGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.blanketsDataGridView_CellContentClick);
            this.blanketsDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.blanketsDataGridView_CellContentClick);
            // 
            // panelSideBar
            // 
            this.panelSideBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(63)))));
            this.panelSideBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSideBar.Controls.Add(this.btnAddBlankets);
            this.panelSideBar.Controls.Add(this.btnProductionOrders);
            this.panelSideBar.Controls.Add(this.btnStockManagement);
            this.panelSideBar.Controls.Add(this.btnManageProducts);
            this.panelSideBar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSideBar.Location = new System.Drawing.Point(0, 0);
            this.panelSideBar.Name = "panelSideBar";
            this.panelSideBar.Size = new System.Drawing.Size(206, 480);
            this.panelSideBar.TabIndex = 11;
            // 
            // btnAddBlankets
            // 
            this.btnAddBlankets.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddBlankets.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnAddBlankets.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnAddBlankets.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddBlankets.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAddBlankets.Location = new System.Drawing.Point(0, 0);
            this.btnAddBlankets.Name = "btnAddBlankets";
            this.btnAddBlankets.Size = new System.Drawing.Size(204, 65);
            this.btnAddBlankets.TabIndex = 12;
            this.btnAddBlankets.Text = "Add Blankets";
            this.btnAddBlankets.UseVisualStyleBackColor = true;
            this.btnAddBlankets.Click += new System.EventHandler(this.btnAddBlankets_Click);
            // 
            // panelDesktop
            // 
            this.panelDesktop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(63)))));
            this.panelDesktop.Controls.Add(this.label1);
            this.panelDesktop.Controls.Add(this.btnDelete);
            this.panelDesktop.Controls.Add(this.priceNumericUpDown);
            this.panelDesktop.Controls.Add(this.btnClear);
            this.panelDesktop.Controls.Add(this.btnUpdate);
            this.panelDesktop.Controls.Add(this.btnAdd);
            this.panelDesktop.Controls.Add(this.txtModelName);
            this.panelDesktop.Controls.Add(this.modelNameTextBox);
            this.panelDesktop.Controls.Add(this.lblPrice);
            this.panelDesktop.Controls.Add(this.blanketsDataGridView);
            this.panelDesktop.Controls.Add(this.materialTextBox);
            this.panelDesktop.Controls.Add(this.txtMaterial);
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.ForeColor = System.Drawing.Color.Black;
            this.panelDesktop.Location = new System.Drawing.Point(206, 0);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(996, 480);
            this.panelDesktop.TabIndex = 12;
            this.panelDesktop.Paint += new System.Windows.Forms.PaintEventHandler(this.panelDesktop_Paint);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(22, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 32);
            this.label1.TabIndex = 11;
            this.label1.Text = "Add Blanket Models";
            // 
            // BlanketModelsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1202, 480);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelSideBar);
            this.Name = "BlanketModelsForm";
            this.Text = "Blanket Models";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.priceNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.blanketsDataGridView)).EndInit();
            this.panelSideBar.ResumeLayout(false);
            this.panelDesktop.ResumeLayout(false);
            this.panelDesktop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.NumericUpDown priceNumericUpDown;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.Label materialTextBox;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label modelNameTextBox;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnStockManagement;
        private System.Windows.Forms.Button btnProductionOrders;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnManageProducts;
        private System.Windows.Forms.DataGridView blanketsDataGridView;
        private System.Windows.Forms.Panel panelSideBar;
        private System.Windows.Forms.Panel panelDesktop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddBlankets;
    }
}