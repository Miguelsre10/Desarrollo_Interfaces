using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaCodigoPostal
{
    public partial class CodigoPostal : UserControl
    {
        private string[] codigosValidos =
        {
            "28001", "08001", "41001", "29001", "50001", "14900", "14007",
            "25002", "48031", "46052", "27018", "50301", "14790", "18907"
        };

        public CodigoPostal()
        {
            InitializeComponent();

            CboxCodigos.DataSource = codigosValidos;
        }


        //para acceder al codigo postal seleccionado desde fuera del componente (el formulario)
        public string CodigoSeleccionado
        {
            get { return CboxCodigos.SelectedItem as string ?? string.Empty; }
            set { CboxCodigos.SelectedItem = value; }
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            BuscarCodigos();
        }

        public void BuscarCodigos()
        {
            string busqueda = TxtbBuscar.Text.Trim();
            //Ocultamos la lista y borramos los resultados de busquedas anteriores
            LboxCodigos.Items.Clear();
            LboxCodigos.Visible = false;

            if (busqueda.Equals(""))
            {
                // si el cuadro de busqueda esta vacio, deseleccionamos y mostramos un error
                CboxCodigos.SelectedIndex = -1;
                MessageBox.Show("Introduce un código postal", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //coincidencias es los elementos de codigosValidos que contengan el termino de la busqueda

            string[] coincidencias = codigosValidos.Where(c => c.Contains(busqueda)).ToArray();
            /* c => c.Contains(busqueda)
            c                       es un elemento del array
            =>                      para cada elemento
            c.Contains(busqueda)    que cumpla este criterio
            */

            // Si no se encuentran coincidencias
            if (coincidencias.Length == 0)
            {
                //se deselecciona en el comboBox y se muestra un mensaje
                CboxCodigos.SelectedIndex = -1;
                MessageBox.Show("El código postal no es válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LboxCodigos.Items.AddRange(coincidencias);
            LboxCodigos.Visible = true;
            LboxCodigos.SelectedIndex = 0;

        }


        //se usara en el formulario principal
        public bool ValidarCodigo()
        {
            string busqueda = TxtbBuscar.Text.Trim();


            // la primera validacion la pide el enunciado, pero no es necesaria ya que el resulrado
            // depende del valor seleecionado en el listBox y no del valor que haya en el campo de busqeda
            if (busqueda != "" && !codigosValidos.Any(c => c.Contains(busqueda)))
            {
                MessageBox.Show("El código postal no es válido (validar)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (CboxCodigos.SelectedIndex == -1)
            {
                MessageBox.Show("No se ha seleccionado ningún código postal", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LboxCodigos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (LboxCodigos.SelectedItem != null)
            {
                CboxCodigos.SelectedItem = LboxCodigos.SelectedItem;
            }
        }
    }
}
