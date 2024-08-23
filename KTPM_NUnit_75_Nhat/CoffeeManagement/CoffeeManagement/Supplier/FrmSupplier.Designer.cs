namespace CoffeeManagement.Supplier
{
    partial class FrmSupplier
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnAddSupplier_75_Nhat = new System.Windows.Forms.Button();
            this.btnDelete_75_Nhat = new System.Windows.Forms.Button();
            this.btnUpdate_75_Nhat = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgrSupplier_75_Nhat = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgrSupplier_75_Nhat)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.dgrSupplier_75_Nhat);
            this.panel1.Location = new System.Drawing.Point(12, 57);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(776, 381);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LemonChiffon;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.label1.Size = new System.Drawing.Size(158, 47);
            this.label1.TabIndex = 1;
            this.label1.Text = "SUPPLIER";
            // 
            // btnAddSupplier_75_Nhat
            // 
            this.btnAddSupplier_75_Nhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSupplier_75_Nhat.Location = new System.Drawing.Point(188, 13);
            this.btnAddSupplier_75_Nhat.Name = "btnAddSupplier_75_Nhat";
            this.btnAddSupplier_75_Nhat.Size = new System.Drawing.Size(41, 38);
            this.btnAddSupplier_75_Nhat.TabIndex = 2;
            this.btnAddSupplier_75_Nhat.Text = "+";
            this.btnAddSupplier_75_Nhat.UseVisualStyleBackColor = true;
            this.btnAddSupplier_75_Nhat.Click += new System.EventHandler(this.btnAddSupplier_75_Nhat_Click);
            // 
            // btnDelete_75_Nhat
            // 
            this.btnDelete_75_Nhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete_75_Nhat.Location = new System.Drawing.Point(235, 13);
            this.btnDelete_75_Nhat.Name = "btnDelete_75_Nhat";
            this.btnDelete_75_Nhat.Size = new System.Drawing.Size(41, 38);
            this.btnDelete_75_Nhat.TabIndex = 3;
            this.btnDelete_75_Nhat.Text = "-";
            this.btnDelete_75_Nhat.UseVisualStyleBackColor = true;
            this.btnDelete_75_Nhat.Click += new System.EventHandler(this.btnDelete_75_Nhat_Click);
            // 
            // btnUpdate_75_Nhat
            // 
            this.btnUpdate_75_Nhat.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate_75_Nhat.Location = new System.Drawing.Point(282, 12);
            this.btnUpdate_75_Nhat.Name = "btnUpdate_75_Nhat";
            this.btnUpdate_75_Nhat.Size = new System.Drawing.Size(80, 39);
            this.btnUpdate_75_Nhat.TabIndex = 4;
            this.btnUpdate_75_Nhat.Text = "Update";
            this.btnUpdate_75_Nhat.UseVisualStyleBackColor = true;
            this.btnUpdate_75_Nhat.Click += new System.EventHandler(this.btnUpdate_75_Nhat_Click);
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(12, 57);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(776, 381);
            this.panel2.TabIndex = 1;
            // 
            // dgrSupplier_75_Nhat
            // 
            this.dgrSupplier_75_Nhat.AllowUserToAddRows = false;
            this.dgrSupplier_75_Nhat.AllowUserToDeleteRows = false;
            this.dgrSupplier_75_Nhat.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgrSupplier_75_Nhat.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgrSupplier_75_Nhat.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dgrSupplier_75_Nhat.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgrSupplier_75_Nhat.Location = new System.Drawing.Point(0, 0);
            this.dgrSupplier_75_Nhat.Name = "dgrSupplier_75_Nhat";
            this.dgrSupplier_75_Nhat.ReadOnly = true;
            this.dgrSupplier_75_Nhat.RowHeadersWidth = 51;
            this.dgrSupplier_75_Nhat.RowTemplate.Height = 24;
            this.dgrSupplier_75_Nhat.Size = new System.Drawing.Size(776, 381);
            this.dgrSupplier_75_Nhat.TabIndex = 3;
            // 
            // FrmSupplier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.OldLace;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnUpdate_75_Nhat);
            this.Controls.Add(this.btnDelete_75_Nhat);
            this.Controls.Add(this.btnAddSupplier_75_Nhat);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "FrmSupplier";
            this.Text = "FrmSupplier";
            this.Load += new System.EventHandler(this.FrmSupplier_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgrSupplier_75_Nhat)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddSupplier_75_Nhat;
        private System.Windows.Forms.Button btnDelete_75_Nhat;
        private System.Windows.Forms.Button btnUpdate_75_Nhat;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgrSupplier_75_Nhat;
    }
}