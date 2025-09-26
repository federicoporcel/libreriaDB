namespace Taller_II_Final
{
    partial class ModificarProducto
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
            this.gBModificarUsuario = new System.Windows.Forms.GroupBox();
            this.filtrarTB = new System.Windows.Forms.TextBox();
            this.filtrarLabel = new System.Windows.Forms.Label();
            this.nUDStock = new System.Windows.Forms.NumericUpDown();
            this.nUDPrecioCompra = new System.Windows.Forms.NumericUpDown();
            this.nUDPrecioVenta = new System.Windows.Forms.NumericUpDown();
            this.precioVentaLabel = new System.Windows.Forms.Label();
            this.modificarButton = new System.Windows.Forms.Button();
            this.descripcionTB = new System.Windows.Forms.TextBox();
            this.nombreProductoTB = new System.Windows.Forms.TextBox();
            this.descripcionLabel = new System.Windows.Forms.Label();
            this.stockLabel = new System.Windows.Forms.Label();
            this.precioCompraLabel = new System.Windows.Forms.Label();
            this.nombreProductoLabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dGVProductos = new System.Windows.Forms.DataGridView();
            this.gBModificarUsuario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDPrecioCompra)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDPrecioVenta)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).BeginInit();
            this.SuspendLayout();
            // 
            // gBModificarUsuario
            // 
            this.gBModificarUsuario.Controls.Add(this.filtrarTB);
            this.gBModificarUsuario.Controls.Add(this.filtrarLabel);
            this.gBModificarUsuario.Controls.Add(this.nUDStock);
            this.gBModificarUsuario.Controls.Add(this.nUDPrecioCompra);
            this.gBModificarUsuario.Controls.Add(this.nUDPrecioVenta);
            this.gBModificarUsuario.Controls.Add(this.precioVentaLabel);
            this.gBModificarUsuario.Controls.Add(this.modificarButton);
            this.gBModificarUsuario.Controls.Add(this.descripcionTB);
            this.gBModificarUsuario.Controls.Add(this.nombreProductoTB);
            this.gBModificarUsuario.Controls.Add(this.descripcionLabel);
            this.gBModificarUsuario.Controls.Add(this.stockLabel);
            this.gBModificarUsuario.Controls.Add(this.precioCompraLabel);
            this.gBModificarUsuario.Controls.Add(this.nombreProductoLabel);
            this.gBModificarUsuario.Location = new System.Drawing.Point(11, 14);
            this.gBModificarUsuario.Name = "gBModificarUsuario";
            this.gBModificarUsuario.Size = new System.Drawing.Size(778, 266);
            this.gBModificarUsuario.TabIndex = 16;
            this.gBModificarUsuario.TabStop = false;
            // 
            // filtrarTB
            // 
            this.filtrarTB.Location = new System.Drawing.Point(146, 235);
            this.filtrarTB.Name = "filtrarTB";
            this.filtrarTB.Size = new System.Drawing.Size(594, 20);
            this.filtrarTB.TabIndex = 27;
            this.filtrarTB.Tag = "";
            this.filtrarTB.TextChanged += new System.EventHandler(this.filtrarTB_TextChanged);
            // 
            // filtrarLabel
            // 
            this.filtrarLabel.AutoSize = true;
            this.filtrarLabel.Location = new System.Drawing.Point(30, 238);
            this.filtrarLabel.Name = "filtrarLabel";
            this.filtrarLabel.Size = new System.Drawing.Size(91, 13);
            this.filtrarLabel.TabIndex = 26;
            this.filtrarLabel.Text = "Filtrar Por Nombre";
            // 
            // nUDStock
            // 
            this.nUDStock.Location = new System.Drawing.Point(131, 193);
            this.nUDStock.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.nUDStock.Name = "nUDStock";
            this.nUDStock.Size = new System.Drawing.Size(120, 20);
            this.nUDStock.TabIndex = 25;
            // 
            // nUDPrecioCompra
            // 
            this.nUDPrecioCompra.Location = new System.Drawing.Point(128, 148);
            this.nUDPrecioCompra.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nUDPrecioCompra.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUDPrecioCompra.Name = "nUDPrecioCompra";
            this.nUDPrecioCompra.Size = new System.Drawing.Size(120, 20);
            this.nUDPrecioCompra.TabIndex = 24;
            this.nUDPrecioCompra.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nUDPrecioVenta
            // 
            this.nUDPrecioVenta.Location = new System.Drawing.Point(512, 148);
            this.nUDPrecioVenta.Maximum = new decimal(new int[] {
            10000000,
            0,
            0,
            0});
            this.nUDPrecioVenta.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUDPrecioVenta.Name = "nUDPrecioVenta";
            this.nUDPrecioVenta.Size = new System.Drawing.Size(120, 20);
            this.nUDPrecioVenta.TabIndex = 23;
            this.nUDPrecioVenta.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // precioVentaLabel
            // 
            this.precioVentaLabel.AutoSize = true;
            this.precioVentaLabel.Location = new System.Drawing.Point(401, 155);
            this.precioVentaLabel.Name = "precioVentaLabel";
            this.precioVentaLabel.Size = new System.Drawing.Size(68, 13);
            this.precioVentaLabel.TabIndex = 22;
            this.precioVentaLabel.Text = "Precio Venta";
            // 
            // modificarButton
            // 
            this.modificarButton.Enabled = false;
            this.modificarButton.Location = new System.Drawing.Point(512, 197);
            this.modificarButton.Name = "modificarButton";
            this.modificarButton.Size = new System.Drawing.Size(103, 23);
            this.modificarButton.TabIndex = 21;
            this.modificarButton.Text = "Modificar";
            this.modificarButton.UseCompatibleTextRendering = true;
            this.modificarButton.UseVisualStyleBackColor = true;
            this.modificarButton.Visible = false;
            this.modificarButton.Click += new System.EventHandler(this.modificarButton_Click);
            // 
            // descripcionTB
            // 
            this.descripcionTB.Location = new System.Drawing.Point(128, 102);
            this.descripcionTB.Name = "descripcionTB";
            this.descripcionTB.Size = new System.Drawing.Size(594, 20);
            this.descripcionTB.TabIndex = 18;
            this.descripcionTB.Tag = "@email";
            // 
            // nombreProductoTB
            // 
            this.nombreProductoTB.Location = new System.Drawing.Point(128, 38);
            this.nombreProductoTB.Name = "nombreProductoTB";
            this.nombreProductoTB.Size = new System.Drawing.Size(100, 20);
            this.nombreProductoTB.TabIndex = 17;
            this.nombreProductoTB.Tag = "@nomYApe";
            // 
            // descripcionLabel
            // 
            this.descripcionLabel.AutoSize = true;
            this.descripcionLabel.Location = new System.Drawing.Point(30, 105);
            this.descripcionLabel.Name = "descripcionLabel";
            this.descripcionLabel.Size = new System.Drawing.Size(63, 13);
            this.descripcionLabel.TabIndex = 16;
            this.descripcionLabel.Text = "Descripcion";
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(40, 195);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(35, 13);
            this.stockLabel.TabIndex = 15;
            this.stockLabel.Text = "Stock";
            // 
            // precioCompraLabel
            // 
            this.precioCompraLabel.AutoSize = true;
            this.precioCompraLabel.Location = new System.Drawing.Point(22, 148);
            this.precioCompraLabel.Name = "precioCompraLabel";
            this.precioCompraLabel.Size = new System.Drawing.Size(76, 13);
            this.precioCompraLabel.TabIndex = 14;
            this.precioCompraLabel.Text = "Precio Compra";
            // 
            // nombreProductoLabel
            // 
            this.nombreProductoLabel.AutoSize = true;
            this.nombreProductoLabel.Location = new System.Drawing.Point(30, 38);
            this.nombreProductoLabel.Name = "nombreProductoLabel";
            this.nombreProductoLabel.Size = new System.Drawing.Size(90, 13);
            this.nombreProductoLabel.TabIndex = 13;
            this.nombreProductoLabel.Text = "Nombre Producto";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(588, 252);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 15;
            this.label1.Text = "label1";
            // 
            // dGVProductos
            // 
            this.dGVProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVProductos.Location = new System.Drawing.Point(40, 286);
            this.dGVProductos.Name = "dGVProductos";
            this.dGVProductos.ReadOnly = true;
            this.dGVProductos.Size = new System.Drawing.Size(681, 150);
            this.dGVProductos.TabIndex = 14;
            this.dGVProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVProductos_CellContentClick);
            // 
            // ModificarProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gBModificarUsuario);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dGVProductos);
            this.Name = "ModificarProducto";
            this.Text = "Modificar Producto";
            this.Load += new System.EventHandler(this.ModificarProducto_Load);
            this.gBModificarUsuario.ResumeLayout(false);
            this.gBModificarUsuario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nUDStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDPrecioCompra)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUDPrecioVenta)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gBModificarUsuario;
        private System.Windows.Forms.Button modificarButton;
        private System.Windows.Forms.TextBox descripcionTB;
        private System.Windows.Forms.TextBox nombreProductoTB;
        private System.Windows.Forms.Label descripcionLabel;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.Label precioCompraLabel;
        private System.Windows.Forms.Label nombreProductoLabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dGVProductos;
        private System.Windows.Forms.Label precioVentaLabel;
        private System.Windows.Forms.NumericUpDown nUDStock;
        private System.Windows.Forms.NumericUpDown nUDPrecioCompra;
        private System.Windows.Forms.NumericUpDown nUDPrecioVenta;
        private System.Windows.Forms.TextBox filtrarTB;
        private System.Windows.Forms.Label filtrarLabel;
    }
}