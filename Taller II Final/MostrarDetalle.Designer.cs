namespace Taller_II_Final
{
    partial class MostrarDetalle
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
            this.lBDetalle = new System.Windows.Forms.ListView();
            this.libro = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.precio = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.pdfButton = new System.Windows.Forms.Button();
            this.clienteLabel = new System.Windows.Forms.Label();
            this.fechaLabel = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.sFDDetalle = new System.Windows.Forms.SaveFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.metodoDePagoLabel = new System.Windows.Forms.Label();
            this.metodoDataLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lBDetalle
            // 
            this.lBDetalle.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.libro,
            this.precio});
            this.lBDetalle.FullRowSelect = true;
            this.lBDetalle.HideSelection = false;
            this.lBDetalle.Location = new System.Drawing.Point(189, 168);
            this.lBDetalle.Name = "lBDetalle";
            this.lBDetalle.Size = new System.Drawing.Size(513, 219);
            this.lBDetalle.TabIndex = 0;
            this.lBDetalle.UseCompatibleStateImageBehavior = false;
            this.lBDetalle.View = System.Windows.Forms.View.Details;
            this.lBDetalle.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            // 
            // libro
            // 
            this.libro.Text = "Libro";
            // 
            // precio
            // 
            this.precio.Text = "Precio";
            // 
            // pdfButton
            // 
            this.pdfButton.Location = new System.Drawing.Point(27, 340);
            this.pdfButton.Name = "pdfButton";
            this.pdfButton.Size = new System.Drawing.Size(109, 43);
            this.pdfButton.TabIndex = 3;
            this.pdfButton.Text = "Guardar En PDF";
            this.pdfButton.UseVisualStyleBackColor = true;
            this.pdfButton.Click += new System.EventHandler(this.pdfButton_Click);
            // 
            // clienteLabel
            // 
            this.clienteLabel.AutoSize = true;
            this.clienteLabel.Location = new System.Drawing.Point(32, 243);
            this.clienteLabel.Name = "clienteLabel";
            this.clienteLabel.Size = new System.Drawing.Size(42, 13);
            this.clienteLabel.TabIndex = 4;
            this.clienteLabel.Text = "Cliente:";
            // 
            // fechaLabel
            // 
            this.fechaLabel.AutoSize = true;
            this.fechaLabel.Location = new System.Drawing.Point(32, 281);
            this.fechaLabel.Name = "fechaLabel";
            this.fechaLabel.Size = new System.Drawing.Size(40, 13);
            this.fechaLabel.TabIndex = 5;
            this.fechaLabel.Text = "Fecha:";
            // 
            // totalLabel
            // 
            this.totalLabel.AutoSize = true;
            this.totalLabel.Location = new System.Drawing.Point(234, 416);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(48, 13);
            this.totalLabel.TabIndex = 6;
            this.totalLabel.Text = "TOTAL: ";
            this.totalLabel.Click += new System.EventHandler(this.label2_Click);
            // 
            // sFDDetalle
            // 
            this.sFDDetalle.DefaultExt = "pdf";
            this.sFDDetalle.Filter = "pdf files (*.pdf)|";
            this.sFDDetalle.Title = "Factura";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Enabled = false;
            this.label1.Location = new System.Drawing.Point(133, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "label1";
            this.label1.Visible = false;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Enabled = false;
            this.dataGridView1.Location = new System.Drawing.Point(189, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(437, 150);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.Visible = false;
            // 
            // metodoDePagoLabel
            // 
            this.metodoDePagoLabel.AutoSize = true;
            this.metodoDePagoLabel.Location = new System.Drawing.Point(12, 168);
            this.metodoDePagoLabel.Name = "metodoDePagoLabel";
            this.metodoDePagoLabel.Size = new System.Drawing.Size(89, 13);
            this.metodoDePagoLabel.TabIndex = 7;
            this.metodoDePagoLabel.Text = "Metodo de Pago:";
            // 
            // metodoDataLabel
            // 
            this.metodoDataLabel.AutoSize = true;
            this.metodoDataLabel.Location = new System.Drawing.Point(12, 201);
            this.metodoDataLabel.Name = "metodoDataLabel";
            this.metodoDataLabel.Size = new System.Drawing.Size(89, 13);
            this.metodoDataLabel.TabIndex = 8;
            this.metodoDataLabel.Text = "Metodo de Pago:";
            // 
            // MostrarDetalle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.metodoDataLabel);
            this.Controls.Add(this.metodoDePagoLabel);
            this.Controls.Add(this.totalLabel);
            this.Controls.Add(this.fechaLabel);
            this.Controls.Add(this.clienteLabel);
            this.Controls.Add(this.pdfButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lBDetalle);
            this.Name = "MostrarDetalle";
            this.Text = "MostrarDetalle";
            this.Load += new System.EventHandler(this.MostrarDetalle_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lBDetalle;
        private System.Windows.Forms.ColumnHeader libro;
        public System.Windows.Forms.ColumnHeader precio;
        private System.Windows.Forms.Button pdfButton;
        private System.Windows.Forms.Label clienteLabel;
        private System.Windows.Forms.Label fechaLabel;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.SaveFileDialog sFDDetalle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label metodoDePagoLabel;
        private System.Windows.Forms.Label metodoDataLabel;
    }
}