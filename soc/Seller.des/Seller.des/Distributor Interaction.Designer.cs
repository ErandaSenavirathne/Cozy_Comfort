using System.Windows.Forms;

namespace SellerDashboard
{
    partial class Distributor_Interaction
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
        private Label lblCheckStockBlanketId;
        private TextBox txtCheckStockBlanketId;
        private Button btnCheckStock;
        private DataGridView dgvCheckStockResult;
        private Label lblPlaceOrderBlanketId;
        private TextBox txtPlaceOrderBlanketId;
        private Label lblQuantity;
        private NumericUpDown numQuantity;
        private Button btnPlaceOrder;
        private DataGridView dgvOrdersHistory;

        private void InitializeComponent()
        {
            this.dgvCheckStockResult = new System.Windows.Forms.DataGridView();
            this.btnCheckStock = new System.Windows.Forms.Button();
            this.txtCheckStockBlanketId = new System.Windows.Forms.TextBox();
            this.lblCheckStockBlanketId = new System.Windows.Forms.Label();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtPlaceOrderBlanketId = new System.Windows.Forms.TextBox();
            this.lblPlaceOrderBlanketId = new System.Windows.Forms.Label();
            this.dgvOrdersHistory = new System.Windows.Forms.DataGridView();
            this.btnNewOrderForm = new System.Windows.Forms.Button();
            this.btnMyStock = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckStockResult)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdersHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCheckStockResult
            // 
            this.dgvCheckStockResult.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.dgvCheckStockResult.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckStockResult.Location = new System.Drawing.Point(43, 318);
            this.dgvCheckStockResult.Name = "dgvCheckStockResult";
            this.dgvCheckStockResult.RowHeadersWidth = 51;
            this.dgvCheckStockResult.Size = new System.Drawing.Size(235, 100);
            this.dgvCheckStockResult.TabIndex = 0;
            // 
            // btnCheckStock
            // 
            this.btnCheckStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnCheckStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnCheckStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckStock.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnCheckStock.Location = new System.Drawing.Point(158, 266);
            this.btnCheckStock.Name = "btnCheckStock";
            this.btnCheckStock.Size = new System.Drawing.Size(120, 28);
            this.btnCheckStock.TabIndex = 1;
            this.btnCheckStock.Text = "Check Stock";
            this.btnCheckStock.Click += new System.EventHandler(this.BtnCheckStock_Click);
            // 
            // txtCheckStockBlanketId
            // 
            this.txtCheckStockBlanketId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.txtCheckStockBlanketId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCheckStockBlanketId.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtCheckStockBlanketId.Location = new System.Drawing.Point(132, 238);
            this.txtCheckStockBlanketId.Name = "txtCheckStockBlanketId";
            this.txtCheckStockBlanketId.Size = new System.Drawing.Size(146, 22);
            this.txtCheckStockBlanketId.TabIndex = 2;
            // 
            // lblCheckStockBlanketId
            // 
            this.lblCheckStockBlanketId.AutoSize = true;
            this.lblCheckStockBlanketId.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblCheckStockBlanketId.Location = new System.Drawing.Point(40, 241);
            this.lblCheckStockBlanketId.Name = "lblCheckStockBlanketId";
            this.lblCheckStockBlanketId.Size = new System.Drawing.Size(71, 16);
            this.lblCheckStockBlanketId.TabIndex = 3;
            this.lblCheckStockBlanketId.Text = "Blanket ID:";
            // 
            // btnPlaceOrder
            // 
            this.btnPlaceOrder.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnPlaceOrder.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnPlaceOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlaceOrder.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnPlaceOrder.Location = new System.Drawing.Point(159, 128);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(120, 28);
            this.btnPlaceOrder.TabIndex = 0;
            this.btnPlaceOrder.Text = "Place Order";
            this.btnPlaceOrder.Click += new System.EventHandler(this.BtnPlaceOrder_Click);
            // 
            // numQuantity
            // 
            this.numQuantity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.numQuantity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numQuantity.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.numQuantity.Location = new System.Drawing.Point(133, 95);
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(146, 22);
            this.numQuantity.TabIndex = 1;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblQuantity.Location = new System.Drawing.Point(31, 97);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(58, 16);
            this.lblQuantity.TabIndex = 2;
            this.lblQuantity.Text = "Quantity:";
            // 
            // txtPlaceOrderBlanketId
            // 
            this.txtPlaceOrderBlanketId.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.txtPlaceOrderBlanketId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlaceOrderBlanketId.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.txtPlaceOrderBlanketId.Location = new System.Drawing.Point(133, 66);
            this.txtPlaceOrderBlanketId.Name = "txtPlaceOrderBlanketId";
            this.txtPlaceOrderBlanketId.Size = new System.Drawing.Size(146, 22);
            this.txtPlaceOrderBlanketId.TabIndex = 3;
            // 
            // lblPlaceOrderBlanketId
            // 
            this.lblPlaceOrderBlanketId.AutoSize = true;
            this.lblPlaceOrderBlanketId.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblPlaceOrderBlanketId.Location = new System.Drawing.Point(31, 69);
            this.lblPlaceOrderBlanketId.Name = "lblPlaceOrderBlanketId";
            this.lblPlaceOrderBlanketId.Size = new System.Drawing.Size(71, 16);
            this.lblPlaceOrderBlanketId.TabIndex = 4;
            this.lblPlaceOrderBlanketId.Text = "Blanket ID:";
            // 
            // dgvOrdersHistory
            // 
            this.dgvOrdersHistory.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.dgvOrdersHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOrdersHistory.Location = new System.Drawing.Point(43, 481);
            this.dgvOrdersHistory.Name = "dgvOrdersHistory";
            this.dgvOrdersHistory.RowHeadersWidth = 51;
            this.dgvOrdersHistory.Size = new System.Drawing.Size(336, 179);
            this.dgvOrdersHistory.TabIndex = 0;
            this.dgvOrdersHistory.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvOrdersHistory_CellContentClick);
            // 
            // btnNewOrderForm
            // 
            this.btnNewOrderForm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnNewOrderForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnNewOrderForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewOrderForm.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnNewOrderForm.Location = new System.Drawing.Point(305, 430);
            this.btnNewOrderForm.Name = "btnNewOrderForm";
            this.btnNewOrderForm.Size = new System.Drawing.Size(120, 32);
            this.btnNewOrderForm.TabIndex = 4;
            this.btnNewOrderForm.Text = "New Order Form";
            this.btnNewOrderForm.UseVisualStyleBackColor = true;
            this.btnNewOrderForm.Visible = false;
            this.btnNewOrderForm.Click += new System.EventHandler(this.btClickbtnNewOrderForm);
            // 
            // btnMyStock
            // 
            this.btnMyStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnMyStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnMyStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyStock.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnMyStock.Location = new System.Drawing.Point(305, 377);
            this.btnMyStock.Name = "btnMyStock";
            this.btnMyStock.Size = new System.Drawing.Size(120, 28);
            this.btnMyStock.TabIndex = 0;
            this.btnMyStock.Text = "My Stock";
            this.btnMyStock.Visible = false;
            this.btnMyStock.Click += new System.EventHandler(this.BtnMyStock_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(37, 446);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 32);
            this.label1.TabIndex = 5;
            this.label1.Text = "Order History";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label2.Location = new System.Drawing.Point(28, 187);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(309, 32);
            this.label2.TabIndex = 6;
            this.label2.Text = "Check Distributor Stock";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label3.Location = new System.Drawing.Point(22, 18);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(366, 32);
            this.label3.TabIndex = 7;
            this.label3.Text = "Place Order With Distributor";
            // 
            // Distributor_Interaction
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(26)))), ((int)(((byte)(63)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(455, 702);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnPlaceOrder);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.txtCheckStockBlanketId);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblCheckStockBlanketId);
            this.Controls.Add(this.txtPlaceOrderBlanketId);
            this.Controls.Add(this.btnCheckStock);
            this.Controls.Add(this.lblPlaceOrderBlanketId);
            this.Controls.Add(this.dgvCheckStockResult);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvOrdersHistory);
            this.Controls.Add(this.btnNewOrderForm);
            this.Controls.Add(this.btnMyStock);
            this.Name = "Distributor_Interaction";
            this.Text = "Distributor Interaction";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckStockResult)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrdersHistory)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion

        private Button btnNewOrderForm;
        private Button btnMyStock;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
