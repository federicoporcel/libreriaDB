namespace Taller_II_Final
{
    partial class GestionarVentas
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
            this.dGVVentas = new System.Windows.Forms.DataGridView();
            this.verDetalle = new System.Windows.Forms.DataGridViewButtonColumn();
            this.filterLabel = new System.Windows.Forms.Label();
            this.filterTB = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVVentas)).BeginInit();
            this.SuspendLayout();
            // 
            // dGVVentas
            // 
            this.dGVVentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVVentas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.verDetalle});
            this.dGVVentas.Location = new System.Drawing.Point(12, 204);
            this.dGVVentas.Name = "dGVVentas";
            this.dGVVentas.Size = new System.Drawing.Size(776, 234);
            this.dGVVentas.TabIndex = 0;
            this.dGVVentas.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVVentas_CellContentClick);
            // 
            // verDetalle
            // 
            this.verDetalle.HeaderText = "Ver Detalle";
            this.verDetalle.Name = "verDetalle";
            this.verDetalle.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.verDetalle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // filterLabel
            // 
            this.filterLabel.AutoSize = true;
            this.filterLabel.Location = new System.Drawing.Point(32, 116);
            this.filterLabel.Name = "filterLabel";
            this.filterLabel.Size = new System.Drawing.Size(86, 13);
            this.filterLabel.TabIndex = 27;
            this.filterLabel.Text = "Filtrar Por Cliente";
            // 
            // filterTB
            // 
            this.filterTB.Location = new System.Drawing.Point(266, 116);
            this.filterTB.Name = "filterTB";
            this.filterTB.Size = new System.Drawing.Size(302, 20);
            this.filterTB.TabIndex = 26;
            this.filterTB.Tag = "@nomYApe";
            this.filterTB.TextChanged += new System.EventHandler(this.filterTB_TextChanged);
            // 
            // GestionarVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.filterLabel);
            this.Controls.Add(this.filterTB);
            this.Controls.Add(this.dGVVentas);
            this.Name = "GestionarVentas";
            this.Text = "GestionarVentas";
            this.Load += new System.EventHandler(this.GestionarVentas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVVentas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVVentas;
        private System.Windows.Forms.DataGridViewButtonColumn verDetalle;
        private System.Windows.Forms.Label filterLabel;
        private System.Windows.Forms.TextBox filterTB;
    }
}