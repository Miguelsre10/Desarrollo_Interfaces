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
    public partial class Produccion : Form
    {
        int total = 0;
        public Produccion()
        {
            InitializeComponent();
        }

        private void BtnAnadir_Click(object sender, EventArgs e)
        {
            // OBTENER FECHA DEL CALENDARIO
            var fecha = McProd.SelectionStart.ToShortDateString();
            //MessageBox.Show(fecha, "a");

            // OBTENER KILOS MOLIDOS
            var kilos = (int)NudKilos.Value;

            // PONER EN LISTA
            LboxKilos.Items.Add($"{fecha} - {kilos} Kg");

            // ACTUALIZAR TOTAL
            total += kilos;
            LblTotal.Text = $"Total: {total} Kg";

            // REINICIAR NudKilos
            NudKilos.Value = 1;

        }
    }
}
