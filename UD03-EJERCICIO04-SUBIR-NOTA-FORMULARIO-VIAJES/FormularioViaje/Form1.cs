using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormularioViaje
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtbCliente.Text) || CboxDestino.SelectedIndex == -1)
            {
                GboxTicket.Visible = false;
                MessageBox.Show("Rellena el nombre y destino", "Formulario incompleto", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            LblTicketCliente.Text = "Cliente: " + TxtbCliente.Text.Trim();
            LblTicketDestino.Text = "Destino: " + CboxDestino.SelectedItem;
            LblTicketPrecio.Text = "Precio: " + NudPrecio.Value;
            LblTicketInicio.Text = "Fecha Comienzo: " + fechasViaje1.DateInicio;
            LblTicketFin.Text = "Fecha Final: " + fechasViaje1.DateFin;

            GboxTicket.Visible = true;
        }

        private void BtnResetear_Click(object sender, EventArgs e)
        {
            TxtbCliente.Clear();
            CboxDestino.SelectedIndex = -1;
            NudPrecio.Value = 100;

            LblTicketCliente.Text = "";
            LblTicketDestino.Text = "";
            LblTicketPrecio.Text = "";
            LblTicketInicio.Text = "";
            LblTicketFin.Text = "";
            GboxTicket.Visible = false;
        }
    }
}
