using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD4_EJEMPLO_MDI
{
    public partial class Almazara : Form
    {
        //DECLARAMOS VARIABLES PARA FORMULARIOS HIJOS
        private Form aceitunasForm, produccionForm;


        public Almazara()
        {
            InitializeComponent();
        }

        //Key preview = true para poder hacer atajos de teclado
        private void Almazara_Load(object sender, EventArgs e)
        {
            this.KeyPreview = true;
        }

        //eventos --> clave --> key down
        private void Almazara_KeyDown(object sender, KeyEventArgs e)
        {
            // SI PULSAMOS LA COMBINACION CTRL + a
            if(e.Control && e.KeyCode== Keys.A)
            {
                aceitunasToolStripMenuItem_Click(sender, e);
            }
            // SI PULSAMOS LA COMBINACION CTRL + p
            if(e.Control && e.KeyCode== Keys.P)
            {
                produccionToolStripMenuItem_Click(sender, e);
            }
        }

        private void salirDeLaAplicacionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void aceitunasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (aceitunasForm == null)
            {
                aceitunasForm = new Aceitunas();
                aceitunasForm.MdiParent = this;
                aceitunasForm.Show();
            }
            else
            {
                aceitunasForm.Visible = true;
            }

            if (produccionForm != null && produccionForm.Visible)
            {
                produccionForm.Visible=false;
            }
        }


        private void produccionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (produccionForm == null)
            {
                produccionForm = new Produccion();
                produccionForm.MdiParent = this;
                produccionForm.Show();
            }
            else
            {
                produccionForm.Visible = true;
            }
            
            if (aceitunasForm != null && aceitunasForm.Visible)
            {
                aceitunasForm.Visible = false;
            }
        }

    }
}
