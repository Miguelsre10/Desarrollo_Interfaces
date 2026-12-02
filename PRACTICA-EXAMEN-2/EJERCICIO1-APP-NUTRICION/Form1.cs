using EJERCICIO1_BibliotecaIMC;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIO1_APP_NUTRICION
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = TxtbNombre.Text.Trim();
            string resultado = libraryIMC1.Resultado;


            //validamos que se ha rellenado el formulario
            if (nombre == "" || resultado == "")
            {
                MessageBox.Show("Todas los campos son necesarios (nombre e IMC)", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //validamos que la fecha sea valida
            if (DtpFecha.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de la consulta no puede ser posterior a hoy", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //convertimos la fecha un string con formato dd/MM/yyyy
            string fecha = DtpFecha.Value.ToString("dd/MM/yyyy");
            //añadimos a la ListBox la consulta con la fecha el nombre del paciente y el IMC
            LboxHistorial.Items.Add(fecha + " - " + nombre + " - " + resultado);

            //acutalizamos el contador de consultas
            LblN_Consultas.Text = "Consultas guardadas: " + LboxHistorial.Items.Count;

            MessageBox.Show("Consulta guardada correctamente", "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);


            //limpuamos el nombre
            TxtbNombre.Clear();
            //limpiamos los campos del imc cunado se guarda la consulta
            libraryIMC1.Limpiar();

        }
    }
}
