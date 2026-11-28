namespace InterfaceLayer
{
    public partial class GestaoConsultas : Form
    {
        // Dados da consulta seleccionada na grelha (para editar/eliminar/observações).
        private int consultaSeleccionadaID = 0;
        private int animalDaConsultaID = 0;
        private string animalDaConsultaNome = string.Empty;

        public GestaoConsultas()
        {
            InitializeComponent();
            CarregarAnimais();
            ListarConsultas();
        }

        private void CarregarAnimais()
        {
            cmbAnimal.DataSource = BusinessLayer.Animal.LerTodos();
            cmbAnimal.DisplayMember = "Nome";
            cmbAnimal.ValueMember = "AnimalID";
            cmbAnimal.SelectedIndex = -1;
        }

        private void ListarConsultas()
        {
            dataGridViewConsultas.DataSource = BusinessLayer.Consulta.LerTodos();
            AplicarColunas();
        }

        // Esconde as colunas técnicas e renomeia a coluna do nome do animal.
        private void AplicarColunas()
        {
            if (dataGridViewConsultas.Columns.Count == 0)
                return;

            dataGridViewConsultas.Columns["ConsultaID"].Visible = false;
            dataGridViewConsultas.Columns["AnimalID"].Visible = false;
            dataGridViewConsultas.Columns["AnimalNome"].HeaderText = "Animal";
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            BusinessLayer.Consulta consulta = new BusinessLayer.Consulta();
            consulta.AnimalID = (int)cmbAnimal.SelectedValue!;
            consulta.Data = dtpData.Value;
            consulta.Motivo = txtMotivo.Text;
            consulta.Valor = decimal.Parse(txtValor.Text);

            if (consulta.Inserir())
            {
                MessageBox.Show("Consulta adicionada com sucesso.");
                LimparCampos();
                ListarConsultas();
            }
            else
            {
                MessageBox.Show("Erro ao adicionar consulta.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (consultaSeleccionadaID == 0)
            {
                MessageBox.Show("Seleccione uma consulta na lista.");
                return;
            }

            if (!ValidarCampos())
                return;

            DialogResult resposta = MessageBox.Show("Tem a certeza que deseja atualizar esta consulta?",
                "Confirmar", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes)
                return;

            BusinessLayer.Consulta consulta = new BusinessLayer.Consulta();
            consulta.ConsultaID = consultaSeleccionadaID;
            consulta.AnimalID = (int)cmbAnimal.SelectedValue!;
            consulta.Data = dtpData.Value;
            consulta.Motivo = txtMotivo.Text;
            consulta.Valor = decimal.Parse(txtValor.Text);

            if (consulta.Atualizar())
            {
                MessageBox.Show("Consulta actualizada com sucesso.");
                LimparCampos();
                ListarConsultas();
            }
            else
            {
                MessageBox.Show("Consulta não encontrada.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (consultaSeleccionadaID == 0)
            {
                MessageBox.Show("Seleccione uma consulta na lista.");
                return;
            }

            DialogResult resposta = MessageBox.Show("Tem a certeza que deseja eliminar esta consulta?",
                "Confirmar", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes)
                return;

            BusinessLayer.Consulta consulta = new BusinessLayer.Consulta();
            consulta.ConsultaID = consultaSeleccionadaID;

            if (consulta.Eliminar())
            {
                MessageBox.Show("Consulta eliminada com sucesso.");
                LimparCampos();
                ListarConsultas();
            }
            else
            {
                MessageBox.Show("Consulta não encontrada.");
            }
        }

        private void btnObservacoes_Click(object sender, EventArgs e)
        {
            if (consultaSeleccionadaID == 0)
            {
                MessageBox.Show("Seleccione uma consulta para ver as observações.");
                return;
            }

            Observacoes form = new Observacoes(consultaSeleccionadaID, animalDaConsultaID, animalDaConsultaNome);
            form.ShowDialog();
        }

        private void btnHistorico_Click(object sender, EventArgs e)
        {
            // Sem animal selecionado, volta a mostrar todas as consultas.
            if (cmbAnimal.SelectedValue == null)
            {
                ListarConsultas();
                return;
            }

            // Mostra apenas o histórico (ordenado por data) do animal selecionado.
            int animalID = (int)cmbAnimal.SelectedValue;
            dataGridViewConsultas.DataSource = BusinessLayer.Consulta.ConsultasDeAnimal(animalID);
            AplicarColunas();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewConsultas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            BusinessLayer.Consulta consulta = (BusinessLayer.Consulta)dataGridViewConsultas.Rows[e.RowIndex].DataBoundItem;

            cmbAnimal.SelectedValue = consulta.AnimalID;
            dtpData.Value = consulta.Data;
            txtMotivo.Text = consulta.Motivo;
            txtValor.Text = consulta.Valor.ToString();

            consultaSeleccionadaID = consulta.ConsultaID;
            animalDaConsultaID = consulta.AnimalID;
            animalDaConsultaNome = consulta.AnimalNome;
        }

        private bool ValidarCampos()
        {
            if (cmbAnimal.SelectedValue == null)
            {
                MessageBox.Show("Seleccione um animal.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Introduza o motivo da consulta.");
                return false;
            }

            if (!decimal.TryParse(txtValor.Text, out decimal valor) || valor < 0)
            {
                MessageBox.Show("Introduza um valor válido.");
                return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            cmbAnimal.SelectedIndex = -1;
            dtpData.Value = DateTime.Today;
            txtMotivo.Text = string.Empty;
            txtValor.Text = string.Empty;
            consultaSeleccionadaID = 0;
            animalDaConsultaID = 0;
            animalDaConsultaNome = string.Empty;
            cmbAnimal.Focus();
        }
    }
}
