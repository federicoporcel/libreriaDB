namespace Taller_II_Final
{
    partial class InsertarMetodoDePago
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
            this.descripciónTB = new System.Windows.Forms.TextBox();
            this.metodoLabel = new System.Windows.Forms.Label();
            this.insertarButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // descripciónTB
            // 
            this.descripciónTB.Location = new System.Drawing.Point(401, 200);
            this.descripciónTB.Name = "descripciónTB";
            this.descripciónTB.Size = new System.Drawing.Size(177, 20);
            this.descripciónTB.TabIndex = 0;
            // 
            // metodoLabel
            // 
            this.metodoLabel.AutoSize = true;
            this.metodoLabel.Location = new System.Drawing.Point(180, 203);
            this.metodoLabel.Name = "metodoLabel";
            this.metodoLabel.Size = new System.Drawing.Size(123, 13);
            this.metodoLabel.TabIndex = 1;
            this.metodoLabel.Text = "Inserte Método De Pago";
            // 
            // insertarButton
            // 
            this.insertarButton.Location = new System.Drawing.Point(324, 322);
            this.insertarButton.Name = "insertarButton";
            this.insertarButton.Size = new System.Drawing.Size(75, 30);
            this.insertarButton.TabIndex = 2;
            this.insertarButton.Text = "Insertar";
            this.insertarButton.UseVisualStyleBackColor = true;
            this.insertarButton.Click += new System.EventHandler(this.insertarButton_Click);
            // 
            // InsertarMetodoDePago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.insertarButton);
            this.Controls.Add(this.metodoLabel);
            this.Controls.Add(this.descripciónTB);
            this.Name = "InsertarMetodoDePago";
            this.Text = "InsertarMetodoDePago";
            this.Load += new System.EventHandler(this.InsertarMetodoDePago_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox descripciónTB;
        private System.Windows.Forms.Label metodoLabel;
        private System.Windows.Forms.Button insertarButton;
    }
}