
namespace Taller_II_Final
{
    partial class AgregarTipoDeUsuario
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.descripcionLabel = new System.Windows.Forms.TextBox();
            this.DescripcionAAgregarLabel = new System.Windows.Forms.Label();
            this.cLBRoles = new System.Windows.Forms.CheckedListBox();
            this.agregarButton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.descripcionLabel);
            this.groupBox1.Controls.Add(this.DescripcionAAgregarLabel);
            this.groupBox1.Controls.Add(this.cLBRoles);
            this.groupBox1.Location = new System.Drawing.Point(141, 38);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(320, 221);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Roles";
            // 
            // descripcionLabel
            // 
            this.descripcionLabel.Location = new System.Drawing.Point(180, 151);
            this.descripcionLabel.Name = "descripcionLabel";
            this.descripcionLabel.Size = new System.Drawing.Size(100, 20);
            this.descripcionLabel.TabIndex = 2;
            // 
            // DescripcionAAgregarLabel
            // 
            this.DescripcionAAgregarLabel.AutoSize = true;
            this.DescripcionAAgregarLabel.Location = new System.Drawing.Point(18, 154);
            this.DescripcionAAgregarLabel.Name = "DescripcionAAgregarLabel";
            this.DescripcionAAgregarLabel.Size = new System.Drawing.Size(134, 13);
            this.DescripcionAAgregarLabel.TabIndex = 1;
            this.DescripcionAAgregarLabel.Text = "Tipo de Usuario a Agregar:";
            this.DescripcionAAgregarLabel.Click += new System.EventHandler(this.label1_Click);
            // 
            // cLBRoles
            // 
            this.cLBRoles.FormattingEnabled = true;
            this.cLBRoles.Items.AddRange(new object[] {
            "Gestionar Usuarios",
            "Gestionar Productos",
            "Gestionar Ventas"});
            this.cLBRoles.Location = new System.Drawing.Point(51, 35);
            this.cLBRoles.Margin = new System.Windows.Forms.Padding(2);
            this.cLBRoles.Name = "cLBRoles";
            this.cLBRoles.Size = new System.Drawing.Size(122, 79);
            this.cLBRoles.TabIndex = 0;
            this.cLBRoles.SelectedIndexChanged += new System.EventHandler(this.checkedListBox1_SelectedIndexChanged);
            // 
            // agregarButton
            // 
            this.agregarButton.Location = new System.Drawing.Point(264, 319);
            this.agregarButton.Name = "agregarButton";
            this.agregarButton.Size = new System.Drawing.Size(75, 23);
            this.agregarButton.TabIndex = 1;
            this.agregarButton.Text = "Aceptar";
            this.agregarButton.UseVisualStyleBackColor = true;
            this.agregarButton.Click += new System.EventHandler(this.agregarButton_Click);
            // 
            // AgregarTipoDeUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.agregarButton);
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AgregarTipoDeUsuario";
            this.Text = "Nuevo Tipo de Usuario";
            this.Load += new System.EventHandler(this.AgregarTipoDeUsuario_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckedListBox cLBRoles;
        private System.Windows.Forms.Label DescripcionAAgregarLabel;
        private System.Windows.Forms.TextBox descripcionLabel;
        private System.Windows.Forms.Button agregarButton;
    }
}