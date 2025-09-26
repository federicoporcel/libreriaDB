
namespace Taller_II_Final
{
    partial class login
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent() {
            this.usuarioLabel = new System.Windows.Forms.Label();
            this.contraseñaLabel = new System.Windows.Forms.Label();
            this.tBUsuario = new System.Windows.Forms.TextBox();
            this.tBContraseña = new System.Windows.Forms.TextBox();
            this.loginButton = new System.Windows.Forms.Button();
            this.tituloLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // usuarioLabel
            // 
            this.usuarioLabel.AutoSize = true;
            this.usuarioLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.usuarioLabel.Location = new System.Drawing.Point(124, 129);
            this.usuarioLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.usuarioLabel.Name = "usuarioLabel";
            this.usuarioLabel.Size = new System.Drawing.Size(43, 13);
            this.usuarioLabel.TabIndex = 0;
            this.usuarioLabel.Text = "Usuario";
            // 
            // contraseñaLabel
            // 
            this.contraseñaLabel.AutoSize = true;
            this.contraseñaLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.contraseñaLabel.Location = new System.Drawing.Point(124, 196);
            this.contraseñaLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.contraseñaLabel.Name = "contraseñaLabel";
            this.contraseñaLabel.Size = new System.Drawing.Size(61, 13);
            this.contraseñaLabel.TabIndex = 1;
            this.contraseñaLabel.Text = "Contraseña";
            // 
            // tBUsuario
            // 
            this.tBUsuario.Location = new System.Drawing.Point(235, 122);
            this.tBUsuario.Margin = new System.Windows.Forms.Padding(2);
            this.tBUsuario.Name = "tBUsuario";
            this.tBUsuario.Size = new System.Drawing.Size(226, 20);
            this.tBUsuario.TabIndex = 2;
            // 
            // tBContraseña
            // 
            this.tBContraseña.Location = new System.Drawing.Point(235, 189);
            this.tBContraseña.Margin = new System.Windows.Forms.Padding(2);
            this.tBContraseña.Name = "tBContraseña";
            this.tBContraseña.PasswordChar = '*';
            this.tBContraseña.Size = new System.Drawing.Size(226, 20);
            this.tBContraseña.TabIndex = 3;
            // 
            // loginButton
            // 
            this.loginButton.Location = new System.Drawing.Point(127, 271);
            this.loginButton.Margin = new System.Windows.Forms.Padding(2);
            this.loginButton.Name = "loginButton";
            this.loginButton.Size = new System.Drawing.Size(334, 45);
            this.loginButton.TabIndex = 4;
            this.loginButton.Text = "Registrarse";
            this.loginButton.UseVisualStyleBackColor = true;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // tituloLabel
            // 
            this.tituloLabel.AutoSize = true;
            this.tituloLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tituloLabel.Location = new System.Drawing.Point(253, 76);
            this.tituloLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tituloLabel.Name = "tituloLabel";
            this.tituloLabel.Size = new System.Drawing.Size(99, 13);
            this.tituloLabel.TabIndex = 5;
            this.tituloLabel.Text = "libreríaDB Manager";
            this.tituloLabel.Click += new System.EventHandler(this.tituloLabel_Click);
            // 
            // login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.tituloLabel);
            this.Controls.Add(this.loginButton);
            this.Controls.Add(this.tBContraseña);
            this.Controls.Add(this.tBUsuario);
            this.Controls.Add(this.contraseñaLabel);
            this.Controls.Add(this.usuarioLabel);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "login";
            this.Text = "Login";
            this.Load += new System.EventHandler(this.login_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label usuarioLabel;
        private System.Windows.Forms.Label contraseñaLabel;
        private System.Windows.Forms.TextBox tBUsuario;
        private System.Windows.Forms.TextBox tBContraseña;
        private System.Windows.Forms.Button loginButton;
        private System.Windows.Forms.Label tituloLabel;
    }
}

