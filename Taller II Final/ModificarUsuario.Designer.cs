namespace Taller_II_Final
{
    partial class ModificarUsuario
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
            this.dGVUsuarios = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.gBModificarUsuario = new System.Windows.Forms.GroupBox();
            this.tipoDeUsuariosCB = new System.Windows.Forms.ComboBox();
            this.tipoDeUsuarioLabel = new System.Windows.Forms.Label();
            this.modificarButton = new System.Windows.Forms.Button();
            this.contraseñaTB = new System.Windows.Forms.TextBox();
            this.usuarioTB = new System.Windows.Forms.TextBox();
            this.emailTB = new System.Windows.Forms.TextBox();
            this.nomYApeTB = new System.Windows.Forms.TextBox();
            this.emailLabel = new System.Windows.Forms.Label();
            this.contraseñaLabel = new System.Windows.Forms.Label();
            this.usuarioLabel = new System.Windows.Forms.Label();
            this.NomYApeLabel = new System.Windows.Forms.Label();
            this.filterTB = new System.Windows.Forms.TextBox();
            this.filterLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dGVUsuarios)).BeginInit();
            this.gBModificarUsuario.SuspendLayout();
            this.SuspendLayout();
            // 
            // dGVUsuarios
            // 
            this.dGVUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVUsuarios.Location = new System.Drawing.Point(50, 288);
            this.dGVUsuarios.Name = "dGVUsuarios";
            this.dGVUsuarios.ReadOnly = true;
            this.dGVUsuarios.Size = new System.Drawing.Size(681, 150);
            this.dGVUsuarios.TabIndex = 0;
            this.dGVUsuarios.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVUsuarios_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(598, 254);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 10;
            this.label1.Text = "label1";
            // 
            // gBModificarUsuario
            // 
            this.gBModificarUsuario.Controls.Add(this.filterLabel);
            this.gBModificarUsuario.Controls.Add(this.filterTB);
            this.gBModificarUsuario.Controls.Add(this.tipoDeUsuariosCB);
            this.gBModificarUsuario.Controls.Add(this.tipoDeUsuarioLabel);
            this.gBModificarUsuario.Controls.Add(this.modificarButton);
            this.gBModificarUsuario.Controls.Add(this.contraseñaTB);
            this.gBModificarUsuario.Controls.Add(this.usuarioTB);
            this.gBModificarUsuario.Controls.Add(this.emailTB);
            this.gBModificarUsuario.Controls.Add(this.nomYApeTB);
            this.gBModificarUsuario.Controls.Add(this.emailLabel);
            this.gBModificarUsuario.Controls.Add(this.contraseñaLabel);
            this.gBModificarUsuario.Controls.Add(this.usuarioLabel);
            this.gBModificarUsuario.Controls.Add(this.NomYApeLabel);
            this.gBModificarUsuario.Location = new System.Drawing.Point(21, 16);
            this.gBModificarUsuario.Name = "gBModificarUsuario";
            this.gBModificarUsuario.Size = new System.Drawing.Size(778, 266);
            this.gBModificarUsuario.TabIndex = 13;
            this.gBModificarUsuario.TabStop = false;
            this.gBModificarUsuario.Text = "Modificar Usuario";
            this.gBModificarUsuario.Enter += new System.EventHandler(this.gBModificarUsuario_Enter);
            // 
            // tipoDeUsuariosCB
            // 
            this.tipoDeUsuariosCB.FormattingEnabled = true;
            this.tipoDeUsuariosCB.Location = new System.Drawing.Point(640, 103);
            this.tipoDeUsuariosCB.Name = "tipoDeUsuariosCB";
            this.tipoDeUsuariosCB.Size = new System.Drawing.Size(121, 21);
            this.tipoDeUsuariosCB.TabIndex = 23;
            this.tipoDeUsuariosCB.Tag = "@tipoDeUsuario";
            // 
            // tipoDeUsuarioLabel
            // 
            this.tipoDeUsuarioLabel.AutoSize = true;
            this.tipoDeUsuarioLabel.Location = new System.Drawing.Point(672, 38);
            this.tipoDeUsuarioLabel.Name = "tipoDeUsuarioLabel";
            this.tipoDeUsuarioLabel.Size = new System.Drawing.Size(82, 13);
            this.tipoDeUsuarioLabel.TabIndex = 22;
            this.tipoDeUsuarioLabel.Text = "Tipo de Usuario";
            // 
            // modificarButton
            // 
            this.modificarButton.Enabled = false;
            this.modificarButton.Location = new System.Drawing.Point(292, 181);
            this.modificarButton.Name = "modificarButton";
            this.modificarButton.Size = new System.Drawing.Size(103, 23);
            this.modificarButton.TabIndex = 21;
            this.modificarButton.Text = "Modificar";
            this.modificarButton.UseCompatibleTextRendering = true;
            this.modificarButton.UseVisualStyleBackColor = true;
            this.modificarButton.Visible = false;
            this.modificarButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // contraseñaTB
            // 
            this.contraseñaTB.Location = new System.Drawing.Point(516, 104);
            this.contraseñaTB.Name = "contraseñaTB";
            this.contraseñaTB.Size = new System.Drawing.Size(100, 20);
            this.contraseñaTB.TabIndex = 20;
            this.contraseñaTB.Tag = "@contraseña";
            // 
            // usuarioTB
            // 
            this.usuarioTB.Location = new System.Drawing.Point(327, 104);
            this.usuarioTB.Name = "usuarioTB";
            this.usuarioTB.Size = new System.Drawing.Size(100, 20);
            this.usuarioTB.TabIndex = 19;
            this.usuarioTB.Tag = "@usuario";
            // 
            // emailTB
            // 
            this.emailTB.Location = new System.Drawing.Point(185, 104);
            this.emailTB.Name = "emailTB";
            this.emailTB.Size = new System.Drawing.Size(100, 20);
            this.emailTB.TabIndex = 18;
            this.emailTB.Tag = "@email";
            // 
            // nomYApeTB
            // 
            this.nomYApeTB.Location = new System.Drawing.Point(33, 104);
            this.nomYApeTB.Name = "nomYApeTB";
            this.nomYApeTB.Size = new System.Drawing.Size(100, 20);
            this.nomYApeTB.TabIndex = 17;
            this.nomYApeTB.Tag = "@nomYApe";
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Location = new System.Drawing.Point(182, 38);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(31, 13);
            this.emailLabel.TabIndex = 16;
            this.emailLabel.Text = "email";
            // 
            // contraseñaLabel
            // 
            this.contraseñaLabel.AutoSize = true;
            this.contraseñaLabel.Location = new System.Drawing.Point(513, 38);
            this.contraseñaLabel.Name = "contraseñaLabel";
            this.contraseñaLabel.Size = new System.Drawing.Size(61, 13);
            this.contraseñaLabel.TabIndex = 15;
            this.contraseñaLabel.Text = "Contraseña";
            // 
            // usuarioLabel
            // 
            this.usuarioLabel.AutoSize = true;
            this.usuarioLabel.Location = new System.Drawing.Point(324, 38);
            this.usuarioLabel.Name = "usuarioLabel";
            this.usuarioLabel.Size = new System.Drawing.Size(43, 13);
            this.usuarioLabel.TabIndex = 14;
            this.usuarioLabel.Text = "Usuario";
            // 
            // NomYApeLabel
            // 
            this.NomYApeLabel.AutoSize = true;
            this.NomYApeLabel.Location = new System.Drawing.Point(52, 38);
            this.NomYApeLabel.Name = "NomYApeLabel";
            this.NomYApeLabel.Size = new System.Drawing.Size(55, 13);
            this.NomYApeLabel.TabIndex = 13;
            this.NomYApeLabel.Text = "NomYApe";
            // 
            // filterTB
            // 
            this.filterTB.Location = new System.Drawing.Point(295, 231);
            this.filterTB.Name = "filterTB";
            this.filterTB.Size = new System.Drawing.Size(302, 20);
            this.filterTB.TabIndex = 24;
            this.filterTB.Tag = "@nomYApe";
            this.filterTB.TextChanged += new System.EventHandler(this.filterTB_TextChanged);
            // 
            // filterLabel
            // 
            this.filterLabel.AutoSize = true;
            this.filterLabel.Location = new System.Drawing.Point(98, 231);
            this.filterLabel.Name = "filterLabel";
            this.filterLabel.Size = new System.Drawing.Size(91, 13);
            this.filterLabel.TabIndex = 25;
            this.filterLabel.Text = "Filtrar Por Nombre";
            // 
            // ModificarUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gBModificarUsuario);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dGVUsuarios);
            this.Name = "ModificarUsuario";
            this.Text = "ModificarUsuario";
            this.Load += new System.EventHandler(this.ModificarUsuario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVUsuarios)).EndInit();
            this.gBModificarUsuario.ResumeLayout(false);
            this.gBModificarUsuario.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVUsuarios;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gBModificarUsuario;
        private System.Windows.Forms.Label tipoDeUsuarioLabel;
        private System.Windows.Forms.Button modificarButton;
        private System.Windows.Forms.TextBox contraseñaTB;
        private System.Windows.Forms.TextBox usuarioTB;
        private System.Windows.Forms.TextBox emailTB;
        private System.Windows.Forms.TextBox nomYApeTB;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label contraseñaLabel;
        private System.Windows.Forms.Label usuarioLabel;
        private System.Windows.Forms.Label NomYApeLabel;
        private System.Windows.Forms.ComboBox tipoDeUsuariosCB;
        private System.Windows.Forms.Label filterLabel;
        private System.Windows.Forms.TextBox filterTB;
    }
}