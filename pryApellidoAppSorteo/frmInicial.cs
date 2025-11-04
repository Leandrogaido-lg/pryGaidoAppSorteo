namespace pryApellidoAppSorteo
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
        }
        string[] nombres = new string[20];
        string[] participantes = new string[20];
        int indice = 0;
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_del_sorteo_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                mtbCantParticipantes.Enabled = true;
            }
            else
            {
                mtbCantParticipantes.Enabled = false;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (indice < 20)
            {
                if (txtNombre.Text != "" && mtbCantParticipantes.Text != "")
                {

                    nombres[indice] = txtNombre.Text;
                    participantes[indice] = mtbCantParticipantes.Text;
                    indice++;

                    MessageBox.Show("Datos registrados correctamente.");

                    txtNombre.Clear();
                    mtbCantParticipantes.Clear();
                    btnRegistrar.Enabled = false;
                }
                else
                {
                    MessageBox.Show("Debe completar ambos campos.");
                }
            }
            else
            {
                MessageBox.Show("Ya se registraron los 20 datos.");
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        
        

        
    }
}
