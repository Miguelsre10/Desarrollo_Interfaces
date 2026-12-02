using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UD1_EjercicioSubirNota_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LlbClients_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GestionClientes gestionClientes = new GestionClientes();
            gestionClientes.ShowDialog();
        }

        private void LlbActiv_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GestionActividades gestionActividades = new GestionActividades();
            gestionActividades.ShowDialog();
        }
    }
}
