namespace SistemaMecanica_EEM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // Verifica o login e a senha
            if (txtLogin.Text == "jailson" &&
                txtSenha.Text == "mendes")
            {
                // Esconde a tela de login
                this.Hide();

                // Abre o menu principal
                telainicial menu = new telainicial();
                menu.Show();
            }
            else
            {
                MessageBox.Show(
                    "Login ou senha incorretos!",
                    "Erro de autenticação",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}