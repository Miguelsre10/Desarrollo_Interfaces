using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ex3WF_MSE
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {
            GboxCliente.Visible = false;
        }

        private void BtnMostrar_Click(object sender, EventArgs e)
        {
            string dni = libraryDNI1.Dni;
            if (!string.IsNullOrWhiteSpace(dni))
            {
                GboxCliente.Visible = false;

                LblDni.Text = libraryDNI1.Dni;

                GboxCliente.Visible = true;
            }
            else
            {
                MessageBox.Show("El DNI introducido no es valido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
    }
}
