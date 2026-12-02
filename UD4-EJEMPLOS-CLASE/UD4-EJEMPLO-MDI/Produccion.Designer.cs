namespace UD4_EJEMPLO_MDI
{
    partial class Produccion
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
            this.label1 = new System.Windows.Forms.Label();
            this.McProd = new System.Windows.Forms.MonthCalendar();
            this.label2 = new System.Windows.Forms.Label();
            this.NudKilos = new System.Windows.Forms.NumericUpDown();
            this.BtnAnadir = new System.Windows.Forms.Button();
            this.LboxKilos = new System.Windows.Forms.ListBox();
            this.LblTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.NudKilos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.label1.Location = new System.Drawing.Point(128, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(647, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "PRODUCCIÓN DE LA ALMAZARA";
            // 
            // McProd
            // 
            this.McProd.Location = new System.Drawing.Point(41, 125);
            this.McProd.Name = "McProd";
            this.McProd.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(325, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Kilos molidos:";
            // 
            // NudKilos
            // 
            this.NudKilos.Location = new System.Drawing.Point(328, 144);
            this.NudKilos.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NudKilos.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudKilos.Name = "NudKilos";
            this.NudKilos.Size = new System.Drawing.Size(126, 22);
            this.NudKilos.TabIndex = 3;
            this.NudKilos.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // BtnAnadir
            // 
            this.BtnAnadir.Location = new System.Drawing.Point(476, 125);
            this.BtnAnadir.Name = "BtnAnadir";
            this.BtnAnadir.Size = new System.Drawing.Size(90, 41);
            this.BtnAnadir.TabIndex = 4;
            this.BtnAnadir.Text = "Añadir";
            this.BtnAnadir.UseVisualStyleBackColor = true;
            this.BtnAnadir.Click += new System.EventHandler(this.BtnAnadir_Click);
            // 
            // LboxKilos
            // 
            this.LboxKilos.FormattingEnabled = true;
            this.LboxKilos.ItemHeight = 16;
            this.LboxKilos.Location = new System.Drawing.Point(328, 182);
            this.LboxKilos.Name = "LboxKilos";
            this.LboxKilos.Size = new System.Drawing.Size(238, 132);
            this.LboxKilos.TabIndex = 5;
            // 
            // LblTotal
            // 
            this.LblTotal.AutoSize = true;
            this.LblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.LblTotal.Location = new System.Drawing.Point(328, 344);
            this.LblTotal.Name = "LblTotal";
            this.LblTotal.Size = new System.Drawing.Size(101, 20);
            this.LblTotal.TabIndex = 6;
            this.LblTotal.Text = "Total: 0 Kg";
            // 
            // Produccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 525);
            this.Controls.Add(this.LblTotal);
            this.Controls.Add(this.LboxKilos);
            this.Controls.Add(this.BtnAnadir);
            this.Controls.Add(this.NudKilos);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.McProd);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(870, 525);
            this.MinimumSize = new System.Drawing.Size(870, 525);
            this.Name = "Produccion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Produccion";
            ((System.ComponentModel.ISupportInitialize)(this.NudKilos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MonthCalendar McProd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown NudKilos;
        private System.Windows.Forms.Button BtnAnadir;
        private System.Windows.Forms.ListBox LboxKilos;
        private System.Windows.Forms.Label LblTotal;
    }
}