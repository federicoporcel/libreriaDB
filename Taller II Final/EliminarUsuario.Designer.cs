namespace Taller_II_Final
{
    partial class EliminarUsuario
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
            this.nomYAPeLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.usuarioLabel = new System.Windows.Forms.Label();
            this.idLabel = new System.Windows.Forms.Label();
            this.contraseñaLabel = new System.Windows.Forms.Label();
            this.eliminarButton = new System.Windows.Forms.Button();
            this.filterLabel = new System.Windows.Forms.Label();
            this.filterTB = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVUsuarios)).BeginInit();
            this.SuspendLayout();
            // 
            // dGVUsuarios
            // 
            this.dGVUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVUsuarios.Location = new System.Drawing.Point(58, 279);
            this.dGVUsuarios.Name = "dGVUsuarios";
            this.dGVUsuarios.ReadOnly = true;
            this.dGVUsuarios.Size = new System.Drawing.Size(629, 150);
            this.dGVUsuarios.TabIndex = 1;
            this.dGVUsuarios.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dGVUsuarios_CellContentClick);
            // 
            // nomYAPeLabel
            // 
            this.nomYAPeLabel.AutoSize = true;
            this.nomYAPeLabel.Location = new System.Drawing.Point(153, 83);
            this.nomYAPeLabel.Name = "nomYAPeLabel";
            this.nomYAPeLabel.Size = new System.Drawing.Size(53, 13);
            this.nomYAPeLabel.TabIndex = 2;
            this.nomYAPeLabel.Text = "nomYApe";
            this.nomYAPeLabel.Click += new System.EventHandler(this.nomYAPeLabel_Click);
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Location = new System.Drawing.Point(318, 83);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(31, 13);
            this.emailLabel.TabIndex = 3;
            this.emailLabel.Text = "email";
            // 
            // usuarioLabel
            // 
            this.usuarioLabel.AutoSize = true;
            this.usuarioLabel.Location = new System.Drawing.Point(455, 83);
            this.usuarioLabel.Name = "usuarioLabel";
            this.usuarioLabel.Size = new System.Drawing.Size(43, 13);
            this.usuarioLabel.TabIndex = 4;
            this.usuarioLabel.Text = "Usuario";
            this.usuarioLabel.Click += new System.EventHandler(this.usuarioLabel_Click);
            // 
            // idLabel
            // 
            this.idLabel.AutoSize = true;
            this.idLabel.Location = new System.Drawing.Point(23, 83);
            this.idLabel.Name = "idLabel";
            this.idLabel.Size = new System.Drawing.Size(16, 13);
            this.idLabel.TabIndex = 5;
            this.idLabel.Text = "Id";
            // 
            // contraseñaLabel
            // 
            this.contraseñaLabel.AutoSize = true;
            this.contraseñaLabel.Location = new System.Drawing.Point(535, 83);
            this.contraseñaLabel.Name = "contraseñaLabel";
            this.contraseñaLabel.Size = new System.Drawing.Size(61, 13);
            this.contraseñaLabel.TabIndex = 6;
            this.contraseñaLabel.Text = "Contraseña";
            // 
            // eliminarButton
            // 
            this.eliminarButton.Location = new System.Drawing.Point(301, 155);
            this.eliminarButton.Name = "eliminarButton";
            this.eliminarButton.Size = new System.Drawing.Size(104, 33);
            this.eliminarButton.TabIndex = 7;
            this.eliminarButton.Tag = "Eliminar";
            this.eliminarButton.Text = "Eliminar";
            this.eliminarButton.UseVisualStyleBackColor = true;
            this.eliminarButton.Click += new System.EventHandler(this.eliminarButton_Click);
            // 
            // filterLabel
            // 
            this.filterLabel.AutoSize = true;
            this.filterLabel.Location = new System.Drawing.Point(65, 241);
            this.filterLabel.Name = "filterLabel";
            this.filterLabel.Size = new System.Drawing.Size(91, 13);
            this.filterLabel.TabIndex = 27;
            this.filterLabel.Text = "Filtrar Por Nombre";
            // 
            // filterTB
            // 
            this.filterTB.Location = new System.Drawing.Point(262, 241);
            this.filterTB.Name = "filterTB";
            this.filterTB.Size = new System.Drawing.Size(425, 20);
            this.filterTB.TabIndex = 26;
            this.filterTB.Tag = "";
            this.filterTB.TextChanged += new System.EventHandler(this.filterTB_TextChanged);
            // 
            // EliminarUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.filterLabel);
            this.Controls.Add(this.filterTB);
            this.Controls.Add(this.eliminarButton);
            this.Controls.Add(this.contraseñaLabel);
            this.Controls.Add(this.idLabel);
            this.Controls.Add(this.usuarioLabel);
            this.Controls.Add(this.emailLabel);
            this.Controls.Add(this.nomYAPeLabel);
            this.Controls.Add(this.dGVUsuarios);
            this.Name = "EliminarUsuario";
            this.Text = "EliminarUsuario";
            this.Load += new System.EventHandler(this.EliminarUsuario_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVUsuarios)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVUsuarios;
        private System.Windows.Forms.Label nomYAPeLabel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label usuarioLabel;
        private System.Windows.Forms.Label idLabel;
        private System.Windows.Forms.Label contraseñaLabel;
        private System.Windows.Forms.Button eliminarButton;
        private System.Windows.Forms.Label filterLabel;
        private System.Windows.Forms.TextBox filterTB;
    }
}