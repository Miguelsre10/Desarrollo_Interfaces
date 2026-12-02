namespace EJERCICIO1_APP_NUTRICION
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
            this.libraryIMC1 = new EJERCICIO1_BibliotecaIMC.LibraryIMC();
            this.label1 = new System.Windows.Forms.Label();
            this.TxtbNombre = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.DtpFecha = new System.Windows.Forms.DateTimePicker();
            this.BtnGuardar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.LboxHistorial = new System.Windows.Forms.ListBox();
            this.LblN_Consultas = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // libraryIMC1
            // 
            this.libraryIMC1.Location = new System.Drawing.Point(13, 92);
            this.libraryIMC1.Name = "libraryIMC1";
            this.libraryIMC1.Size = new System.Drawing.Size(358, 222);
            this.libraryIMC1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Nombre del paciente:";
            // 
            // TxtbNombre
            // 
            this.TxtbNombre.Location = new System.Drawing.Point(173, 29);
            this.TxtbNombre.Name = "TxtbNombre";
            this.TxtbNombre.Size = new System.Drawing.Size(166, 22);
            this.TxtbNombre.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(29, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 16);
            this.label2.TabIndex = 3;
            this.label2.Text = "Fecha de la consulta:";
            // 
            // DtpFecha
            // 
            this.DtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.DtpFecha.Location = new System.Drawing.Point(173, 63);
            this.DtpFecha.Name = "DtpFecha";
            this.DtpFecha.Size = new System.Drawing.Size(166, 22);
            this.DtpFecha.TabIndex = 4;
            // 
            // BtnGuardar
            // 
            this.BtnGuardar.Location = new System.Drawing.Point(88, 341);
            this.BtnGuardar.Name = "BtnGuardar";
            this.BtnGuardar.Size = new System.Drawing.Size(174, 31);
            this.BtnGuardar.TabIndex = 5;
            this.BtnGuardar.Text = "Guardar Consulta";
            this.BtnGuardar.UseVisualStyleBackColor = true;
            this.BtnGuardar.Click += new System.EventHandler(this.BtnGuardar_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(377, 93);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Historial:";
            // 
            // LboxHistorial
            // 
            this.LboxHistorial.FormattingEnabled = true;
            this.LboxHistorial.ItemHeight = 16;
            this.LboxHistorial.Location = new System.Drawing.Point(377, 112);
            this.LboxHistorial.Name = "LboxHistorial";
            this.LboxHistorial.Size = new System.Drawing.Size(381, 260);
            this.LboxHistorial.TabIndex = 7;
            // 
            // LblN_Consultas
            // 
            this.LblN_Consultas.AutoSize = true;
            this.LblN_Consultas.Location = new System.Drawing.Point(380, 393);
            this.LblN_Consultas.Name = "LblN_Consultas";
            this.LblN_Consultas.Size = new System.Drawing.Size(148, 16);
            this.LblN_Consultas.TabIndex = 8;
            this.LblN_Consultas.Text = "Consultas guardadas: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LblN_Consultas);
            this.Controls.Add(this.LboxHistorial);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.BtnGuardar);
            this.Controls.Add(this.DtpFecha);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TxtbNombre);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.libraryIMC1);
            this.Name = "Form1";
            this.Text = "AppNutricion - Consultas IMC";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private EJERCICIO1_BibliotecaIMC.LibraryIMC libraryIMC1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtbNombre;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker DtpFecha;
        private System.Windows.Forms.Button BtnGuardar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox LboxHistorial;
        private System.Windows.Forms.Label LblN_Consultas;
    }
}

