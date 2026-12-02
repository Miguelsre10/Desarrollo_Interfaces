namespace UD1_EjercicioSubirNota_01
{
    partial class GestionActividades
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.PanelHeader = new System.Windows.Forms.Panel();
            this.LblTitle = new System.Windows.Forms.Label();
            this.ListViewActividades = new System.Windows.Forms.ListView();
            this.columnHeaderCodigo = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderNombre = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderSala = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeaderDescripcion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.PanelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelHeader
            // 
            this.PanelHeader.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.PanelHeader.Controls.Add(this.LblTitle);
            this.PanelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.PanelHeader.Location = new System.Drawing.Point(0, 0);
            this.PanelHeader.Name = "PanelHeader";
            this.PanelHeader.Size = new System.Drawing.Size(800, 60);
            this.PanelHeader.TabIndex = 0;
            // 
            // LblTitle
            // 
            this.LblTitle.AutoSize = true;
            this.LblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.LblTitle.ForeColor = System.Drawing.Color.White;
            this.LblTitle.Location = new System.Drawing.Point(20, 15);
            this.LblTitle.Name = "LblTitle";
            this.LblTitle.Size = new System.Drawing.Size(494, 29);
            this.LblTitle.TabIndex = 0;
            this.LblTitle.Text = "ACTIVIDADES DEPORTIVAS GIMNASIO OLIMPIA";
            // 
            // ListViewActividades
            // 
            this.ListViewActividades.BackColor = System.Drawing.SystemColors.Info;
            this.ListViewActividades.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeaderCodigo,
            this.columnHeaderNombre,
            this.columnHeaderSala,
            this.columnHeaderDescripcion});
            this.ListViewActividades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ListViewActividades.FullRowSelect = true;
            this.ListViewActividades.GridLines = true;
            this.ListViewActividades.HideSelection = false;
            this.ListViewActividades.Location = new System.Drawing.Point(0, 60);
            this.ListViewActividades.Name = "ListViewActividades";
            this.ListViewActividades.Size = new System.Drawing.Size(800, 390);
            this.ListViewActividades.TabIndex = 1;
            this.ListViewActividades.UseCompatibleStateImageBehavior = false;
            this.ListViewActividades.View = System.Windows.Forms.View.Details;
            // 
            // columnHeaderCodigo
            // 
            this.columnHeaderCodigo.Text = "Código";
            this.columnHeaderCodigo.Width = 80;
            // 
            // columnHeaderNombre
            // 
            this.columnHeaderNombre.Text = "Nombre";
            this.columnHeaderNombre.Width = 120;
            // 
            // columnHeaderSala
            // 
            this.columnHeaderSala.Text = "Sala";
            this.columnHeaderSala.Width = 120;
            // 
            // columnHeaderDescripcion
            // 
            this.columnHeaderDescripcion.Text = "Descripción Actividad";
            this.columnHeaderDescripcion.Width = 360;
            // 
            // GestionActividades
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ListViewActividades);
            this.Controls.Add(this.PanelHeader);
            this.Name = "GestionActividades";
            this.Text = "Actividades Deportivas";
            this.Load += new System.EventHandler(this.GestionActividades_Load);
            this.PanelHeader.ResumeLayout(false);
            this.PanelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PanelHeader;
        private System.Windows.Forms.Label LblTitle;
        private System.Windows.Forms.ListView ListViewActividades;
        private System.Windows.Forms.ColumnHeader columnHeaderCodigo;
        private System.Windows.Forms.ColumnHeader columnHeaderNombre;
        private System.Windows.Forms.ColumnHeader columnHeaderSala;
        private System.Windows.Forms.ColumnHeader columnHeaderDescripcion;
    }
}
