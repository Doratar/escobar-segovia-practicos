namespace Practico1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = TBNombre.Text;
            string apellido = TBApellido.Text;

            string nombreCompleto = nombre + ' ' + apellido;

            TBMultiline.Text = '\n' + nombreCompleto;
        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            TBMultiline.Clear();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close(); //no es end como en visual basic
        }
    }
}
