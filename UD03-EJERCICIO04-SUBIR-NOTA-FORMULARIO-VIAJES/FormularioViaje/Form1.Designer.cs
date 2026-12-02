namespace FormularioViaje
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
            this.GboxFechas = new System.Windows.Forms.GroupBox();
            this.fechasViaje1 = new BibliotecaFechasViajes.FechasViaje();
            this.GboxCliente = new System.Windows.Forms.GroupBox();
            this.NudPrecio = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.TxtbCliente = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnCargar = new System.Windows.Forms.Button();
            this.BtnResetear = new System.Windows.Forms.Button();
            this.GboxTicket = new System.Windows.Forms.GroupBox();
            this.LblTicketCliente = new System.Windows.Forms.Label();
            this.LblTicketDestino = new System.Windows.Forms.Label();
            this.LblTicketPrecio = new System.Windows.Forms.Label();
            this.LblTicketInicio = new System.Windows.Forms.Label();
            this.LblTicketFin = new System.Windows.Forms.Label();
            this.CboxDestino = new System.Windows.Forms.ComboBox();
            this.GboxFechas.SuspendLayout();
            this.GboxCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudPrecio)).BeginInit();
            this.GboxTicket.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(23, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(599, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "FORMULARIO DE REGISTRO DE VIAJE";
            // 
            // GboxFechas
            // 
            this.GboxFechas.Controls.Add(this.fechasViaje1);
            this.GboxFechas.Location = new System.Drawing.Point(49, 262);
            this.GboxFechas.Name = "GboxFechas";
            this.GboxFechas.Size = new System.Drawing.Size(342, 176);
            this.GboxFechas.TabIndex = 2;
            this.GboxFechas.TabStop = false;
            this.GboxFechas.Text = "Fechas del Viaje";
            // 
            // fechasViaje1
            // 
            this.fechasViaje1.DateFin = new System.DateTime(2026, 12, 2, 13, 15, 32, 776);
            this.fechasViaje1.DateInicio = new System.DateTime(2026, 12, 2, 13, 15, 32, 776);
            this.fechasViaje1.Location = new System.Drawing.Point(6, 21);
            this.fechasViaje1.Name = "fechasViaje1";
            this.fechasViaje1.Size = new System.Drawing.Size(336, 143);
            this.fechasViaje1.TabIndex = 0;
            // 
            // GboxCliente
            // 
            this.GboxCliente.Controls.Add(this.CboxDestino);
            this.GboxCliente.Controls.Add(this.NudPrecio);
            this.GboxCliente.Controls.Add(this.label4);
            this.GboxCliente.Controls.Add(this.label3);
            this.GboxCliente.Controls.Add(this.TxtbCliente);
            this.GboxCliente.Controls.Add(this.label2);
            this.GboxCliente.Location = new System.Drawing.Point(49, 74);
            this.GboxCliente.Name = "GboxCliente";
            this.GboxCliente.Size = new System.Drawing.Size(342, 163);
            this.GboxCliente.TabIndex = 3;
            this.GboxCliente.TabStop = false;
            this.GboxCliente.Text = "Datos del cliente";
            // 
            // NudPrecio
            // 
            this.NudPrecio.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.NudPrecio.Location = new System.Drawing.Point(94, 117);
            this.NudPrecio.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.NudPrecio.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.NudPrecio.Name = "NudPrecio";
            this.NudPrecio.Size = new System.Drawing.Size(173, 22);
            this.NudPrecio.TabIndex = 5;
            this.NudPrecio.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(19, 119);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(49, 16);
            this.label4.TabIndex = 4;
            this.label4.Text = "Precio:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(19, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(56, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Destino:";
            // 
            // TxtbCliente
            // 
            this.TxtbCliente.Location = new System.Drawing.Point(94, 26);
            this.TxtbCliente.Name = "TxtbCliente";
            this.TxtbCliente.Size = new System.Drawing.Size(173, 22);
            this.TxtbCliente.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Cliente:";
            // 
            // BtnCargar
            // 
            this.BtnCargar.Location = new System.Drawing.Point(45, 452);
            this.BtnCargar.Name = "BtnCargar";
            this.BtnCargar.Size = new System.Drawing.Size(151, 26);
            this.BtnCargar.TabIndex = 4;
            this.BtnCargar.Text = "Cargar Datos Vuelo";
            this.BtnCargar.UseVisualStyleBackColor = true;
            this.BtnCargar.Click += new System.EventHandler(this.BtnCargar_Click);
            // 
            // BtnResetear
            // 
            this.BtnResetear.Location = new System.Drawing.Point(222, 452);
            this.BtnResetear.Name = "BtnResetear";
            this.BtnResetear.Size = new System.Drawing.Size(169, 26);
            this.BtnResetear.TabIndex = 5;
            this.BtnResetear.Text = "Resetear Formulario";
            this.BtnResetear.UseVisualStyleBackColor = true;
            this.BtnResetear.Click += new System.EventHandler(this.BtnResetear_Click);
            // 
            // GboxTicket
            // 
            this.GboxTicket.Controls.Add(this.LblTicketFin);
            this.GboxTicket.Controls.Add(this.LblTicketInicio);
            this.GboxTicket.Controls.Add(this.LblTicketPrecio);
            this.GboxTicket.Controls.Add(this.LblTicketDestino);
            this.GboxTicket.Controls.Add(this.LblTicketCliente);
            this.GboxTicket.Location = new System.Drawing.Point(442, 152);
            this.GboxTicket.Name = "GboxTicket";
            this.GboxTicket.Size = new System.Drawing.Size(200, 232);
            this.GboxTicket.TabIndex = 6;
            this.GboxTicket.TabStop = false;
            this.GboxTicket.Text = "Resumen del Ticket";
            this.GboxTicket.Visible = false;
            // 
            // LblTicketCliente
            // 
            this.LblTicketCliente.AutoSize = true;
            this.LblTicketCliente.Location = new System.Drawing.Point(20, 39);
            this.LblTicketCliente.Name = "LblTicketCliente";
            this.LblTicketCliente.Size = new System.Drawing.Size(85, 16);
            this.LblTicketCliente.TabIndex = 0;
            this.LblTicketCliente.Text = "TicketCliente";
            // 
            // LblTicketDestino
            // 
            this.LblTicketDestino.AutoSize = true;
            this.LblTicketDestino.Location = new System.Drawing.Point(20, 84);
            this.LblTicketDestino.Name = "LblTicketDestino";
            this.LblTicketDestino.Size = new System.Drawing.Size(90, 16);
            this.LblTicketDestino.TabIndex = 1;
            this.LblTicketDestino.Text = "TicketDestino";
            // 
            // LblTicketPrecio
            // 
            this.LblTicketPrecio.AutoSize = true;
            this.LblTicketPrecio.Location = new System.Drawing.Point(20, 110);
            this.LblTicketPrecio.Name = "LblTicketPrecio";
            this.LblTicketPrecio.Size = new System.Drawing.Size(83, 16);
            this.LblTicketPrecio.TabIndex = 2;
            this.LblTicketPrecio.Text = "TicketPrecio";
            // 
            // LblTicketInicio
            // 
            this.LblTicketInicio.AutoSize = true;
            this.LblTicketInicio.Location = new System.Drawing.Point(20, 159);
            this.LblTicketInicio.Name = "LblTicketInicio";
            this.LblTicketInicio.Size = new System.Drawing.Size(75, 16);
            this.LblTicketInicio.TabIndex = 3;
            this.LblTicketInicio.Text = "TicketInicio";
            // 
            // LblTicketFin
            // 
            this.LblTicketFin.AutoSize = true;
            this.LblTicketFin.Location = new System.Drawing.Point(20, 185);
            this.LblTicketFin.Name = "LblTicketFin";
            this.LblTicketFin.Size = new System.Drawing.Size(62, 16);
            this.LblTicketFin.TabIndex = 4;
            this.LblTicketFin.Text = "TicketFin";
            // 
            // CboxDestino
            // 
            this.CboxDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboxDestino.FormattingEnabled = true;
            this.CboxDestino.Items.AddRange(new object[] {
            "Francia",
            "Japón",
            "Italia",
            "México",
            "Islandia"});
            this.CboxDestino.Location = new System.Drawing.Point(94, 73);
            this.CboxDestino.Name = "CboxDestino";
            this.CboxDestino.Size = new System.Drawing.Size(173, 24);
            this.CboxDestino.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(695, 496);
            this.Controls.Add(this.GboxTicket);
            this.Controls.Add(this.BtnResetear);
            this.Controls.Add(this.BtnCargar);
            this.Controls.Add(this.GboxCliente);
            this.Controls.Add(this.GboxFechas);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "VIAJES COMARES";
            this.GboxFechas.ResumeLayout(false);
            this.GboxCliente.ResumeLayout(false);
            this.GboxCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NudPrecio)).EndInit();
            this.GboxTicket.ResumeLayout(false);
            this.GboxTicket.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox GboxFechas;
        private System.Windows.Forms.GroupBox GboxCliente;
        private System.Windows.Forms.TextBox TxtbCliente;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown NudPrecio;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private BibliotecaFechasViajes.FechasViaje fechasViaje1;
        private System.Windows.Forms.Button BtnCargar;
        private System.Windows.Forms.Button BtnResetear;
        private System.Windows.Forms.GroupBox GboxTicket;
        private System.Windows.Forms.Label LblTicketFin;
        private System.Windows.Forms.Label LblTicketInicio;
        private System.Windows.Forms.Label LblTicketPrecio;
        private System.Windows.Forms.Label LblTicketDestino;
        private System.Windows.Forms.Label LblTicketCliente;
        private System.Windows.Forms.ComboBox CboxDestino;
    }
}

