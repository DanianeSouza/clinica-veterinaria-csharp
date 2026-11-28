namespace InterfaceLayer
{
    public partial class MenuPrincipal : Form
    {
        public MenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnDonos_Click(object sender, EventArgs e)
        {
            GestaoDonos form = new GestaoDonos();
            form.ShowDialog();
        }

        private void btnAnimais_Click(object sender, EventArgs e)
        {
            GestaoAnimais form = new GestaoAnimais();
            form.ShowDialog();
        }

        private void btnConsultas_Click(object sender, EventArgs e)
        {
            GestaoConsultas form = new GestaoConsultas();
            form.ShowDialog();
        }

        private void btnEstatisticas_Click(object sender, EventArgs e)
        {
            Estatisticas form = new Estatisticas();
            form.ShowDialog();
        }
    }
}
