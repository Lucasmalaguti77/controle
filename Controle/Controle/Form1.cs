namespace Controle
{
    public partial class frmprincipal : Form
    {
        public frmprincipal()
        {
            InitializeComponent();
        }

        private void btnentrar_Click(object sender, EventArgs e)
        {
            string usuario = "admim";
            string senha = "Teste123@";
            if (usuario == txtusuario.Text & senha == txtsenha.Text)
            {
                MessageBox.Show("bem vindo ao sistema!");
                frmcadastro tela = new frmcadastro();
                tela.ShowDialog();


            }
            else
            {
                MessageBox.Show("Usuario ou senha incorretos");
            }




        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtusuario.Clear();
            txtsenha.Clear();
        }
    }
}
