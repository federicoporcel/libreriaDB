
namespace Taller_II_Final
{
    partial class AgregarProducto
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
            this.descripcionLabel = new System.Windows.Forms.Label();
            this.imagenLabel = new System.Windows.Forms.Label();
            this.openFileDialogImagen = new System.Windows.Forms.OpenFileDialog();
            this.imagenButton = new System.Windows.Forms.Button();
            this.labelImageFile = new System.Windows.Forms.Label();
            this.pbProducto = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.descripcionTB = new System.Windows.Forms.TextBox();
            this.insertarButton = new System.Windows.Forms.Button();
            this.stockLabel = new System.Windows.Forms.Label();
            this.nombreTB = new System.Windows.Forms.TextBox();
            this.nombreProductoLabel = new System.Windows.Forms.Label();
            this.stockNUD = new System.Windows.Forms.NumericUpDown();
            this.precioCompraNUD = new System.Windows.Forms.NumericUpDown();
            this.precioVentaNUD = new System.Windows.Forms.NumericUpDown();
            this.rutaLabel = new System.Windows.Forms.Label();
            this.localizacionLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbProducto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockNUD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.precioCompraNUD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.precioVentaNUD)).BeginInit();
            this.SuspendLayout();
            // 
            // descripcionLabel
            // 
            this.descripcionLabel.AutoSize = true;
            this.descripcionLabel.Location = new System.Drawing.Point(49, 114);
            this.descripcionLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.descripcionLabel.Name = "descripcionLabel";
            this.descripcionLabel.Size = new System.Drawing.Size(63, 13);
            this.descripcionLabel.TabIndex = 0;
            this.descripcionLabel.Text = "Descripción";
            // 
            // imagenLabel
            // 
            this.imagenLabel.AutoSize = true;
            this.imagenLabel.Location = new System.Drawing.Point(58, 161);
            this.imagenLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.imagenLabel.Name = "imagenLabel";
            this.imagenLabel.Size = new System.Drawing.Size(42, 13);
            this.imagenLabel.TabIndex = 1;
            this.imagenLabel.Text = "Imagen";
            // 
            // openFileDialogImagen
            // 
            this.openFileDialogImagen.FileName = "openFileDialog1";
            this.openFileDialogImagen.Filter = "Archivos PNG (*png)|*.png|Archivos de Imagen(*.jpg)|*.jpg";
            // 
            // imagenButton
            // 
            this.imagenButton.Location = new System.Drawing.Point(130, 149);
            this.imagenButton.Margin = new System.Windows.Forms.Padding(2);
            this.imagenButton.Name = "imagenButton";
            this.imagenButton.Size = new System.Drawing.Size(56, 37);
            this.imagenButton.TabIndex = 2;
            this.imagenButton.Text = "Cargar Imagen";
            this.imagenButton.UseVisualStyleBackColor = true;
            this.imagenButton.Click += new System.EventHandler(this.imagenButton_Click);
            // 
            // labelImageFile
            // 
            this.labelImageFile.AutoSize = true;
            this.labelImageFile.Location = new System.Drawing.Point(352, 285);
            this.labelImageFile.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelImageFile.Name = "labelImageFile";
            this.labelImageFile.Size = new System.Drawing.Size(68, 13);
            this.labelImageFile.TabIndex = 3;
            this.labelImageFile.Text = "Precio Venta";
            // 
            // pbProducto
            // 
            this.pbProducto.Enabled = false;
            this.pbProducto.Location = new System.Drawing.Point(469, 145);
            this.pbProducto.Margin = new System.Windows.Forms.Padding(2);
            this.pbProducto.Name = "pbProducto";
            this.pbProducto.Size = new System.Drawing.Size(75, 41);
            this.pbProducto.TabIndex = 4;
            this.pbProducto.TabStop = false;
            this.pbProducto.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(54, 285);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Precio Compra";
            // 
            // descripcionTB
            // 
            this.descripcionTB.Location = new System.Drawing.Point(130, 111);
            this.descripcionTB.Margin = new System.Windows.Forms.Padding(2);
            this.descripcionTB.Name = "descripcionTB";
            this.descripcionTB.Size = new System.Drawing.Size(454, 20);
            this.descripcionTB.TabIndex = 10;
            this.descripcionTB.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // insertarButton
            // 
            this.insertarButton.Location = new System.Drawing.Point(290, 318);
            this.insertarButton.Margin = new System.Windows.Forms.Padding(2);
            this.insertarButton.Name = "insertarButton";
            this.insertarButton.Size = new System.Drawing.Size(56, 37);
            this.insertarButton.TabIndex = 11;
            this.insertarButton.Text = "Insertar";
            this.insertarButton.UseVisualStyleBackColor = true;
            this.insertarButton.Click += new System.EventHandler(this.insertarButton_Click);
            // 
            // stockLabel
            // 
            this.stockLabel.AutoSize = true;
            this.stockLabel.Location = new System.Drawing.Point(352, 247);
            this.stockLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(35, 13);
            this.stockLabel.TabIndex = 12;
            this.stockLabel.Text = "Stock";
            // 
            // nombreTB
            // 
            this.nombreTB.Location = new System.Drawing.Point(130, 69);
            this.nombreTB.Margin = new System.Windows.Forms.Padding(2);
            this.nombreTB.Name = "nombreTB";
            this.nombreTB.Size = new System.Drawing.Size(290, 20);
            this.nombreTB.TabIndex = 15;
            // 
            // nombreProductoLabel
            // 
            this.nombreProductoLabel.AutoSize = true;
            this.nombreProductoLabel.Location = new System.Drawing.Point(59, 69);
            this.nombreProductoLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.nombreProductoLabel.Name = "nombreProductoLabel";
            this.nombreProductoLabel.Size = new System.Drawing.Size(44, 13);
            this.nombreProductoLabel.TabIndex = 14;
            this.nombreProductoLabel.Text = "Nombre";
            // 
            // stockNUD
            // 
            this.stockNUD.Location = new System.Drawing.Point(454, 247);
            this.stockNUD.Name = "stockNUD";
            this.stockNUD.Size = new System.Drawing.Size(120, 20);
            this.stockNUD.TabIndex = 16;
            this.stockNUD.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // precioCompraNUD
            // 
            this.precioCompraNUD.Location = new System.Drawing.Point(166, 283);
            this.precioCompraNUD.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.precioCompraNUD.Name = "precioCompraNUD";
            this.precioCompraNUD.Size = new System.Drawing.Size(120, 20);
            this.precioCompraNUD.TabIndex = 17;
            this.precioCompraNUD.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // precioVentaNUD
            // 
            this.precioVentaNUD.Location = new System.Drawing.Point(468, 285);
            this.precioVentaNUD.Maximum = new decimal(new int[] {
            9999999,
            0,
            0,
            0});
            this.precioVentaNUD.Name = "precioVentaNUD";
            this.precioVentaNUD.Size = new System.Drawing.Size(120, 20);
            this.precioVentaNUD.TabIndex = 18;
            this.precioVentaNUD.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // rutaLabel
            // 
            this.rutaLabel.AutoSize = true;
            this.rutaLabel.Location = new System.Drawing.Point(59, 209);
            this.rutaLabel.Name = "rutaLabel";
            this.rutaLabel.Size = new System.Drawing.Size(33, 13);
            this.rutaLabel.TabIndex = 21;
            this.rutaLabel.Text = "Ruta:";
            // 
            // localizacionLabel
            // 
            this.localizacionLabel.AutoSize = true;
            this.localizacionLabel.Location = new System.Drawing.Point(149, 209);
            this.localizacionLabel.Name = "localizacionLabel";
            this.localizacionLabel.Size = new System.Drawing.Size(10, 13);
            this.localizacionLabel.TabIndex = 22;
            this.localizacionLabel.Text = "-";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(231, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 13);
            this.label2.TabIndex = 23;
            this.label2.Text = "Agregar Producto";
            // 
            // AgregarProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.localizacionLabel);
            this.Controls.Add(this.rutaLabel);
            this.Controls.Add(this.precioVentaNUD);
            this.Controls.Add(this.precioCompraNUD);
            this.Controls.Add(this.stockNUD);
            this.Controls.Add(this.nombreTB);
            this.Controls.Add(this.nombreProductoLabel);
            this.Controls.Add(this.stockLabel);
            this.Controls.Add(this.insertarButton);
            this.Controls.Add(this.descripcionTB);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pbProducto);
            this.Controls.Add(this.labelImageFile);
            this.Controls.Add(this.imagenButton);
            this.Controls.Add(this.imagenLabel);
            this.Controls.Add(this.descripcionLabel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AgregarProducto";
            this.Text = "Agregar Producto";
            this.Load += new System.EventHandler(this.AgregarProducto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbProducto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.stockNUD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.precioCompraNUD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.precioVentaNUD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label descripcionLabel;
        private System.Windows.Forms.Label imagenLabel;
        private System.Windows.Forms.OpenFileDialog openFileDialogImagen;
        private System.Windows.Forms.Button imagenButton;
        private System.Windows.Forms.Label labelImageFile;
        private System.Windows.Forms.PictureBox pbProducto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox descripcionTB;
        private System.Windows.Forms.Button insertarButton;
        private System.Windows.Forms.Label stockLabel;
        private System.Windows.Forms.TextBox nombreTB;
        private System.Windows.Forms.Label nombreProductoLabel;
        private System.Windows.Forms.NumericUpDown stockNUD;
        private System.Windows.Forms.NumericUpDown precioCompraNUD;
        private System.Windows.Forms.NumericUpDown precioVentaNUD;
        private System.Windows.Forms.Label rutaLabel;
        private System.Windows.Forms.Label localizacionLabel;
        private System.Windows.Forms.Label label2;
    }
}