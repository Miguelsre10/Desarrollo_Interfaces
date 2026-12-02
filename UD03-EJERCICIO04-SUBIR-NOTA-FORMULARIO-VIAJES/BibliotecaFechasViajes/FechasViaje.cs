using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibliotecaFechasViajes
{
    public partial class FechasViaje : UserControl
    {
        //guardamos las fechas para restaurarlas si las fechas seleccionadas no son validas
        private DateTime ultimaInicio;
        private DateTime ultimaFin;

        // controalmos si el cambio de los DatePicker es porque estamos restaurando las fechas tras un error
        private bool restaurando;


        public FechasViaje()
        {
            InitializeComponent();

            //guardamos las fechas iniciales al cargar el formulario
            ultimaInicio = DtpInicio.Value;
            ultimaFin = DtpFin.Value;
        }

        // propiedades accesibles desde fuera del componente
        public DateTime DateInicio
        {
            get { return DtpInicio.Value; }
            set { DtpInicio.Value = value ; }
        }
        public DateTime DateFin
        {
            get { return DtpFin.Value; }
            set { DtpFin.Value = value; }
        }

        //mismo evento para los dos DatePicker
        private void Fecha_ValueChanged(object sender, EventArgs e)
        {

            //si estamos corrigiendo las fechas tras un error no se realiza el evento
            if (restaurando)
            {
                return;
            }

            if (DtpInicio.Value.Date > DtpFin.Value.Date)
            {
                string mensaje = "";
                if (sender == DtpInicio)
                {
                    mensaje = "La fecha de inicio no puede ser posterior a la fecha de fin";
                }
                if (sender == DtpFin)
                {
                    mensaje = "La fecha de fin no puede ser anterior a la fecha de inicio";
                }

                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                restaurando = true;
                DtpInicio.Value = ultimaInicio;
                DtpFin.Value = ultimaFin;
                restaurando = false;
            }
            else
            {
                ultimaInicio = DtpInicio.Value.Date;
                ultimaFin = DtpFin.Value.Date;
            }
        }
    }
}
