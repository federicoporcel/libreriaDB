namespace Taller_II_Final
{
    partial class EliminarProducto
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
            this.eliminarButton = new System.Windows.Forms.Button();
            this.idLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.nombreProductoLabel = new System.Windows.Forms.Label();
            this.dGVProductos = new System.Windows.Forms.DataGridView();
            this.filterLabel = new System.Windows.Forms.Label();
            this.filtrarTB = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).BeginInit();
            this.SuspendLayout();
            // 
            // eliminarButton
            // 
            this.eliminarButton.Location = new System.Drawing.Point(332, 151);
            this.eliminarButton.Name = "eliminarButton";
            this.eliminarButton.Size = new System.Drawing.Size(104, 33);
            this.eliminarButton.TabIndex = 14;
            this.eliminarButton.Tag = "Eliminar";
            this.eliminarButton.Text = "Eliminar";
            this.eliminarButton.UseVisualStyleBackColor = true;
            this.eliminarButton.Click += new System.EventHandler(this.eliminarButton_Click);
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Location = new System.Drawing.Point(147, 88);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(16, 13);
            this.idLabel.TabIndex = 12;
            this.idLabel.Text = "Id";
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(530, 79);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(35, 13);
            this.stockLabel.TabIndex = 10;
            this.stockLabel.Text = "Stock";
            // 
            // nombreProductoLabel
            // 
            this.nombreProductoLabel.AutoSize = true;
            this.nombreProductoLabel.Location = new System.Drawing.Point(329, 79);
            this.nombreProductoLabel.Name = "nombreProductoLabel";
            this.nombreProductoLabel.Size = new System.Drawing.Size(33, 13);
            this.nombreProductoLabel.TabIndex = 9;
            this.nombreProductoLabel.Text = "Titulo";
            // 
            // dGVProductos
            // 
            this.dGVProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVProductos.Location = new System.Drawing.Point(70, 253);
            this.dGVProductos.Name = "dGVProductos";
            this.dGVProductos.ReadOnly = true;
            this.dGVProductos.Size = new System.Drawing.Size(629, 150);
            this.dGVProductos.TabIndex = 8;
            this.dGVProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVProductos_CellContentClick);
            // 
            // filterLabel
            // 
            this.filterLabel.AutoSize = true;
            this.filterLabel.Location = new System.Drawing.Point(83, 217);
            this.filterLabel.Name = "filterLabel";
            this.filterLabel.Size = new System.Drawing.Size(152, 13);
            this.filterLabel.TabIndex = 29;
            this.filterLabel.Text = "Filtrar Por Nombre de Producto";
            // 
            // filtrarTB
            // 
            this.filtrarTB.Location = new System.Drawing.Point(317, 217);
            this.filtrarTB.Name = "filtrarTB";
            this.filtrarTB.Size = new System.Drawing.Size(382, 20);
            this.filtrarTB.TabIndex = 28;
            this.filtrarTB.Tag = "";
            this.filtrarTB.TextChanged += new System.EventHandler(this.filterTB_TextChanged);
            // 
            // EliminarProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.filterLabel);
            this.Controls.Add(this.filtrarTB);
            this.Controls.Add(this.eliminarButton);
            this.Controls.Add(this.idLabel);
            this.Controls.Add(this.stockLabel);
            this.Controls.Add(this.nombreProductoLabel);
            this.Controls.Add(this.dGVProductos);
            this.Name = "EliminarProducto";
            this.Text = "EliminarProducto";
            this.Load += new System.EventHandler(this.EliminarProducto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button eliminarButton;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Label nombreProductoLabel;
        private System.Windows.Forms.DataGridView dGVProductos;
        private System.Windows.Forms.Label filterLabel;
        private System.Windows.Forms.TextBox filtrarTB;
    }
}