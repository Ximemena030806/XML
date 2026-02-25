using System.Data;

namespace XML
{
    public partial class Form1 : Form
    {
        string ruta = "datos.xml";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.Columns.Add("Id", "Id");
            dataGridView1.Columns.Add("Nombre", "Nombre");
            dataGridView1.Columns.Add("Calificacion", "Calificación");

            if (File.Exists(ruta))
                CargarXML(ruta);
        }
        private void CargarXML(string rutaArchivo)
        {
            DataSet ds = new DataSet();
            ds.ReadXml(rutaArchivo);

            dataGridView1.DataSource = ds.Tables[0];
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtNombre.Text == "" || txtCalificacion.Text == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            dataGridView1.Rows.Add(
                txtId.Text,
                txtNombre.Text,
                txtCalificacion.Text
            );

            txtId.Clear();
            txtNombre.Clear();
            txtCalificacion.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            DataTable tabla = new DataTable("Alumno");

            tabla.Columns.Add("Id");
            tabla.Columns.Add("Nombre");
            tabla.Columns.Add("Calificacion");

            foreach (DataGridViewRow fila in dataGridView1.Rows)
            {
                if (!fila.IsNewRow)
                {
                    tabla.Rows.Add(
                        fila.Cells[0].Value,
                        fila.Cells[1].Value,
                        fila.Cells[2].Value
                    );
                }
            }

            DataSet ds = new DataSet("Alumnos");
            ds.Tables.Add(tabla);
            ds.WriteXml(ruta);

            MessageBox.Show("Archivo XML guardado");
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Filter = "Archivos XML (*.xml)|*.xml";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                ruta = abrir.FileName;
                CargarXML(ruta);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.Filter = "Archivo XML (*.xml)|*.xml";

            if (guardar.ShowDialog() == DialogResult.OK)
            {
                ruta = guardar.FileName;

                DataSet ds = new DataSet("Alumnos");
                ds.WriteXml(ruta);

                MessageBox.Show("Archivo XML creado");
            }
        }
    }
}
