namespace Formador_Equipe_5v5
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void btnFormarTime_Click(object sender, EventArgs e)
        {
            //TODO this.Hide(); Esconder a Label principal e depois mostrar a label solicitada e fazer o inverso em crashar o app inteiro

            Criador_de_Times criador_De_Times = new Criador_de_Times();

            criador_De_Times.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEditarJogadores_Click(object sender, EventArgs e)
        {

            Editar_jogadores editar_Jogadores = new Editar_jogadores();

            editar_Jogadores.FormClosed += (s, args) => this.Show(); // abre a FormPrincipal quando a FormEditarJogadoes fecha

            this.Hide();

            editar_Jogadores.Show();
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {

        }
        
    }
}
