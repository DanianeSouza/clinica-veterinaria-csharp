namespace InterfaceLayer
{
    public partial class Estatisticas : Form
    {
        public Estatisticas()
        {
            InitializeComponent();
            CarregarEstatisticas();
        }

        private void CarregarEstatisticas()
        {
            lblAnimalMaisConsultas.Text = BusinessLayer.Estatisticas.AnimalComMaisConsultas();
            lblTotalFaturado.Text = "€ " + BusinessLayer.Estatisticas.TotalFaturado().ToString("0.00");
            lblEspecieMaisFrequente.Text = BusinessLayer.Estatisticas.EspecieMaisFrequente();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
