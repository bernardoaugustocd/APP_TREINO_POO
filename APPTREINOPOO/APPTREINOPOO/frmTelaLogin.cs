namespace APPTREINOPOO
{
    public partial class frmTelaLogin : Form
    {
        public frmTelaLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string NomeUsuario = txtNome_Usuario.Text;
            string MatriculaUsuario = txtMatricula_Usuario.Text;
            string SenhaUsuario = txtSenha_Usuario.Text;

            DadosUsuario Dus = new DadosUsuario(NomeUsuario, MatriculaUsuario, SenhaUsuario);

            if (Dus.VerificaDados())
            {
                frmTelaPrincipal ftp = new frmTelaPrincipal();
                ftp.Show();
                this.Visible = false;
            }
            else
            {
                MessageBox.Show("Credênciais incorretas. Tente novamente!");
            }



        }
    }
}
