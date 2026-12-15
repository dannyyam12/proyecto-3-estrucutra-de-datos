using proyecto_3_estrucutra_de_datos;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_3_estrucutra_de_datos
{
    public partial class Form1 : Form
    {
        private readonly Ciudad ciudad = new Ciudad();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            origen.Items.AddRange(ciudad.Lugares);
            llegeda.Items.AddRange(ciudad.Lugares);

            if (origen.Items.Count > 0)
                origen.SelectedIndex = 0;

            if (llegeda.Items.Count > 0)
                llegeda.SelectedIndex = Math.Min(10, llegeda.Items.Count - 1);

            salida.Text = "Seleccione un origen y un destino. Después elija uno de los algoritmos.";
        }

        private void dijkstra_Click_1(object sender, EventArgs e)
        {
            Ejecutar(() =>
                ciudad.Dijkstra(ObtenerSeleccion(origen, "origen"), ObtenerSeleccion(llegeda, "llegada")));
        }

        private void Floyd_Click_1(object sender, EventArgs e)
        {
            Ejecutar(ciudad.MostrarTodasLasRutasFloyd);
        }

        private void marshall_Click_1(object sender, EventArgs e)
        {
            Ejecutar(() =>
                ciudad.ConsultarWarshall(ObtenerSeleccion(origen, "origen"), ObtenerSeleccion(llegeda, "llegada")));
        }

        private static string ObtenerSeleccion(ComboBox combo, string nombreCampo)
        {
            if (combo.SelectedItem is string seleccionado && !string.IsNullOrWhiteSpace(seleccionado))
                return seleccionado;

            throw new InvalidOperationException($"Debe seleccionar un lugar de {nombreCampo}.");
        }

        private void Ejecutar(Func<string> accion)
        {
            try
            {
                salida.Text = accion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Image = Image.FromFile(@"C:Downloads\Mapa_Ciudad_20_Ubicaciones.png");
        }

        private void salida_TextChanged(object sender, EventArgs e)
        {

        }
    }
    }

    
