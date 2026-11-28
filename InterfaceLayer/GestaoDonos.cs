namespace InterfaceLayer
{
    public partial class GestaoDonos : Form
    {
        public GestaoDonos()
        {
            InitializeComponent();
            ListarDonos();
        }

        private void ListarDonos()
        {
            dataGridViewDonos.DataSource = BusinessLayer.Dono.LerTodos();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            // Verifica se já existe um dono com o mesmo NIF (NIF é único).
            BusinessLayer.Dono existente = new BusinessLayer.Dono();
            existente.NIF = txtNIF.Text;
            if (existente.Ler())
            {
                MessageBox.Show("Já existe um dono com esse NIF.");
                return;
            }

            BusinessLayer.Dono dono = new BusinessLayer.Dono();
            dono.NIF = txtNIF.Text;
            dono.Nome = txtNome.Text;
            dono.Contacto = txtContacto.Text;

            if (dono.Inserir())
            {
                MessageBox.Show("Dono adicionado com sucesso.");
                LimparCampos();
                ListarDonos();
            }
            else
            {
                MessageBox.Show("Erro ao adicionar dono.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            DialogResult resposta = MessageBox.Show("Tem a certeza que deseja atualizar este dono?",
                "Confirmar", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes)
                return;

            BusinessLayer.Dono dono = new BusinessLayer.Dono();
            dono.NIF = txtNIF.Text;
            dono.Nome = txtNome.Text;
            dono.Contacto = txtContacto.Text;

            if (dono.Atualizar())
            {
                MessageBox.Show("Dono actualizado com sucesso.");
                LimparCampos();
                ListarDonos();
            }
            else
            {
                MessageBox.Show("Dono não encontrado.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNIF.Text))
            {
                MessageBox.Show("Seleccione um dono para eliminar.");
                return;
            }

            BusinessLayer.Dono dono = new BusinessLayer.Dono();
            dono.NIF = txtNIF.Text;

            // Regra de negócio: não eliminar um dono com animais associados.
            if (dono.TemAnimaisAssociados())
            {
                MessageBox.Show("Não é possível eliminar um dono com animais associados.");
                return;
            }

            DialogResult resposta = MessageBox.Show("Tem a certeza que deseja eliminar este dono?",
                "Confirmar", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes)
                return;

            if (dono.Eliminar())
            {
                MessageBox.Show("Dono eliminado com sucesso.");
                LimparCampos();
                ListarDonos();
            }
            else
            {
                MessageBox.Show("Dono não encontrado.");
            }
        }

        private void btnVerAnimais_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNIF.Text))
            {
                MessageBox.Show("Seleccione um dono primeiro.");
                return;
            }

            GestaoAnimais form = new GestaoAnimais(txtNIF.Text);
            form.ShowDialog();
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridViewDonos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            BusinessLayer.Dono dono = (BusinessLayer.Dono)dataGridViewDonos.Rows[e.RowIndex].DataBoundItem;

            txtNIF.Text = dono.NIF;
            txtNome.Text = dono.Nome;
            txtContacto.Text = dono.Contacto;
        }

        private bool ValidarCampos()
        {
            if (!TemNoveDigitos(txtNIF.Text))
            {
                MessageBox.Show("Introduza um NIF válido (9 dígitos).");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Introduza um nome.");
                return false;
            }

            if (!TemNoveDigitos(txtContacto.Text))
            {
                MessageBox.Show("Introduza um contacto válido (9 dígitos).");
                return false;
            }

            return true;
        }

        private bool TemNoveDigitos(string texto)
        {
            if (texto.Length != 9)
                return false;

            foreach (char c in texto)
            {
                if (!char.IsDigit(c))
                    return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            txtNIF.Text = string.Empty;
            txtNome.Text = string.Empty;
            txtContacto.Text = string.Empty;
            txtNIF.Focus();
        }
    }
}
