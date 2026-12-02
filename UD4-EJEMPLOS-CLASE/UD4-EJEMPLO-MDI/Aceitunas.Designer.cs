namespace UD4_EJEMPLO_MDI
{
    partial class Aceitunas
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Aceitunas));
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CbVariedad = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.NudKilos = new System.Windows.Forms.NumericUpDown();
            this.BtnCalcular = new System.Windows.Forms.Button();
            this.LbResultado = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudKilos)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            this.label1.Location = new System.Drawing.Point(40, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(746, 46);
            this.label1.TabIndex = 0;
            this.label1.Text = "TIPO DE ACEITUNA DE LA ALMAZARA";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(36, 91);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(760, 171);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(48, 289);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Variedad:";
            // 
            // CbVariedad
            // 
            this.CbVariedad.FormattingEnabled = true;
            this.CbVariedad.Items.AddRange(new object[] {
            "Picual",
            "Hojiblanca",
            "Arbequina",
            "Manzanilla"});
            this.CbVariedad.Location = new System.Drawing.Point(117, 286);
            this.CbVariedad.Name = "CbVariedad";
            this.CbVariedad.Size = new System.Drawing.Size(170, 24);
            this.CbVariedad.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(333, 289);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "Kilos:";
            // 
            // NudKilos
            // 
            this.NudKilos.Location = new System.Drawing.Point(379, 289);
            this.NudKilos.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NudKilos.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.NudKilos.Name = "NudKilos";
            this.NudKilos.Size = new System.Drawing.Size(120, 22);
            this.NudKilos.TabIndex = 5;
            this.NudKilos.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // BtnCalcular
            // 
            this.BtnCalcular.Location = new System.Drawing.Point(535, 282);
            this.BtnCalcular.Name = "BtnCalcular";
            this.BtnCalcular.Size = new System.Drawing.Size(84, 34);
            this.BtnCalcular.TabIndex = 6;
            this.BtnCalcular.Text = "Calcular";
            this.BtnCalcular.UseVisualStyleBackColor = true;
            this.BtnCalcular.Click += new System.EventHandler(this.BtnCalcular_Click);
            // 
            // LbResultado
            // 
            this.LbResultado.AutoSize = true;
            this.LbResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(254)));
            this.LbResultado.Location = new System.Drawing.Point(48, 345);
            this.LbResultado.Name = "LbResultado";
            this.LbResultado.Size = new System.Drawing.Size(0, 20);
            this.LbResultado.TabIndex = 7;
            // 
            // Aceitunas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(870, 525);
            this.Controls.Add(this.LbResultado);
            this.Controls.Add(this.BtnCalcular);
            this.Controls.Add(this.NudKilos);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CbVariedad);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximumSize = new System.Drawing.Size(870, 525);
            this.MinimumSize = new System.Drawing.Size(870, 525);
            this.Name = "Aceitunas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Aceitunas";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NudKilos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CbVariedad;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown NudKilos;
        private System.Windows.Forms.Button BtnCalcular;
        private System.Windows.Forms.Label LbResultado;
    }
}