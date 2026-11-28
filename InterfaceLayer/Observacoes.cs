namespace InterfaceLayer
{
    public partial class Observacoes : Form
    {
        // Dados da consulta/animal a que as observações pertencem.
        private int consultaID = 0;
        private int animalID = 0;
        private string animalNome = string.Empty;

        public Observacoes()
        {
            InitializeComponent();
        }

        public Observacoes(int consultaID, int animalID, string animalNome)
            : this()
        {
            this.consultaID = consultaID;
            this.animalID = animalID;
            this.animalNome = animalNome;

            lblAnimal.Text = "Animal: " + animalNome;
            CarregarObservacoes();
        }

        private void CarregarObservacoes()
        {
            // EXTRA: as observações são lidas do ficheiro .txt do animal.
            string texto = BusinessLayer.Observacao.LerDoFicheiro(this.animalID);

            if (string.IsNullOrWhiteSpace(texto))
                txtHistorico.Text = "(Ainda não existem observações para este animal.)";
            else
                txtHistorico.Text = texto;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescricao.Text))
            {
                MessageBox.Show("Introduza a observação a guardar.");
                return;
            }

            // 1) Guardar na base de dados (tabela ObservacoesClincias).
            BusinessLayer.Observacao observacao = new BusinessLayer.Observacao();
            observacao.ConsultaID = this.consultaID;
            observacao.Descricao = txtDescricao.Text;
            observacao.Inserir();

            // 2) EXTRA: guardar também no ficheiro .txt do animal.
            BusinessLayer.Observacao.GuardarEmFicheiro(this.animalID, this.animalNome, txtDescricao.Text);

            MessageBox.Show("Observação guardada com sucesso.");
            txtDescricao.Text = string.Empty;
            CarregarObservacoes();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
