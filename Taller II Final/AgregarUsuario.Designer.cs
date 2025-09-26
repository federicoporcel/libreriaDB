
namespace Taller_II_Final
{
    partial class AgregarUsuario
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
            this.gBAgregarUsuario = new System.Windows.Forms.GroupBox();
            this.repetirContraseñaTB = new System.Windows.Forms.TextBox();
            this.repetirContraseñaLabel = new System.Windows.Forms.Label();
            this.tipoDeUsuarioLabel = new System.Windows.Forms.Label();
            this.rolesCB = new System.Windows.Forms.ComboBox();
            this.cargarUsuarioButton = new System.Windows.Forms.Button();
            this.tbContraseña = new System.Windows.Forms.TextBox();
            this.tbUsuario = new System.Windows.Forms.TextBox();
            this.tbEmail = new System.Windows.Forms.TextBox();
            this.tbNomYApe = new System.Windows.Forms.TextBox();
            this.contraseñaLabel = new System.Windows.Forms.Label();
            this.usuarioLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.nomYApeLabel = new System.Windows.Forms.Label();
            this.gBAgregarUsuario.SuspendLayout();
            this.SuspendLayout();
            // 
            // gBAgregarUsuario
            // 
            this.gBAgregarUsuario.Controls.Add(this.repetirContraseñaTB);
            this.gBAgregarUsuario.Controls.Add(this.repetirContraseñaLabel);
            this.gBAgregarUsuario.Controls.Add(this.tipoDeUsuarioLabel);
            this.gBAgregarUsuario.Controls.Add(this.rolesCB);
            this.gBAgregarUsuario.Controls.Add(this.cargarUsuarioButton);
            this.gBAgregarUsuario.Controls.Add(this.tbContraseña);
            this.gBAgregarUsuario.Controls.Add(this.tbUsuario);
            this.gBAgregarUsuario.Controls.Add(this.tbEmail);
            this.gBAgregarUsuario.Controls.Add(this.tbNomYApe);
            this.gBAgregarUsuario.Controls.Add(this.contraseñaLabel);
            this.gBAgregarUsuario.Controls.Add(this.usuarioLabel);
            this.gBAgregarUsuario.Controls.Add(this.emailLabel);
            this.gBAgregarUsuario.Controls.Add(this.nomYApeLabel);
            this.gBAgregarUsuario.Location = new System.Drawing.Point(12, 12);
            this.gBAgregarUsuario.Name = "gBAgregarUsuario";
            this.gBAgregarUsuario.Size = new System.Drawing.Size(587, 352);
            this.gBAgregarUsuario.TabIndex = 0;
            this.gBAgregarUsuario.TabStop = false;
            this.gBAgregarUsuario.Text = "Insertar Datos";
            this.gBAgregarUsuario.Enter += new System.EventHandler(this.gBAgregarUsuario_Enter);
            // 
            // repetirContraseñaTB
            // 
            this.repetirContraseñaTB.Location = new System.Drawing.Point(421, 192);
            this.repetirContraseñaTB.Margin = new System.Windows.Forms.Padding(2);
            this.repetirContraseñaTB.Name = "repetirContraseñaTB";
            this.repetirContraseñaTB.PasswordChar = '*';
            this.repetirContraseñaTB.Size = new System.Drawing.Size(121, 20);
            this.repetirContraseñaTB.TabIndex = 23;
            this.repetirContraseñaTB.Tag = "@Contraseña";
            // 
            // repetirContraseñaLabel
            // 
            this.repetirContraseñaLabel.AutoSize = true;
            this.repetirContraseñaLabel.Location = new System.Drawing.Point(304, 197);
            this.repetirContraseñaLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.repetirContraseñaLabel.Name = "repetirContraseñaLabel";
            this.repetirContraseñaLabel.Size = new System.Drawing.Size(98, 13);
            this.repetirContraseñaLabel.TabIndex = 22;
            this.repetirContraseñaLabel.Text = "Repetir Contraseña";
            // 
            // tipoDeUsuarioLabel
            // 
            this.tipoDeUsuarioLabel.AutoSize = true;
            this.tipoDeUsuarioLabel.Location = new System.Drawing.Point(304, 153);
            this.tipoDeUsuarioLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tipoDeUsuarioLabel.Name = "tipoDeUsuarioLabel";
            this.tipoDeUsuarioLabel.Size = new System.Drawing.Size(82, 13);
            this.tipoDeUsuarioLabel.TabIndex = 21;
            this.tipoDeUsuarioLabel.Text = "Tipo de Usuario";
            // 
            // rolesCB
            // 
            this.rolesCB.FormattingEnabled = true;
            this.rolesCB.Location = new System.Drawing.Point(421, 150);
            this.rolesCB.Name = "rolesCB";
            this.rolesCB.Size = new System.Drawing.Size(121, 21);
            this.rolesCB.TabIndex = 20;
            this.rolesCB.Tag = "@tipoDeUsuarioFK";
            this.rolesCB.SelectedIndexChanged += new System.EventHandler(this.rolesCB_SelectedIndexChanged);
            // 
            // cargarUsuarioButton
            // 
            this.cargarUsuarioButton.Location = new System.Drawing.Point(207, 294);
            this.cargarUsuarioButton.Margin = new System.Windows.Forms.Padding(2);
            this.cargarUsuarioButton.Name = "cargarUsuarioButton";
            this.cargarUsuarioButton.Size = new System.Drawing.Size(151, 19);
            this.cargarUsuarioButton.TabIndex = 19;
            this.cargarUsuarioButton.Text = "Agregar Usuario";
            this.cargarUsuarioButton.UseVisualStyleBackColor = true;
            this.cargarUsuarioButton.Click += new System.EventHandler(this.cargarUsuarioButton_Click_1);
            // 
            // tbContraseña
            // 
            this.tbContraseña.Location = new System.Drawing.Point(170, 192);
            this.tbContraseña.Margin = new System.Windows.Forms.Padding(2);
            this.tbContraseña.Name = "tbContraseña";
            this.tbContraseña.PasswordChar = '*';
            this.tbContraseña.Size = new System.Drawing.Size(76, 20);
            this.tbContraseña.TabIndex = 18;
            this.tbContraseña.Tag = "@Contraseña";
            // 
            // tbUsuario
            // 
            this.tbUsuario.Location = new System.Drawing.Point(170, 150);
            this.tbUsuario.Margin = new System.Windows.Forms.Padding(2);
            this.tbUsuario.Name = "tbUsuario";
            this.tbUsuario.Size = new System.Drawing.Size(76, 20);
            this.tbUsuario.TabIndex = 17;
            this.tbUsuario.Tag = "@Usuario";
            // 
            // tbEmail
            // 
            this.tbEmail.Location = new System.Drawing.Point(170, 105);
            this.tbEmail.Margin = new System.Windows.Forms.Padding(2);
            this.tbEmail.Name = "tbEmail";
            this.tbEmail.Size = new System.Drawing.Size(76, 20);
            this.tbEmail.TabIndex = 16;
            this.tbEmail.Tag = "@email";
            // 
            // tbNomYApe
            // 
            this.tbNomYApe.Location = new System.Drawing.Point(170, 40);
            this.tbNomYApe.Margin = new System.Windows.Forms.Padding(2);
            this.tbNomYApe.Name = "tbNomYApe";
            this.tbNomYApe.Size = new System.Drawing.Size(76, 20);
            this.tbNomYApe.TabIndex = 15;
            this.tbNomYApe.Tag = "@NomYApe";
            // 
            // contraseñaLabel
            // 
            this.contraseñaLabel.AutoSize = true;
            this.contraseñaLabel.Location = new System.Drawing.Point(44, 197);
            this.contraseñaLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.contraseñaLabel.Name = "contraseñaLabel";
            this.contraseñaLabel.Size = new System.Drawing.Size(61, 13);
            this.contraseñaLabel.TabIndex = 14;
            this.contraseñaLabel.Text = "Contraseña";
            // 
            // usuarioLabel
            // 
            this.usuarioLabel.AutoSize = true;
            this.usuarioLabel.Location = new System.Drawing.Point(44, 153);
            this.usuarioLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.usuarioLabel.Name = "usuarioLabel";
            this.usuarioLabel.Size = new System.Drawing.Size(43, 13);
            this.usuarioLabel.TabIndex = 13;
            this.usuarioLabel.Text = "Usuario";
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Location = new System.Drawing.Point(44, 107);
            this.emailLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(34, 13);
            this.emailLabel.TabIndex = 12;
            this.emailLabel.Text = "e-mail";
            // 
            // nomYApeLabel
            // 
            this.nomYApeLabel.AutoSize = true;
            this.nomYApeLabel.Location = new System.Drawing.Point(44, 40);
            this.nomYApeLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.nomYApeLabel.Name = "nomYApeLabel";
            this.nomYApeLabel.Size = new System.Drawing.Size(92, 13);
            this.nomYApeLabel.TabIndex = 11;
            this.nomYApeLabel.Text = "Nombre y Apellido";
            // 
            // AgregarUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.gBAgregarUsuario);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AgregarUsuario";
            this.Text = "Agregar Usuario";
            this.Load += new System.EventHandler(this.AgregarUsuario_Load);
            this.gBAgregarUsuario.ResumeLayout(false);
            this.gBAgregarUsuario.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gBAgregarUsuario;
        private System.Windows.Forms.Label tipoDeUsuarioLabel;
        private System.Windows.Forms.ComboBox rolesCB;
        private System.Windows.Forms.Button cargarUsuarioButton;
        private System.Windows.Forms.TextBox tbContraseña;
        private System.Windows.Forms.TextBox tbUsuario;
        private System.Windows.Forms.TextBox tbEmail;
        private System.Windows.Forms.TextBox tbNomYApe;
        private System.Windows.Forms.Label contraseñaLabel;
        private System.Windows.Forms.Label usuarioLabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label nomYApeLabel;
        private System.Windows.Forms.TextBox repetirContraseñaTB;
        private System.Windows.Forms.Label repetirContraseñaLabel;
    }
}