namespace EJERCICIO1_BibliotecaIMC
{
    partial class LibraryIMC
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
            this.TxtbPeso = new System.Windows.Forms.TextBox();
            this.TxtbAltura = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.LblImc = new System.Windows.Forms.Label();
            this.LboxCategorias = new System.Windows.Forms.ListBox();
            this.BtnCalcular = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Peso (kg):";
            // 
            // TxtbPeso
            // 
            this.TxtbPeso.Location = new System.Drawing.Point(93, 17);
            this.TxtbPeso.Name = "TxtbPeso";
            this.TxtbPeso.Size = new System.Drawing.Size(156, 22);
            this.TxtbPeso.TabIndex = 1;
            // 
            // TxtbAltura
            // 
            this.TxtbAltura.Location = new System.Drawing.Point(93, 45);
            this.TxtbAltura.Name = "TxtbAltura";
            this.TxtbAltura.Size = new System.Drawing.Size(156, 22);
            this.TxtbAltura.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Altura (cm):";
            // 
            // LblImc
            // 
            this.LblImc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblImc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.LblImc.Location = new System.Drawing.Point(66, 85);
            this.LblImc.Name = "LblImc";
            this.LblImc.Size = new System.Drawing.Size(219, 44);
            this.LblImc.TabIndex = 4;
            this.LblImc.Text = "IMC:";
            this.LblImc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LboxCategorias
            // 
            this.LboxCategorias.FormattingEnabled = true;
            this.LboxCategorias.ItemHeight = 16;
            this.LboxCategorias.Items.AddRange(new object[] {
            "Bajo peso",
            "Normal",
            "Sobrepeso",
            "Obesidad"});
            this.LboxCategorias.Location = new System.Drawing.Point(66, 141);
            this.LboxCategorias.Name = "LboxCategorias";
            this.LboxCategorias.Size = new System.Drawing.Size(219, 68);
            this.LboxCategorias.TabIndex = 5;
            // 
            // BtnCalcular
            // 
            this.BtnCalcular.Location = new System.Drawing.Point(265, 21);
            this.BtnCalcular.Name = "BtnCalcular";
            this.BtnCalcular.Size = new System.Drawing.Size(75, 45);
            this.BtnCalcular.TabIndex = 6;
            this.BtnCalcular.Text = "Calcular";
            this.BtnCalcular.UseVisualStyleBackColor = true;
            this.BtnCalcular.Click += new System.EventHandler(this.BtnCalcular_Click);
            // 
            // LibraryIMC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.BtnCalcular);
            this.Controls.Add(this.LboxCategorias);
            this.Controls.Add(this.LblImc);
            this.Controls.Add(this.TxtbAltura);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.TxtbPeso);
            this.Controls.Add(this.label1);
            this.Name = "LibraryIMC";
            this.Size = new System.Drawing.Size(358, 222);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TxtbPeso;
        private System.Windows.Forms.TextBox TxtbAltura;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblImc;
        private System.Windows.Forms.ListBox LboxCategorias;
        private System.Windows.Forms.Button BtnCalcular;
    }
}
