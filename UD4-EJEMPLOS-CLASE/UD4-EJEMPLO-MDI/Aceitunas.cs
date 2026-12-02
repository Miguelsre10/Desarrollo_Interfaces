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
    //Start position manual para que salga pegada arriba a la izquierda
    public partial class Aceitunas : Form
    {

        private int[] variedades = { 23, 19, 20, 15 };
        public Aceitunas()
        {
            InitializeComponent();
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            // OBTENER LA VARIEDAD DE LA ACEITUNA
            if(CbVariedad.SelectedIndex == -1)
            {
                MessageBox.Show("Debes elegir una variedad de aceitunas", "Aceptar");
                return;
            }

            var rendimiento = variedades[CbVariedad.SelectedIndex];

            /**
            // OBTENER EL RENDIMIENTO
            var rendimiento = 0;
            switch (CbVariedad.Text)
            {
                case "Picual":
                    rendimiento = 23;
                    break;

                case "Hojiblanca":
                    rendimiento = 19;
                    break;

                case "Arbequina":
                    rendimiento = 20;
                    break;

                case "Manzanilla":
                    rendimiento = 15;
                    break;

            }
            */

            // OBTENER EL NUMERO DE KILOS
            var kilos = NudKilos.Value;

            // CALCULAR  EL RESULTADO
            var resultado = kilos * rendimiento / 100;

            // MOSTRAR EL RESULTADO
            LbResultado.Text = $"Aceite estimado {resultado} litros ({rendimiento}%)";
        }
    }
}
