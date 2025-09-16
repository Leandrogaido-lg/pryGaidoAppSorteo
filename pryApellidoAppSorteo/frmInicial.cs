namespace pryApellidoAppSorteo
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
        }



        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            if (txtNombre.Text != "")
            {
                cbxCant_Participantes.Enabled = true;
            }
            else
            {
                cbxCant_Participantes.Enabled = false;
            }

        }

        private void cbxCant_Participantes_TextChanged(object sender, EventArgs e)
        {
            if (cbxCant_Participantes.Text != "")
            {
                btnRegistrar.Enabled = true;
            }
            else
            {
                btnRegistrar.Enabled = false;
            }
        }



        private void LimpiarControloes()
        {
            txtNombre.Clear();
            cbxCant_Participantes.Text = "";
            txtNombre.Focus();
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            LimpiarControloes();
        }
    }
}
