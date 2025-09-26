
namespace Taller_II_Final
{
    partial class EfectuarVenta
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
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
        private void InitializeComponent() {
            this.dGVProductos = new System.Windows.Forms.DataGridView();
            this.lMetodoDePago = new System.Windows.Forms.Label();
            this.cBMetodosDePago = new System.Windows.Forms.ComboBox();
            this.efectuarVentaButton = new System.Windows.Forms.Button();
            this.dGVVenta = new System.Windows.Forms.DataGridView();
            this.IDInvisible = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NombreProducto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalLabel = new System.Windows.Forms.Label();
            this.sumaTotalLabel = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.nomYApeTB = new System.Windows.Forms.TextBox();
            this.nomYApeLabel = new System.Windows.Forms.Label();
            this.testb = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVVenta)).BeginInit();
            this.SuspendLayout();
            // 
            // dGVProductos
            // 
            this.dGVProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVProductos.Location = new System.Drawing.Point(55, 81);
            this.dGVProductos.Margin = new System.Windows.Forms.Padding(2);
            this.dGVProductos.Name = "dGVProductos";
            this.dGVProductos.ReadOnly = true;
            this.dGVProductos.RowHeadersWidth = 51;
            this.dGVProductos.RowTemplate.Height = 24;
            this.dGVProductos.Size = new System.Drawing.Size(578, 122);
            this.dGVProductos.TabIndex = 0;
            this.dGVProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVProductos_CellContentClick);
            // 
            // lMetodoDePago
            // 
            this.lMetodoDePago.AutoSize = true;
            this.lMetodoDePago.Location = new System.Drawing.Point(382, 24);
            this.lMetodoDePago.Name = "lMetodoDePago";
            this.lMetodoDePago.Size = new System.Drawing.Size(86, 13);
            this.lMetodoDePago.TabIndex = 2;
            this.lMetodoDePago.Text = "Método de Pago";
            // 
            // cBMetodosDePago
            // 
            this.cBMetodosDePago.FormattingEnabled = true;
            this.cBMetodosDePago.Location = new System.Drawing.Point(474, 24);
            this.cBMetodosDePago.Name = "cBMetodosDePago";
            this.cBMetodosDePago.Size = new System.Drawing.Size(121, 21);
            this.cBMetodosDePago.TabIndex = 4;
            this.cBMetodosDePago.SelectedIndexChanged += new System.EventHandler(this.cBMetodosDePago_SelectedIndexChanged);
            // 
            // efectuarVentaButton
            // 
            this.efectuarVentaButton.Location = new System.Drawing.Point(256, 488);
            this.efectuarVentaButton.Name = "efectuarVentaButton";
            this.efectuarVentaButton.Size = new System.Drawing.Size(144, 23);
            this.efectuarVentaButton.TabIndex = 5;
            this.efectuarVentaButton.Text = "Efectuar Venta";
            this.efectuarVentaButton.UseVisualStyleBackColor = true;
            this.efectuarVentaButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // dGVVenta
            // 
            this.dGVVenta.AllowUserToAddRows = false;
            this.dGVVenta.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVVenta.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.IDInvisible,
            this.NombreProducto,
            this.Precio,
            this.Stock,
            this.Column5,
            this.Column6,
            this.Column7,
            this.Column8,
            this.Column9});
            this.dGVVenta.Location = new System.Drawing.Point(55, 255);
            this.dGVVenta.Margin = new System.Windows.Forms.Padding(2);
            this.dGVVenta.Name = "dGVVenta";
            this.dGVVenta.ReadOnly = true;
            this.dGVVenta.RowHeadersWidth = 51;
            this.dGVVenta.RowTemplate.Height = 24;
            this.dGVVenta.Size = new System.Drawing.Size(578, 122);
            this.dGVVenta.TabIndex = 6;
            this.dGVVenta.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVVenta_CellContentClick);
            // 
            // IDInvisible
            // 
            this.IDInvisible.HeaderText = "Id";
            this.IDInvisible.Name = "IDInvisible";
            this.IDInvisible.ReadOnly = true;
            // 
            // NombreProducto
            // 
            this.NombreProducto.HeaderText = "Nombre";
            this.NombreProducto.Name = "NombreProducto";
            this.NombreProducto.ReadOnly = true;
            // 
            // Precio
            // 
            this.Precio.HeaderText = "Precio";
            this.Precio.Name = "Precio";
            this.Precio.ReadOnly = true;
            // 
            // Stock
            // 
            this.Stock.HeaderText = "Stock";
            this.Stock.Name = "Stock";
            this.Stock.ReadOnly = true;
            this.Stock.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Column5";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "Column6";
            this.Column6.Name = "Column6";
            this.Column6.ReadOnly = true;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "Column7";
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "Column8";
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Column9";
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            // 
            // totalLabel
            // 
            this.totalLabel.AutoSize = true;
            this.totalLabel.Location = new System.Drawing.Point(64, 439);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(37, 13);
            this.totalLabel.TabIndex = 7;
            this.totalLabel.Text = "Total: ";
            // 
            // sumaTotalLabel
            // 
            this.sumaTotalLabel.AutoSize = true;
            this.sumaTotalLabel.Location = new System.Drawing.Point(125, 439);
            this.sumaTotalLabel.Name = "sumaTotalLabel";
            this.sumaTotalLabel.Size = new System.Drawing.Size(37, 13);
            this.sumaTotalLabel.TabIndex = 8;
            this.sumaTotalLabel.Text = "$ 0.00";
            // 
            // cancelButton
            // 
            this.cancelButton.Location = new System.Drawing.Point(543, 488);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 10;
            this.cancelButton.Text = "Cancelar";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // nomYApeTB
            // 
            this.nomYApeTB.Location = new System.Drawing.Point(533, 432);
            this.nomYApeTB.Name = "nomYApeTB";
            this.nomYApeTB.Size = new System.Drawing.Size(100, 20);
            this.nomYApeTB.TabIndex = 11;
            // 
            // nomYApeLabel
            // 
            this.nomYApeLabel.AutoSize = true;
            this.nomYApeLabel.Location = new System.Drawing.Point(433, 435);
            this.nomYApeLabel.Name = "nomYApeLabel";
            this.nomYApeLabel.Size = new System.Drawing.Size(79, 13);
            this.nomYApeLabel.TabIndex = 12;
            this.nomYApeLabel.Text = "Nombre Cliente";
            // 
            // testb
            // 
            this.testb.Enabled = false;
            this.testb.Location = new System.Drawing.Point(170, 21);
            this.testb.Name = "testb";
            this.testb.Size = new System.Drawing.Size(75, 23);
            this.testb.TabIndex = 13;
            this.testb.Text = "button1";
            this.testb.UseVisualStyleBackColor = true;
            this.testb.Visible = false;
            this.testb.Click += new System.EventHandler(this.testb_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(301, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 14;
            this.label1.Text = "Productos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(301, 231);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 15;
            this.label2.Text = "Venta";
            // 
            // EfectuarVenta
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(701, 534);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.testb);
            this.Controls.Add(this.nomYApeLabel);
            this.Controls.Add(this.nomYApeTB);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.sumaTotalLabel);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.dGVVenta);
            this.Controls.Add(this.efectuarVentaButton);
            this.Controls.Add(this.cBMetodosDePago);
            this.Controls.Add(this.lMetodoDePago);
            this.Controls.Add(this.dGVProductos);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "EfectuarVenta";
            this.Text = "Efectuar Venta";
            this.Load += new System.EventHandler(this.EfectuarVenta_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVVenta)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVProductos;
        private System.Windows.Forms.Label lMetodoDePago;
        private System.Windows.Forms.ComboBox cBMetodosDePago;
        private System.Windows.Forms.Button efectuarVentaButton;
        private System.Windows.Forms.DataGridView dGVVenta;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label sumaTotalLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn IDInvisible;
        private System.Windows.Forms.DataGridViewTextBoxColumn NombreProducto;
        private System.Windows.Forms.DataGridViewTextBoxColumn Precio;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stock;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.TextBox nomYApeTB;
        private System.Windows.Forms.Label nomYApeLabel;
        private System.Windows.Forms.Button testb;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}