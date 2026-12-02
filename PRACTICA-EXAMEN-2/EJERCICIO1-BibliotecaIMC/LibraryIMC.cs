using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIO1_BibliotecaIMC
{
    public partial class LibraryIMC : UserControl
    {
        private string resultado = "";
        public LibraryIMC()
        {
            InitializeComponent();
        }

        public string Resultado
        {
            get { return resultado; }
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            int peso, altura;

            // validamos que el peso sea valido
            if (!int.TryParse(TxtbPeso.Text.Trim(), out peso) || peso < 20 || peso > 300)
            {
                MessageBox.Show("El peso debe ser un número entero entre 20 y 300 kg", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Reiniciar();
                TxtbPeso.Text = "";
                return;
            }

            // validamos que la altura sea valida
            if (!int.TryParse(TxtbAltura.Text.Trim(), out altura) || altura < 100 || altura > 250)
            {
                MessageBox.Show("La altura debe ser un número entero entre 100 y 250 cm", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Reiniciar();
                TxtbAltura.Text = "";
                return;
            }

            //calculamos el imc
            double metros = altura / 100.0;
            double imc = peso / (metros * metros);

            // seleccionamos el indice del imc segun su valor
            int indice;
            if (imc < 18.5) indice = 0;
            else if (imc < 25) indice = 1;
            else if (imc < 30) indice = 2;
            else indice = 3;

            string categoria = LboxCategorias.Items[indice].ToString();

            LblImc.Text = "IMC: " + imc.ToString("F2");
            LboxCategorias.SelectedIndex = indice;

            if (indice == 1) LblImc.BackColor = Color.LightGreen;
            else if (indice == 3) LblImc.BackColor = Color.Red;
            else LblImc.BackColor = Color.Yellow;

            resultado = "IMC " + imc.ToString("F2") + " - " + categoria;
        }


        private void Reiniciar()
        {
            //limpiamos el resultado si los campos no son validos
            LblImc.Text = "IMC: --";
            LblImc.BackColor = SystemColors.Control;
            LboxCategorias.ClearSelected();
            resultado = "";
            TxtbPeso.Focus();
        }
        public void Limpiar()
        {
            //limpiamos los campos (se llamara cuando se guarde la consulta)
            TxtbPeso.Text = "";
            TxtbAltura.Text = "";
            LblImc.Text = "IMC: --";
            LblImc.BackColor = SystemColors.Control;
            LboxCategorias.ClearSelected();
            resultado = "";
            TxtbPeso.Focus();
        }
    }
}
