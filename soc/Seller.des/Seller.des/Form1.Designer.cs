using System.Windows.Forms;

namespace Seller.des
{
    partial class MyStock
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
            this.btnRefreshMyStock = new System.Windows.Forms.Button();
            this.dgvMyStock = new System.Windows.Forms.DataGridView();
            this.btnDistributorInteraction = new System.Windows.Forms.Button();
            this.btnNewOrderForm = new System.Windows.Forms.Button();
            this.panelSidePanel = new System.Windows.Forms.Panel();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyStock)).BeginInit();
            this.panelSidePanel.SuspendLayout();
            this.panelDesktop.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRefreshMyStock
            // 
            this.btnRefreshMyStock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnRefreshMyStock.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnRefreshMyStock.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshMyStock.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnRefreshMyStock.Location = new System.Drawing.Point(580, 21);
            this.btnRefreshMyStock.Name = "btnRefreshMyStock";
            this.btnRefreshMyStock.Size = new System.Drawing.Size(137, 36);
            this.btnRefreshMyStock.TabIndex = 0;
            this.btnRefreshMyStock.Text = "Refresh";
            this.btnRefreshMyStock.UseVisualStyleBackColor = true;
            this.btnRefreshMyStock.Click += new System.EventHandler(this.BtnRefreshMyStock_Click);
            // 
            // dgvMyStock
            // 
            this.dgvMyStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMyStock.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(45)))), ((int)(((byte)(86)))));
            this.dgvMyStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMyStock.Location = new System.Drawing.Point(18, 77);
            this.dgvMyStock.Name = "dgvMyStock";
            this.dgvMyStock.RowHeadersWidth = 51;
            this.dgvMyStock.RowTemplate.Height = 24;
            this.dgvMyStock.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMyStock.Size = new System.Drawing.Size(699, 489);
            this.dgvMyStock.TabIndex = 1;
            this.dgvMyStock.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMyStock_CellContentClick);
            // 
            // btnDistributorInteraction
            // 
            this.btnDistributorInteraction.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDistributorInteraction.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnDistributorInteraction.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnDistributorInteraction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDistributorInteraction.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnDistributorInteraction.Location = new System.Drawing.Point(0, 0);
            this.btnDistributorInteraction.Name = "btnDistributorInteraction";
            this.btnDistributorInteraction.Size = new System.Drawing.Size(200, 56);
            this.btnDistributorInteraction.TabIndex = 3;
            this.btnDistributorInteraction.Text = "Distributor UI";
            this.btnDistributorInteraction.UseVisualStyleBackColor = true;
            this.btnDistributorInteraction.Click += new System.EventHandler(this.BtnDistributorInteraction_Click);
            // 
            // btnNewOrderForm
            // 
            this.btnNewOrderForm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnNewOrderForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(83)))), ((int)(((byte)(255)))));
            this.btnNewOrderForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewOrderForm.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnNewOrderForm.Location = new System.Drawing.Point(0, 55);
            this.btnNewOrderForm.Name = "btnNewOrderForm";
            this.btnNewOrderForm.Size = new System.Drawing.Size(200, 56);
            this.btnNewOrderForm.TabIndex = 4;
            this.btnNewOrderForm.Text = "New order Form";
            this.btnNewOrderForm.UseVisualStyleBackColor = true;
            this.btnNewOrderForm.Click += new System.EventHandler(this.btClickNewOrderForm);
            // 
            // panelSidePanel
            // 
            this.panelSidePanel.Controls.Add(this.btnDistributorInteraction);
            this.panelSidePanel.Controls.Add(this.btnNewOrderForm);
            this.panelSidePanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidePanel.Location = new System.Drawing.Point(0, 0);
            this.panelSidePanel.Name = "panelSidePanel";
            this.panelSidePanel.Size = new System.Drawing.Size(200, 578);
            this.panelSidePanel.TabIndex = 5;
            // 
            // panelDesktop
            // 
            this.panelDesktop.Controls.Add(this.label1);
            this.panelDesktop.Controls.Add(this.btnRefreshMyStock);
            this.panelDesktop.Controls.Add(this.dgvMyStock);
            this.panelDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktop.Location = new System.Drawing.Point(200, 0);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(740, 578);
            this.panelDesktop.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.label1.Location = new System.Drawing.Point(30, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Blanket List";
            // 
            // MyStock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(28)))), ((int)(((byte)(63)))));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(940, 578);
            this.Controls.Add(this.panelDesktop);
            this.Controls.Add(this.panelSidePanel);
            this.Name = "MyStock";
            this.Text = "My Stock";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyStock)).EndInit();
            this.panelSidePanel.ResumeLayout(false);
            this.panelDesktop.ResumeLayout(false);
            this.panelDesktop.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnRefreshMyStock;
        private System.Windows.Forms.DataGridView dgvMyStock;
        private System.Windows.Forms.Button btnDistributorInteraction;
        private Button btnNewOrderForm;
        private Panel panelSidePanel;
        private Panel panelDesktop;
        private Label label1;
    }
    namespace Seller.des
    {
        partial class Form1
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
                this.btnRefreshMyStock = new System.Windows.Forms.Button();
                this.dgvMyStock = new System.Windows.Forms.DataGridView();
                this.btnDistributorInteraction = new System.Windows.Forms.Button();
                ((System.ComponentModel.ISupportInitialize)(this.dgvMyStock)).BeginInit();
                this.SuspendLayout();
                // 
                // btnRefreshMyStock
                // 
                this.btnRefreshMyStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                this.btnRefreshMyStock.Location = new System.Drawing.Point(12, 12);
                this.btnRefreshMyStock.Name = "btnRefreshMyStock";
                this.btnRefreshMyStock.Size = new System.Drawing.Size(140, 30);
                this.btnRefreshMyStock.TabIndex = 0;
                this.btnRefreshMyStock.Text = "Refresh My Stock";
                this.btnRefreshMyStock.UseVisualStyleBackColor = true;
                this.btnRefreshMyStock.Click += new System.EventHandler(this.btnRefreshMyStock_Click);
                // 
                // dgvMyStock
                // 
                this.dgvMyStock.AllowUserToAddRows = false;
                this.dgvMyStock.AllowUserToDeleteRows = false;
                this.dgvMyStock.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
                this.dgvMyStock.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
                this.dgvMyStock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                this.dgvMyStock.Location = new System.Drawing.Point(12, 48);
                this.dgvMyStock.Name = "dgvMyStock";
                this.dgvMyStock.ReadOnly = true;
                this.dgvMyStock.Size = new System.Drawing.Size(560, 273);
                this.dgvMyStock.TabIndex = 1;
                // 
                // btnDistributorInteraction
                // 
                this.btnDistributorInteraction.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
                this.btnDistributorInteraction.Location = new System.Drawing.Point(12, 327);
                this.btnDistributorInteraction.Name = "btnDistributorInteraction";
                this.btnDistributorInteraction.Size = new System.Drawing.Size(140, 23);
                this.btnDistributorInteraction.TabIndex = 3;
                this.btnDistributorInteraction.Text = "Distributor Interaction";
                this.btnDistributorInteraction.UseVisualStyleBackColor = true;
                this.btnDistributorInteraction.Click += new System.EventHandler(this.btnDistributorInteraction_Click);
                // 
                // Form1
                // 
                this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
                this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
                this.ClientSize = new System.Drawing.Size(584, 362);
                this.Controls.Add(this.btnDistributorInteraction);
                this.Controls.Add(this.dgvMyStock);
                this.Controls.Add(this.btnRefreshMyStock);
                this.MinimumSize = new System.Drawing.Size(400, 300);
                this.Name = "Form1";
                this.Text = "Seller Dashboard";
                ((System.ComponentModel.ISupportInitialize)(this.dgvMyStock)).EndInit();
                this.ResumeLayout(false);
            }

            #endregion

            private System.Windows.Forms.Button btnRefreshMyStock;
            private System.Windows.Forms.DataGridView dgvMyStock;
            private System.Windows.Forms.Button btnDistributorInteraction;
        }
    }
}
