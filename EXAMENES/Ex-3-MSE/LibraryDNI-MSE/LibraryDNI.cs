using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryDNI_MSE
{
    public partial class LibraryDNI : UserControl
    {

        private string dni;
        
        public LibraryDNI()
        {
            InitializeComponent();
        }

        public string Dni
        {
            get { return dni; }
        }

        private void BtnCalculoLetra_Click(object sender, EventArgs e)
        {
            int ndni;

            if (TxtbNdni.TextLength != 8)
            {
                MessageBox.Show("El numero introducido no es valido","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                dni = "";
                return;
            }

            if (int.TryParse(TxtbNdni.Text.Trim(), out ndni))
            {
                CboxLdni.SelectedIndex = (ndni%23);
                string letra = CboxLdni.Text.Trim();
                dni =  ndni + letra;
            }
            else
            {
                MessageBox.Show("No es un numero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dni = "";
                return;
            }
        }
    }
}
