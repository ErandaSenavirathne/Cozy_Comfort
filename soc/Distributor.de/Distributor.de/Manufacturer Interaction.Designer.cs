using System.Windows.Forms;

namespace DistributorDashboard
{
    partial class Manufacturer_Interaction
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

        private GroupBox grpCheckStock;
        private Label lblCheckStockBlanketId;
        private TextBox txtCheckStockBlanketId;
        private Button btnCheckManufacturer;
        private DataGridView dgvStockCheck;

        private GroupBox grpPlaceOrder;
        private Label lblPlaceOrderBlanketId;
        private TextBox txtPlaceOrderBlanketId;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnPlaceOrder;

        private Button btnMyInventory;
        private Button btnSellerOrders;

        private void InitializeComponent()
        {
            this.grpCheckStock = new System.Windows.Forms.GroupBox();
            this.dgvStockCheck = new System.Windows.Forms.DataGridView();
            this.btnCheckManufacturer = new System.Windows.Forms.Button();
            this.txtCheckStockBlanketId = new System.Windows.Forms.TextBox();
            this.lblCheckStockBlanketId = new System.Windows.Forms.Label();
            this.grpPlaceOrder = new System.Windows.Forms.GroupBox();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtPlaceOrderBlanketId = new System.Windows.Forms.TextBox();
            this.lblPlaceOrderBlanketId = new System.Windows.Forms.Label();
            this.btnMyInventory = new System.Windows.Forms.Button();
            this.btnSellerOrders = new System.Windows.Forms.Button();
            this.grpCheckStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockCheck)).BeginInit();
            this.grpPlaceOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCheckStock
            // 
            this.grpCheckStock.Controls.Add(this.dgvStockCheck);
            this.grpCheckStock.Controls.Add(this.btnCheckManufacturer);
            this.grpCheckStock.Controls.Add(this.txtCheckStockBlanketId);
            this.grpCheckStock.Controls.Add(this.lblCheckStockBlanketId);
            this.grpCheckStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpCheckStock.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grpCheckStock.Location = new System.Drawing.Point(12, 12);
            this.grpCheckStock.Name = "grpCheckStock";
            this.grpCheckStock.Size = new System.Drawing.Size(324, 339);
            this.grpCheckStock.TabIndex = 0;
            this.grpCheckStock.TabStop = false;
            this.grpCheckStock.Text = "Check Orders";
            // 
            // dgvStockCheck
            // 
            this.dgvStockCheck.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.dgvStockCheck.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStockCheck.Location = new System.Drawing.Point(10, 95);
            this.dgvStockCheck.Name = "dgvStockCheck";
            this.dgvStockCheck.RowHeadersWidth = 51;
            this.dgvStockCheck.RowTemplate.Height = 24;
            this.dgvStockCheck.Size = new System.Drawing.Size(308, 238);
            this.dgvStockCheck.TabIndex = 3;
            // 
            // btnCheckManufacturer
            // 
            this.btnCheckManufacturer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnCheckManufacturer.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnCheckManufacturer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckManufacturer.Location = new System.Drawing.Point(104, 56);
            this.btnCheckManufacturer.Name = "btnCheckManufacturer";
            this.btnCheckManufacturer.Size = new System.Drawing.Size(150, 28);
            this.btnCheckManufacturer.TabIndex = 2;
            this.btnCheckManufacturer.Text = "Check Order\r\n";
            this.btnCheckManufacturer.UseVisualStyleBackColor = true;
            this.btnCheckManufacturer.Click += new System.EventHandler(this.btnCheckManufacturer_Click);
            // 
            // txtCheckStockBlanketId
            // 
            this.txtCheckStockBlanketId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCheckStockBlanketId.Location = new System.Drawing.Point(104, 27);
            this.txtCheckStockBlanketId.Name = "txtCheckStockBlanketId";
            this.txtCheckStockBlanketId.Size = new System.Drawing.Size(150, 27);
            this.txtCheckStockBlanketId.TabIndex = 1;
            // 
            // lblCheckStockBlanketId
            // 
            this.lblCheckStockBlanketId.AutoSize = true;
            this.lblCheckStockBlanketId.Location = new System.Drawing.Point(6, 30);
            this.lblCheckStockBlanketId.Name = "lblCheckStockBlanketId";
            this.lblCheckStockBlanketId.Size = new System.Drawing.Size(92, 20);
            this.lblCheckStockBlanketId.TabIndex = 0;
            this.lblCheckStockBlanketId.Text = "Blanket ID:";
            // 
            // grpPlaceOrder
            // 
            this.grpPlaceOrder.Controls.Add(this.btnPlaceOrder);
            this.grpPlaceOrder.Controls.Add(this.numQuantity);
            this.grpPlaceOrder.Controls.Add(this.lblQuantity);
            this.grpPlaceOrder.Controls.Add(this.txtPlaceOrderBlanketId);
            this.grpPlaceOrder.Controls.Add(this.lblPlaceOrderBlanketId);
            this.grpPlaceOrder.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpPlaceOrder.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grpPlaceOrder.Location = new System.Drawing.Point(360, 21);
            this.grpPlaceOrder.Name = "grpPlaceOrder";
            this.grpPlaceOrder.Size = new System.Drawing.Size(312, 172);
            this.grpPlaceOrder.TabIndex = 1;
            this.grpPlaceOrder.TabStop = false;
            this.grpPlaceOrder.Text = "Place order ";
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnPlaceOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.Location = new System.Drawing.Point(104, 90);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(150, 28);
            this.btnPlaceOrder.TabIndex = 4;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = true;
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.Location = new System.Drawing.Point(104, 55);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(150, 27);
            this.numQuantity.TabIndex = 3;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(6, 58);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(76, 20);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity:";
            // 
            // txtPlaceOrderBlanketId
            // 
            this.txtPlaceOrderBlanketId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlaceOrderBlanketId.Location = new System.Drawing.Point(104, 26);
            this.txtPlaceOrderBlanketId.Name = "txtPlaceOrderBlanketId";
            this.txtPlaceOrderBlanketId.Size = new System.Drawing.Size(150, 27);
            this.txtPlaceOrderBlanketId.TabIndex = 1;
            // 
            // lblPlaceOrderBlanketId
            // 
            this.lblPlaceOrderBlanketId.AutoSize = true;
            this.lblPlaceOrderBlanketId.Location = new System.Drawing.Point(6, 30);
            this.lblPlaceOrderBlanketId.Name = "lblPlaceOrderBlanketId";
            this.lblPlaceOrderBlanketId.Size = new System.Drawing.Size(92, 20);
            this.lblPlaceOrderBlanketId.TabIndex = 0;
            this.lblPlaceOrderBlanketId.Text = "Blanket ID:";
            // 
            // btnMyInventory
            // 
            this.btnMyInventory.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnMyInventory.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnMyInventory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyInventory.Location = new System.Drawing.Point(360, 199);
            this.btnMyInventory.Name = "btnMyInventory";
            this.btnMyInventory.Size = new System.Drawing.Size(120, 30);
            this.btnMyInventory.TabIndex = 2;
            this.btnMyInventory.Text = "My Inventory";
            this.btnMyInventory.UseVisualStyleBackColor = true;
            this.btnMyInventory.Click += new System.EventHandler(this.btnMyInventory_Click);
            // 
            // btnSellerOrders
            // 
            this.btnSellerOrders.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnSellerOrders.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnSellerOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSellerOrders.Location = new System.Drawing.Point(360, 239);
            this.btnSellerOrders.Name = "btnSellerOrders";
            this.btnSellerOrders.Size = new System.Drawing.Size(120, 30);
            this.btnSellerOrders.TabIndex = 3;
            this.btnSellerOrders.Text = "Seller Orders";
            this.btnSellerOrders.UseVisualStyleBackColor = true;
            this.btnSellerOrders.Click += new System.EventHandler(this.btnSellerOrders_Click);
            // 
            // Manufacturer_Interaction
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(63)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(692, 390);
            this.Controls.Add(this.btnSellerOrders);
            this.Controls.Add(this.btnMyInventory);
            this.Controls.Add(this.grpPlaceOrder);
            this.Controls.Add(this.grpCheckStock);
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.Name = "Manufacturer_Interaction";
            this.Text = "Manufacturer UI";
            this.Load += new System.EventHandler(this.Manufacturer_Interaction_Load);
            this.grpCheckStock.ResumeLayout(false);
            this.grpCheckStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStockCheck)).EndInit();
            this.grpPlaceOrder.ResumeLayout(false);
            this.grpPlaceOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
