namespace FormularioCliente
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
            this.label2 = new System.Windows.Forms.Label();
            this.TxtbNombre = new System.Windows.Forms.TextBox();
            this.TxtbApellidos = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.GboxCodigoPostal = new System.Windows.Forms.GroupBox();
            this.codigoPostal1 = new BibliotecaCodigoPostal.CodigoPostal();
            this.BtnEnviar = new System.Windows.Forms.Button();
            this.GboxResultados = new System.Windows.Forms.GroupBox();
            this.BtnCerrar = new System.Windows.Forms.Button();
            this.LblCodigo = new System.Windows.Forms.Label();
            this.LblApellido = new System.Windows.Forms.Label();
            this.LblNombre = new System.Windows.Forms.Label();
            this.GboxCodigoPostal.SuspendLayout();
            this.GboxResultados.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(36, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(250, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "FORMULARIO CLIENTE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nombre";
            // 
            // TxtbNombre
            // 
            this.TxtbNombre.Location = new System.Drawing.Point(111, 75);
            this.TxtbNombre.Name = "TxtbNombre";
            this.TxtbNombre.Size = new System.Drawing.Size(117, 22);
            this.TxtbNombre.TabIndex = 2;
            // 
            // TxtbApellidos
            // 
            this.TxtbApellidos.Location = new System.Drawing.Point(111, 111);
            this.TxtbApellidos.Name = "TxtbApellidos";
            this.TxtbApellidos.Size = new System.Drawing.Size(117, 22);
            this.TxtbApellidos.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 114);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Apellidos";
            // 
            // GboxCodigoPostal
            // 
            this.GboxCodigoPostal.Controls.Add(this.codigoPostal1);
            this.GboxCodigoPostal.Location = new System.Drawing.Point(41, 164);
            this.GboxCodigoPostal.Name = "GboxCodigoPostal";
            this.GboxCodigoPostal.Size = new System.Drawing.Size(355, 290);
            this.GboxCodigoPostal.TabIndex = 5;
            this.GboxCodigoPostal.TabStop = false;
            this.GboxCodigoPostal.Text = "Código Postal";
            // 
            // codigoPostal1
            // 
            this.codigoPostal1.CodigoSeleccionado = "28001";
            this.codigoPostal1.Location = new System.Drawing.Point(16, 22);
            this.codigoPostal1.Name = "codigoPostal1";
            this.codigoPostal1.Size = new System.Drawing.Size(327, 266);
            this.codigoPostal1.TabIndex = 0;
            // 
            // BtnEnviar
            // 
            this.BtnEnviar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.BtnEnviar.Location = new System.Drawing.Point(57, 472);
            this.BtnEnviar.Name = "BtnEnviar";
            this.BtnEnviar.Size = new System.Drawing.Size(100, 31);
            this.BtnEnviar.TabIndex = 6;
            this.BtnEnviar.Text = "Enviar";
            this.BtnEnviar.UseVisualStyleBackColor = true;
            this.BtnEnviar.Click += new System.EventHandler(this.BtnEnviar_Click);
            // 
            // GboxResultados
            // 
            this.GboxResultados.Controls.Add(this.BtnCerrar);
            this.GboxResultados.Controls.Add(this.LblCodigo);
            this.GboxResultados.Controls.Add(this.LblApellido);
            this.GboxResultados.Controls.Add(this.LblNombre);
            this.GboxResultados.Location = new System.Drawing.Point(435, 164);
            this.GboxResultados.Name = "GboxResultados";
            this.GboxResultados.Size = new System.Drawing.Size(284, 207);
            this.GboxResultados.TabIndex = 7;
            this.GboxResultados.TabStop = false;
            this.GboxResultados.Text = "Resultados";
            this.GboxResultados.Visible = false;
            // 
            // BtnCerrar
            // 
            this.BtnCerrar.Location = new System.Drawing.Point(105, 157);
            this.BtnCerrar.Name = "BtnCerrar";
            this.BtnCerrar.Size = new System.Drawing.Size(75, 23);
            this.BtnCerrar.TabIndex = 3;
            this.BtnCerrar.Text = "Cerrar";
            this.BtnCerrar.UseVisualStyleBackColor = true;
            this.BtnCerrar.Click += new System.EventHandler(this.BtnCerrar_Click);
            // 
            // LblCodigo
            // 
            this.LblCodigo.AutoSize = true;
            this.LblCodigo.Location = new System.Drawing.Point(19, 110);
            this.LblCodigo.Name = "LblCodigo";
            this.LblCodigo.Size = new System.Drawing.Size(69, 16);
            this.LblCodigo.TabIndex = 2;
            this.LblCodigo.Text = "LblCodigo";
            // 
            // LblApellido
            // 
            this.LblApellido.AutoSize = true;
            this.LblApellido.Location = new System.Drawing.Point(19, 76);
            this.LblApellido.Name = "LblApellido";
            this.LblApellido.Size = new System.Drawing.Size(75, 16);
            this.LblApellido.TabIndex = 1;
            this.LblApellido.Text = "LblApellido";
            // 
            // LblNombre
            // 
            this.LblNombre.AutoSize = true;
            this.LblNombre.Location = new System.Drawing.Point(19, 40);
            this.LblNombre.Name = "LblNombre";
            this.LblNombre.Size = new System.Drawing.Size(74, 16);
            this.LblNombre.TabIndex = 0;
            this.LblNombre.Text = "LblNombre";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(757, 533);
            this.Controls.Add(this.GboxResultados);
            this.Controls.Add(this.BtnEnviar);
            this.Controls.Add(this.GboxCodigoPostal);
            this.Controls.Add(this.TxtbApellidos);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TxtbNombre);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximumSize = new System.Drawing.Size(775, 580);
            this.MinimumSize = new System.Drawing.Size(775, 580);
            this.Name = "Form1";
            this.Text = "Form1";
            this.GboxCodigoPostal.ResumeLayout(false);
            this.GboxResultados.ResumeLayout(false);
            this.GboxResultados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TxtbNombre;
        private System.Windows.Forms.TextBox TxtbApellidos;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox GboxCodigoPostal;
        private BibliotecaCodigoPostal.CodigoPostal codigoPostal1;
        private System.Windows.Forms.Button BtnEnviar;
        private System.Windows.Forms.GroupBox GboxResultados;
        private System.Windows.Forms.Button BtnCerrar;
        private System.Windows.Forms.Label LblCodigo;
        private System.Windows.Forms.Label LblApellido;
        private System.Windows.Forms.Label LblNombre;
    }
}

