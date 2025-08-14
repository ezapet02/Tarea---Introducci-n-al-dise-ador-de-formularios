using System.Text;

namespace Tarea___Introducción_al_diseñador_de_formularios
{
    public partial class Form1 : Form
    {
        private List<string> listaAgregados = new List<string>();
        public Form1()
        {
            InitializeComponent();

            this.AcceptButton = button1;
            this.CancelButton = button2;

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void ActualizarListado()
        {
            StringBuilder lista = new StringBuilder();
            lista.AppendLine("Estudiante\t\t  Carnet\t\t  Carrera\n");

            foreach (var estudiante in listaAgregados)
            {
                lista.AppendLine(estudiante);
            }
            label4.Text = lista.ToString(); 
        }
        private void limpiarInformacion()
        {
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            textBox1.Focus();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string estudiante = textBox1.Text.Trim();
            string carnet = textBox2.Text.Trim();
            string carrera = comboBox1.Text.Trim();

            if (string.IsNullOrEmpty(estudiante))
            {
                MessageBox.Show("Por favor agregar un nombre para poder continuar");
                textBox1.Focus();
                return;
            }
            if (carnet.Length != 7)
            {
                MessageBox.Show("El carnet debe contener 7 dígitos, para continuar por favor ingrese un carnet válido");
                textBox2.Focus();
                return;
            }
            if (string.IsNullOrEmpty(carrera))
            {
                MessageBox.Show("Por favor seleccione una carrera para continuar");
                comboBox1.Focus();
                return;
            }

            listaAgregados.Add($"{estudiante}\t\t  {carnet}\t\t  {carrera}");

            ActualizarListado();

            limpiarInformacion();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            limpiarInformacion();
        }
    }
}
