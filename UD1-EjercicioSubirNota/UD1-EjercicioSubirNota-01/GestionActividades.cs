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
    public partial class GestionActividades : Form
    {
        private List<Actividad> ActivityList = new List<Actividad>();

        public GestionActividades()
        {
            InitializeComponent();
        }

        private void GestionActividades_Load(object sender, EventArgs e)
        {
            CrearActividadesAutomaticas();
            RefrescarListView();
        }

        private void CrearActividadesAutomaticas()
        {
            ActivityList.Clear();

            ActivityList.Add(new Actividad
            {
                CodActividad = "A01",
                NombreActividad = "Pesas",
                Sala = "Sala 1",
                Descripcion = "Entrenamiento de mancuernas y pesos ligeros"
            });

            ActivityList.Add(new Actividad
            {
                CodActividad = "A02",
                NombreActividad = "Spinning",
                Sala = "Sala 2",
                Descripcion = "Entrenamiento de bicicletas estáticas"
            });

            ActivityList.Add(new Actividad
            {
                CodActividad = "A03",
                NombreActividad = "Yoga",
                Sala = "Sala 3",
                Descripcion = "Relájate y estira los músculos con este ejercicio"
            });

            ActivityList.Add(new Actividad
            {
                CodActividad = "A04",
                NombreActividad = "Natación",
                Sala = "Sala Cubierta",
                Descripcion = "Trae a los peques a aprender a nadar o mejorar..."
            });
        }

        private void RefrescarListView()
        {
            ListViewActividades.Items.Clear();

            foreach (var actividad in ActivityList)
            {
                ListViewItem item = new ListViewItem(actividad.CodActividad);
                item.SubItems.Add(actividad.NombreActividad);
                item.SubItems.Add(actividad.Sala);
                item.SubItems.Add(actividad.Descripcion);

                ListViewActividades.Items.Add(item);
            }
        }
    }
}
