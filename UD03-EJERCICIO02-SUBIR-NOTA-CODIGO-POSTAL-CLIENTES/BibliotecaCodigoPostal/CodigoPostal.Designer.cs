namespace BibliotecaCodigoPostal
{
    partial class CodigoPostal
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
            this.TxtbBuscar = new System.Windows.Forms.TextBox();
            this.BtnBuscar = new System.Windows.Forms.Button();
            this.LboxCodigos = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CboxCodigos = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.label1.Location = new System.Drawing.Point(11, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Buscar Código Postal:";
            // 
            // TxtbBuscar
            // 
            this.TxtbBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.TxtbBuscar.Location = new System.Drawing.Point(14, 33);
            this.TxtbBuscar.MaxLength = 5;
            this.TxtbBuscar.Name = "TxtbBuscar";
            this.TxtbBuscar.Size = new System.Drawing.Size(206, 26);
            this.TxtbBuscar.TabIndex = 1;
            // 
            // BtnBuscar
            // 
            this.BtnBuscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.BtnBuscar.Location = new System.Drawing.Point(226, 30);
            this.BtnBuscar.Name = "BtnBuscar";
            this.BtnBuscar.Size = new System.Drawing.Size(83, 33);
            this.BtnBuscar.TabIndex = 2;
            this.BtnBuscar.Text = "Buscar";
            this.BtnBuscar.UseVisualStyleBackColor = true;
            this.BtnBuscar.Click += new System.EventHandler(this.BtnBuscar_Click);
            // 
            // LboxCodigos
            // 
            this.LboxCodigos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.LboxCodigos.FormattingEnabled = true;
            this.LboxCodigos.ItemHeight = 20;
            this.LboxCodigos.Location = new System.Drawing.Point(18, 65);
            this.LboxCodigos.Name = "LboxCodigos";
            this.LboxCodigos.Size = new System.Drawing.Size(202, 124);
            this.LboxCodigos.TabIndex = 3;
            this.LboxCodigos.Visible = false;
            this.LboxCodigos.SelectedIndexChanged += new System.EventHandler(this.LboxCodigos_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label2.Location = new System.Drawing.Point(14, 196);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "Codigo postal:";
            // 
            // CboxCodigos
            // 
            this.CboxCodigos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboxCodigos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.CboxCodigos.FormattingEnabled = true;
            this.CboxCodigos.Location = new System.Drawing.Point(18, 219);
            this.CboxCodigos.Name = "CboxCodigos";
            this.CboxCodigos.Size = new System.Drawing.Size(202, 28);
            this.CboxCodigos.TabIndex = 5;
            // 
            // CodigoPostal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.CboxCodigos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LboxCodigos);
            this.Controls.Add(this.BtnBuscar);
            this.Controls.Add(this.TxtbBuscar);
            this.Controls.Add(this.label1);
            this.Name = "CodigoPostal";
            this.Size = new System.Drawing.Size(327, 266);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtbBuscar;
        private System.Windows.Forms.Button BtnBuscar;
        private System.Windows.Forms.ListBox LboxCodigos;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CboxCodigos;
    }
}
