namespace Taller_II_Final
{
    partial class RealizarBackupBaseDeDatos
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
            this.backupGB = new System.Windows.Forms.GroupBox();
            this.direccionLabel = new System.Windows.Forms.Label();
            this.realizarButton = new System.Windows.Forms.Button();
            this.backupOFD = new System.Windows.Forms.OpenFileDialog();
            this.backUpSFD = new System.Windows.Forms.SaveFileDialog();
            this.fileTB = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.backupGB.SuspendLayout();
            this.SuspendLayout();
            // 
            // backupGB
            // 
            this.backupGB.Controls.Add(this.button1);
            this.backupGB.Controls.Add(this.fileTB);
            this.backupGB.Controls.Add(this.realizarButton);
            this.backupGB.Controls.Add(this.direccionLabel);
            this.backupGB.Location = new System.Drawing.Point(143, 85);
            this.backupGB.Name = "backupGB";
            this.backupGB.Size = new System.Drawing.Size(454, 268);
            this.backupGB.TabIndex = 0;
            this.backupGB.TabStop = false;
            this.backupGB.Text = "Realizar Backup";
            // 
            // direccionLabel
            // 
            this.direccionLabel.AutoSize = true;
            this.direccionLabel.Location = new System.Drawing.Point(6, 133);
            this.direccionLabel.Name = "direccionLabel";
            this.direccionLabel.Size = new System.Drawing.Size(35, 13);
            this.direccionLabel.TabIndex = 0;
            this.direccionLabel.Text = "label1";
            // 
            // realizarButton
            // 
            this.realizarButton.Location = new System.Drawing.Point(87, 215);
            this.realizarButton.Name = "realizarButton";
            this.realizarButton.Size = new System.Drawing.Size(200, 23);
            this.realizarButton.TabIndex = 1;
            this.realizarButton.Text = "Realizar Backup";
            this.realizarButton.UseVisualStyleBackColor = true;
            this.realizarButton.Click += new System.EventHandler(this.realizarButton_Click);
            // 
            // backupOFD
            // 
            this.backupOFD.DefaultExt = "bak";
            this.backupOFD.FileName = "openFileDialog1";
            this.backupOFD.Filter = ".bak files(*.bak)|";
            // 
            // backUpSFD
            // 
            this.backUpSFD.DefaultExt = "bak";
            this.backUpSFD.Filter = ".bak files(*.bak)|";
            // 
            // fileTB
            // 
            this.fileTB.Location = new System.Drawing.Point(47, 130);
            this.fileTB.Name = "fileTB";
            this.fileTB.Size = new System.Drawing.Size(312, 20);
            this.fileTB.TabIndex = 2;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(365, 130);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(78, 23);
            this.button1.TabIndex = 3;
            this.button1.Text = "Inspeccionar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // RealizarBackupBaseDeDatos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.backupGB);
            this.Name = "RealizarBackupBaseDeDatos";
            this.Text = "RealizarBackupBaseDeDatos";
            this.backupGB.ResumeLayout(false);
            this.backupGB.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox backupGB;
        private System.Windows.Forms.Label direccionLabel;
        private System.Windows.Forms.Button realizarButton;
        private System.Windows.Forms.OpenFileDialog backupOFD;
        private System.Windows.Forms.SaveFileDialog backUpSFD;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox fileTB;
    }
}