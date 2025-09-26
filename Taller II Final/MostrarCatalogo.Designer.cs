namespace Taller_II_Final
{
    partial class MostrarCatalogo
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
            this.dGVProductos = new System.Windows.Forms.DataGridView();
            this.VerLibro = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pBProducto = new System.Windows.Forms.PictureBox();
            this.tituloLabel = new System.Windows.Forms.Label();
            this.tituloDataLabel = new System.Windows.Forms.Label();
            this.descripcionLabel = new System.Windows.Forms.Label();
            this.DescripcionRTB = new System.Windows.Forms.RichTextBox();
            this.filtrarTB = new System.Windows.Forms.TextBox();
            this.filtrarLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBProducto)).BeginInit();
            this.SuspendLayout();
            // 
            // dGVProductos
            // 
            this.dGVProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.VerLibro});
            this.dGVProductos.Location = new System.Drawing.Point(69, 288);
            this.dGVProductos.Name = "dGVProductos";
            this.dGVProductos.ReadOnly = true;
            this.dGVProductos.Size = new System.Drawing.Size(647, 150);
            this.dGVProductos.TabIndex = 0;
            this.dGVProductos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVProductos_CellContentClick);
            // 
            // VerLibro
            // 
            this.VerLibro.HeaderText = "Ver Libro";
            this.VerLibro.Name = "VerLibro";
            this.VerLibro.ReadOnly = true;
            this.VerLibro.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.VerLibro.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.VerLibro.Text = "Ver Libro";
            // 
            // pBProducto
            // 
            this.pBProducto.Location = new System.Drawing.Point(85, 63);
            this.pBProducto.Name = "pBProducto";
            this.pBProducto.Size = new System.Drawing.Size(149, 138);
            this.pBProducto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pBProducto.TabIndex = 2;
            this.pBProducto.TabStop = false;
            // 
            // tituloLabel
            // 
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.Location = new System.Drawing.Point(300, 63);
            this.tituloLabel.Name = "tituloLabel";
            this.tituloLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tituloLabel.Size = new System.Drawing.Size(39, 13);
            this.tituloLabel.TabIndex = 3;
            this.tituloLabel.Text = "Titulo: ";
            // 
            // tituloDataLabel
            // 
            this.tituloDataLabel.AutoSize = true;
            this.tituloDataLabel.Location = new System.Drawing.Point(518, 63);
            this.tituloDataLabel.Name = "tituloDataLabel";
            this.tituloDataLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tituloDataLabel.Size = new System.Drawing.Size(10, 13);
            this.tituloDataLabel.TabIndex = 4;
            this.tituloDataLabel.Text = "-";
            // 
            // descripcionLabel
            // 
            this.descripcionLabel.AutoSize = true;
            this.descripcionLabel.Location = new System.Drawing.Point(300, 108);
            this.descripcionLabel.Name = "descripcionLabel";
            this.descripcionLabel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.descripcionLabel.Size = new System.Drawing.Size(63, 13);
            this.descripcionLabel.TabIndex = 5;
            this.descripcionLabel.Text = "Descripcion";
            // 
            // DescripcionRTB
            // 
            this.DescripcionRTB.Location = new System.Drawing.Point(402, 108);
            this.DescripcionRTB.Name = "DescripcionRTB";
            this.DescripcionRTB.ReadOnly = true;
            this.DescripcionRTB.Size = new System.Drawing.Size(330, 123);
            this.DescripcionRTB.TabIndex = 7;
            this.DescripcionRTB.Text = "";
            // 
            // filtrarTB
            // 
            this.filtrarTB.Location = new System.Drawing.Point(155, 253);
            this.filtrarTB.Name = "filtrarTB";
            this.filtrarTB.Size = new System.Drawing.Size(594, 20);
            this.filtrarTB.TabIndex = 29;
            this.filtrarTB.Tag = "";
            this.filtrarTB.TextChanged += new System.EventHandler(this.filtrarTB_TextChanged);
            // 
            // filtrarLabel
            // 
            this.filtrarLabel.AutoSize = true;
            this.filtrarLabel.Location = new System.Drawing.Point(39, 256);
            this.filtrarLabel.Name = "filtrarLabel";
            this.filtrarLabel.Size = new System.Drawing.Size(91, 13);
            this.filtrarLabel.TabIndex = 28;
            this.filtrarLabel.Text = "Filtrar Por Nombre";
            // 
            // MostrarCatalogo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.filtrarTB);
            this.Controls.Add(this.filtrarLabel);
            this.Controls.Add(this.DescripcionRTB);
            this.Controls.Add(this.descripcionLabel);
            this.Controls.Add(this.tituloDataLabel);
            this.Controls.Add(this.tituloLabel);
            this.Controls.Add(this.pBProducto);
            this.Controls.Add(this.dGVProductos);
            this.Name = "MostrarCatalogo";
            this.Text = "MostrarCatalogo";
            this.Load += new System.EventHandler(this.MostrarCatalogo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pBProducto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVProductos;
        private System.Windows.Forms.DataGridViewButtonColumn VerLibro;
        private System.Windows.Forms.PictureBox pBProducto;
        private System.Windows.Forms.Label tituloLabel;
        private System.Windows.Forms.Label tituloDataLabel;
        private System.Windows.Forms.Label descripcionLabel;
        private System.Windows.Forms.RichTextBox DescripcionRTB;
        private System.Windows.Forms.TextBox filtrarTB;
        private System.Windows.Forms.Label filtrarLabel;
    }
}