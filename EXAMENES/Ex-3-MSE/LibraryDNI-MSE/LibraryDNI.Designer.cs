namespace LibraryDNI_MSE
{
    partial class LibraryDNI
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.TxtbNdni = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CboxLdni = new System.Windows.Forms.ComboBox();
            this.BtnCalculoLetra = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(13, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(126, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "DNI del CLiente:";
            // 
            // TxtbNdni
            // 
            this.TxtbNdni.Location = new System.Drawing.Point(146, 14);
            this.TxtbNdni.MaxLength = 8;
            this.TxtbNdni.Name = "TxtbNdni";
            this.TxtbNdni.Size = new System.Drawing.Size(168, 20);
            this.TxtbNdni.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(320, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "-";
            // 
            // CboxLdni
            // 
            this.CboxLdni.FormattingEnabled = true;
            this.CboxLdni.Items.AddRange(new object[] {
            "T",
            "R",
            "W",
            "A",
            "G",
            "M",
            "Y",
            "F",
            "P",
            "D",
            "X",
            "B",
            "N",
            "J",
            "Z",
            "S",
            "Q",
            "V",
            "H",
            "L",
            "C",
            "K",
            "E"});
            this.CboxLdni.Location = new System.Drawing.Point(347, 12);
            this.CboxLdni.Name = "CboxLdni";
            this.CboxLdni.Size = new System.Drawing.Size(49, 21);
            this.CboxLdni.TabIndex = 3;
            // 
            // BtnCalculoLetra
            // 
            this.BtnCalculoLetra.BackColor = System.Drawing.Color.PaleTurquoise;
            this.BtnCalculoLetra.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCalculoLetra.Location = new System.Drawing.Point(130, 40);
            this.BtnCalculoLetra.Name = "BtnCalculoLetra";
            this.BtnCalculoLetra.Size = new System.Drawing.Size(155, 25);
            this.BtnCalculoLetra.TabIndex = 4;
            this.BtnCalculoLetra.Text = "Calcular letra del DNI";
            this.BtnCalculoLetra.UseVisualStyleBackColor = false;
            this.BtnCalculoLetra.Click += new System.EventHandler(this.BtnCalculoLetra_Click);
            // 
            // LibraryDNI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSteelBlue;
            this.Controls.Add(this.BtnCalculoLetra);
            this.Controls.Add(this.CboxLdni);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TxtbNdni);
            this.Controls.Add(this.label1);
            this.Name = "LibraryDNI";
            this.Size = new System.Drawing.Size(432, 90);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtbNdni;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CboxLdni;
        private System.Windows.Forms.Button BtnCalculoLetra;
    }
}
