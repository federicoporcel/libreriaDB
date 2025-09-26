
namespace Taller_II_Final
{
    partial class Menu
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
            this.agregarUsuarioButton = new System.Windows.Forms.Button();
            this.tipoUsuarioLabel = new System.Windows.Forms.Label();
            this.eliminarUsuarioButton = new System.Windows.Forms.Button();
            this.realizarBackUPButton = new System.Windows.Forms.Button();
            this.modificarUsuarioButton = new System.Windows.Forms.Button();
            this.operadorLabel = new System.Windows.Forms.Label();
            this.gerenteLabel = new System.Windows.Forms.Label();
            this.gBGestionarUsuarios = new System.Windows.Forms.GroupBox();
            this.gBGestionarProductos = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.agregarProducto = new System.Windows.Forms.Button();
            this.efectuarVentaButton = new System.Windows.Forms.Button();
            this.gBGestionarVentas = new System.Windows.Forms.GroupBox();
            this.AgregarMetodoButton = new System.Windows.Forms.Button();
            this.gestionarVentas = new System.Windows.Forms.Button();
            this.tipoDeUsuarioLabel = new System.Windows.Forms.Label();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.volverButton = new System.Windows.Forms.Button();
            this.bienvenidoLabel = new System.Windows.Forms.Label();
            this.gBGestionarUsuarios.SuspendLayout();
            this.gBGestionarProductos.SuspendLayout();
            this.gBGestionarVentas.SuspendLayout();
            this.SuspendLayout();
            // 
            // agregarUsuarioButton
            // 
            this.agregarUsuarioButton.Location = new System.Drawing.Point(4, 28);
            this.agregarUsuarioButton.Margin = new System.Windows.Forms.Padding(2);
            this.agregarUsuarioButton.Name = "agregarUsuarioButton";
            this.agregarUsuarioButton.Size = new System.Drawing.Size(92, 60);
            this.agregarUsuarioButton.TabIndex = 0;
            this.agregarUsuarioButton.Text = "Agregar Usuario";
            this.agregarUsuarioButton.UseVisualStyleBackColor = true;
            this.agregarUsuarioButton.Click += new System.EventHandler(this.agregarUsuarioButton_Click);
            // 
            // tipoUsuarioLabel
            // 
            this.tipoUsuarioLabel.AutoSize = true;
            this.tipoUsuarioLabel.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.tipoUsuarioLabel.Location = new System.Drawing.Point(72, 52);
            this.tipoUsuarioLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tipoUsuarioLabel.Name = "tipoUsuarioLabel";
            this.tipoUsuarioLabel.Size = new System.Drawing.Size(96, 13);
            this.tipoUsuarioLabel.TabIndex = 1;
            this.tipoUsuarioLabel.Text = "Gestionar Usuarios";
            // 
            // eliminarUsuarioButton
            // 
            this.eliminarUsuarioButton.Location = new System.Drawing.Point(108, 28);
            this.eliminarUsuarioButton.Margin = new System.Windows.Forms.Padding(2);
            this.eliminarUsuarioButton.Name = "eliminarUsuarioButton";
            this.eliminarUsuarioButton.Size = new System.Drawing.Size(92, 60);
            this.eliminarUsuarioButton.TabIndex = 2;
            this.eliminarUsuarioButton.Text = "Eliminar Usuario";
            this.eliminarUsuarioButton.UseVisualStyleBackColor = true;
            this.eliminarUsuarioButton.Click += new System.EventHandler(this.eliminarUsuarioButton_Click);
            // 
            // realizarBackUPButton
            // 
            this.realizarBackUPButton.Location = new System.Drawing.Point(108, 107);
            this.realizarBackUPButton.Margin = new System.Windows.Forms.Padding(2);
            this.realizarBackUPButton.Name = "realizarBackUPButton";
            this.realizarBackUPButton.Size = new System.Drawing.Size(92, 60);
            this.realizarBackUPButton.TabIndex = 3;
            this.realizarBackUPButton.Text = "Agregar Tipo De Usuario";
            this.realizarBackUPButton.UseVisualStyleBackColor = true;
            this.realizarBackUPButton.Click += new System.EventHandler(this.agregarTipoUsuario_Click);
            // 
            // modificarUsuarioButton
            // 
            this.modificarUsuarioButton.Location = new System.Drawing.Point(4, 105);
            this.modificarUsuarioButton.Margin = new System.Windows.Forms.Padding(2);
            this.modificarUsuarioButton.Name = "modificarUsuarioButton";
            this.modificarUsuarioButton.Size = new System.Drawing.Size(92, 60);
            this.modificarUsuarioButton.TabIndex = 4;
            this.modificarUsuarioButton.Text = "Modificar Usuario";
            this.modificarUsuarioButton.UseVisualStyleBackColor = true;
            this.modificarUsuarioButton.Click += new System.EventHandler(this.modificarUsuarioButton_Click);
            // 
            // operadorLabel
            // 
            this.operadorLabel.AutoSize = true;
            this.operadorLabel.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.operadorLabel.Location = new System.Drawing.Point(259, 52);
            this.operadorLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.operadorLabel.Name = "operadorLabel";
            this.operadorLabel.Size = new System.Drawing.Size(103, 13);
            this.operadorLabel.TabIndex = 5;
            this.operadorLabel.Text = "Gestionar Productos";
            // 
            // gerenteLabel
            // 
            this.gerenteLabel.AutoSize = true;
            this.gerenteLabel.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.gerenteLabel.Location = new System.Drawing.Point(464, 52);
            this.gerenteLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.gerenteLabel.Name = "gerenteLabel";
            this.gerenteLabel.Size = new System.Drawing.Size(88, 13);
            this.gerenteLabel.TabIndex = 6;
            this.gerenteLabel.Text = "Gestionar Ventas";
            this.gerenteLabel.Click += new System.EventHandler(this.gerenteLabel_Click);
            // 
            // gBGestionarUsuarios
            // 
            this.gBGestionarUsuarios.Controls.Add(this.modificarUsuarioButton);
            this.gBGestionarUsuarios.Controls.Add(this.agregarUsuarioButton);
            this.gBGestionarUsuarios.Controls.Add(this.eliminarUsuarioButton);
            this.gBGestionarUsuarios.Controls.Add(this.realizarBackUPButton);
            this.gBGestionarUsuarios.Enabled = false;
            this.gBGestionarUsuarios.Location = new System.Drawing.Point(11, 80);
            this.gBGestionarUsuarios.Margin = new System.Windows.Forms.Padding(2);
            this.gBGestionarUsuarios.Name = "gBGestionarUsuarios";
            this.gBGestionarUsuarios.Padding = new System.Windows.Forms.Padding(2);
            this.gBGestionarUsuarios.Size = new System.Drawing.Size(205, 244);
            this.gBGestionarUsuarios.TabIndex = 7;
            this.gBGestionarUsuarios.TabStop = false;
            this.gBGestionarUsuarios.Visible = false;
            // 
            // gBGestionarProductos
            // 
            this.gBGestionarProductos.Controls.Add(this.button3);
            this.gBGestionarProductos.Controls.Add(this.button2);
            this.gBGestionarProductos.Controls.Add(this.button1);
            this.gBGestionarProductos.Controls.Add(this.agregarProducto);
            this.gBGestionarProductos.Enabled = false;
            this.gBGestionarProductos.Location = new System.Drawing.Point(226, 80);
            this.gBGestionarProductos.Margin = new System.Windows.Forms.Padding(2);
            this.gBGestionarProductos.Name = "gBGestionarProductos";
            this.gBGestionarProductos.Padding = new System.Windows.Forms.Padding(2);
            this.gBGestionarProductos.Size = new System.Drawing.Size(204, 244);
            this.gBGestionarProductos.TabIndex = 8;
            this.gBGestionarProductos.TabStop = false;
            this.gBGestionarProductos.Visible = false;
            this.gBGestionarProductos.Enter += new System.EventHandler(this.gBGestionarProductos_Enter);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(97, 32);
            this.button3.Margin = new System.Windows.Forms.Padding(2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(93, 56);
            this.button3.TabIndex = 4;
            this.button3.Text = "Modificar Producto";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(103, 107);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(87, 56);
            this.button2.TabIndex = 3;
            this.button2.Text = "Ver Catálogo";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(4, 107);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(93, 56);
            this.button1.TabIndex = 2;
            this.button1.Text = "Eliminar Producto";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // agregarProducto
            // 
            this.agregarProducto.Location = new System.Drawing.Point(4, 32);
            this.agregarProducto.Margin = new System.Windows.Forms.Padding(2);
            this.agregarProducto.Name = "agregarProducto";
            this.agregarProducto.Size = new System.Drawing.Size(93, 56);
            this.agregarProducto.TabIndex = 1;
            this.agregarProducto.Text = "Agregar Producto";
            this.agregarProducto.UseVisualStyleBackColor = true;
            this.agregarProducto.Click += new System.EventHandler(this.agregarProducto_Click);
            // 
            // efectuarVentaButton
            // 
            this.efectuarVentaButton.Location = new System.Drawing.Point(41, 28);
            this.efectuarVentaButton.Margin = new System.Windows.Forms.Padding(2);
            this.efectuarVentaButton.Name = "efectuarVentaButton";
            this.efectuarVentaButton.Size = new System.Drawing.Size(92, 60);
            this.efectuarVentaButton.TabIndex = 0;
            this.efectuarVentaButton.Text = "Efectuar Venta";
            this.efectuarVentaButton.UseVisualStyleBackColor = true;
            this.efectuarVentaButton.Click += new System.EventHandler(this.efectuarVentaButton_Click);
            // 
            // gBGestionarVentas
            // 
            this.gBGestionarVentas.Controls.Add(this.AgregarMetodoButton);
            this.gBGestionarVentas.Controls.Add(this.efectuarVentaButton);
            this.gBGestionarVentas.Controls.Add(this.gestionarVentas);
            this.gBGestionarVentas.Enabled = false;
            this.gBGestionarVentas.Location = new System.Drawing.Point(434, 80);
            this.gBGestionarVentas.Margin = new System.Windows.Forms.Padding(2);
            this.gBGestionarVentas.Name = "gBGestionarVentas";
            this.gBGestionarVentas.Padding = new System.Windows.Forms.Padding(2);
            this.gBGestionarVentas.Size = new System.Drawing.Size(158, 244);
            this.gBGestionarVentas.TabIndex = 8;
            this.gBGestionarVentas.TabStop = false;
            this.gBGestionarVentas.Visible = false;
            // 
            // AgregarMetodoButton
            // 
            this.AgregarMetodoButton.Location = new System.Drawing.Point(41, 180);
            this.AgregarMetodoButton.Margin = new System.Windows.Forms.Padding(2);
            this.AgregarMetodoButton.Name = "AgregarMetodoButton";
            this.AgregarMetodoButton.Size = new System.Drawing.Size(92, 60);
            this.AgregarMetodoButton.TabIndex = 1;
            this.AgregarMetodoButton.Text = "Agregar Método de Pago";
            this.AgregarMetodoButton.UseVisualStyleBackColor = true;
            this.AgregarMetodoButton.Click += new System.EventHandler(this.AgregarMetodoButton_Click);
            // 
            // gestionarVentas
            // 
            this.gestionarVentas.Location = new System.Drawing.Point(41, 107);
            this.gestionarVentas.Margin = new System.Windows.Forms.Padding(2);
            this.gestionarVentas.Name = "gestionarVentas";
            this.gestionarVentas.Size = new System.Drawing.Size(92, 60);
            this.gestionarVentas.TabIndex = 0;
            this.gestionarVentas.Text = "Gestionar Ventas";
            this.gestionarVentas.UseVisualStyleBackColor = true;
            this.gestionarVentas.Click += new System.EventHandler(this.gestionarVentas_Click);
            // 
            // tipoDeUsuarioLabel
            // 
            this.tipoDeUsuarioLabel.AutoSize = true;
            this.tipoDeUsuarioLabel.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.tipoDeUsuarioLabel.Location = new System.Drawing.Point(223, 335);
            this.tipoDeUsuarioLabel.Name = "tipoDeUsuarioLabel";
            this.tipoDeUsuarioLabel.Size = new System.Drawing.Size(100, 13);
            this.tipoDeUsuarioLabel.TabIndex = 9;
            this.tipoDeUsuarioLabel.Text = "tipoDeUsuarioLabel";
            this.tipoDeUsuarioLabel.Click += new System.EventHandler(this.tipoDeUsuarioLabel_Click);
            // 
            // volverButton
            // 
            this.volverButton.Enabled = false;
            this.volverButton.Location = new System.Drawing.Point(12, 12);
            this.volverButton.Name = "volverButton";
            this.volverButton.Size = new System.Drawing.Size(75, 23);
            this.volverButton.TabIndex = 10;
            this.volverButton.Tag = "Volver";
            this.volverButton.Text = "Volver";
            this.volverButton.UseVisualStyleBackColor = true;
            this.volverButton.Visible = false;
            this.volverButton.Click += new System.EventHandler(this.volverButton_Click);
            // 
            // bienvenidoLabel
            // 
            this.bienvenidoLabel.AutoSize = true;
            this.bienvenidoLabel.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.bienvenidoLabel.Location = new System.Drawing.Point(208, 22);
            this.bienvenidoLabel.Name = "bienvenidoLabel";
            this.bienvenidoLabel.Size = new System.Drawing.Size(87, 13);
            this.bienvenidoLabel.TabIndex = 11;
            this.bienvenidoLabel.Text = "Bienvenido Sr/a ";
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(603, 378);
            this.Controls.Add(this.bienvenidoLabel);
            this.Controls.Add(this.volverButton);
            this.Controls.Add(this.tipoDeUsuarioLabel);
            this.Controls.Add(this.gBGestionarVentas);
            this.Controls.Add(this.gBGestionarProductos);
            this.Controls.Add(this.gBGestionarUsuarios);
            this.Controls.Add(this.gerenteLabel);
            this.Controls.Add(this.operadorLabel);
            this.Controls.Add(this.tipoUsuarioLabel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Menu";
            this.Text = "Menú Principal";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.gBGestionarUsuarios.ResumeLayout(false);
            this.gBGestionarProductos.ResumeLayout(false);
            this.gBGestionarVentas.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button agregarUsuarioButton;
        private System.Windows.Forms.Label tipoUsuarioLabel;
        private System.Windows.Forms.Button eliminarUsuarioButton;
        private System.Windows.Forms.Button realizarBackUPButton;
        private System.Windows.Forms.Button modificarUsuarioButton;
        private System.Windows.Forms.Label operadorLabel;
        private System.Windows.Forms.Label gerenteLabel;
        private System.Windows.Forms.GroupBox gBGestionarUsuarios;
        private System.Windows.Forms.GroupBox gBGestionarProductos;
        private System.Windows.Forms.Button efectuarVentaButton;
        private System.Windows.Forms.GroupBox gBGestionarVentas;
        private System.Windows.Forms.Button gestionarVentas;
        private System.Windows.Forms.Button agregarProducto;
        private System.Windows.Forms.Label tipoDeUsuarioLabel;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private System.Windows.Forms.Button volverButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label bienvenidoLabel;
        private System.Windows.Forms.Button AgregarMetodoButton;
    }
}