using System;
using System.Windows.Forms;

namespace FormularioCliente
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnEnviar_Click(object sender, EventArgs e)
        {
            GboxResultados.Visible = false;

            if (String.IsNullOrWhiteSpace(TxtbNombre.Text) || string.IsNullOrWhiteSpace(TxtbApellidos.Text))
            {
                MessageBox.Show("Rellena el nombre y los apellidos.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!codigoPostal1.ValidarCodigo())
            {
                return;
            }

            LblNombre.Text = TxtbNombre.Text.Trim();
            LblApellido.Text = TxtbApellidos.Text.Trim();
            LblCodigo.Text = codigoPostal1.CodigoSeleccionado;
            GboxResultados.Visible = true;

        }

        private void BtnCerrar_Click(object sender, EventArgs e)
        {

        }
    }
}
