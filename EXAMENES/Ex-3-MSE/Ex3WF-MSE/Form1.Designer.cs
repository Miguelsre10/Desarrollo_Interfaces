namespace Ex3WF_MSE
{
    partial class Form1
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.BtnMostrar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.libraryDNI1 = new LibraryDNI_MSE.LibraryDNI();
            this.BtnCerrar = new System.Windows.Forms.Button();
            this.LblDni = new System.Windows.Forms.Label();
            this.GboxCliente = new System.Windows.Forms.GroupBox();
            this.GboxCliente.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.label1.ForeColor = System.Drawing.Color.Sienna;
            this.label1.Location = new System.Drawing.Point(139, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(491, 96);
            this.label1.TabIndex = 0;
            this.label1.Text = "GIMNASIO DEL PATRONATO DE DEPORTES";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BtnMostrar
            // 
            this.BtnMostrar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.BtnMostrar.Location = new System.Drawing.Point(0, 422);
            this.BtnMostrar.Name = "BtnMostrar";
            this.BtnMostrar.Size = new System.Drawing.Size(800, 28);
            this.BtnMostrar.TabIndex = 1;
            this.BtnMostrar.Text = "Mostrar DNI del cliente";
            this.BtnMostrar.UseVisualStyleBackColor = true;
            this.BtnMostrar.Click += new System.EventHandler(this.BtnMostrar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F);
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(155, 143);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(447, 29);
            this.label2.TabIndex = 2;
            this.label2.Text = "DNI DE LOS CLIENTES DEL GIMNASIO";
            // 
            // libraryDNI1
            // 
            this.libraryDNI1.BackColor = System.Drawing.Color.SeaGreen;
            this.libraryDNI1.Location = new System.Drawing.Point(164, 175);
            this.libraryDNI1.Name = "libraryDNI1";
            this.libraryDNI1.Size = new System.Drawing.Size(432, 90);
            this.libraryDNI1.TabIndex = 3;
            // 
            // BtnCerrar
            // 
            this.BtnCerrar.Location = new System.Drawing.Point(29, 83);
            this.BtnCerrar.Name = "BtnCerrar";
            this.BtnCerrar.Size = new System.Drawing.Size(115, 25);
            this.BtnCerrar.TabIndex = 1;
            this.BtnCerrar.Text = "Ocultar";
            this.BtnCerrar.UseVisualStyleBackColor = true;
            this.BtnCerrar.Click += new System.EventHandler(this.BtnCerrar_Click);
            // 
            // LblDni
            // 
            this.LblDni.AutoSize = true;
            this.LblDni.BackColor = System.Drawing.SystemColors.Info;
            this.LblDni.Font = new System.Drawing.Font("Microsoft Sans Serif", 28F);
            this.LblDni.Location = new System.Drawing.Point(21, 33);
            this.LblDni.Name = "LblDni";
            this.LblDni.Size = new System.Drawing.Size(58, 44);
            this.LblDni.TabIndex = 0;
            this.LblDni.Text = "lbl";
            // 
            // GboxCliente
            // 
            this.GboxCliente.BackColor = System.Drawing.Color.RoyalBlue;
            this.GboxCliente.Controls.Add(this.BtnCerrar);
            this.GboxCliente.Controls.Add(this.LblDni);
            this.GboxCliente.Location = new System.Drawing.Point(164, 281);
            this.GboxCliente.Name = "GboxCliente";
            this.GboxCliente.Size = new System.Drawing.Size(432, 129);
            this.GboxCliente.TabIndex = 5;
            this.GboxCliente.TabStop = false;
            this.GboxCliente.Text = "DNI del cliente";
            this.GboxCliente.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.GboxCliente);
            this.Controls.Add(this.libraryDNI1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnMostrar);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.GboxCliente.ResumeLayout(false);
            this.GboxCliente.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnMostrar;
        private System.Windows.Forms.Label label2;
        private LibraryDNI_MSE.LibraryDNI libraryDNI1;
        private System.Windows.Forms.Label LblDni;
        private System.Windows.Forms.Button BtnCerrar;
        private System.Windows.Forms.GroupBox GboxCliente;
    }
}

