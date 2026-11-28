namespace InterfaceLayer
{
    public partial class GestaoAnimais : Form
    {
        // Guarda o id do animal seleccionado na grelha (para editar/eliminar).
        private int animalSeleccionadoID = 0;

        // NIF do dono usado como filtro (preenchido quando se vem do botão "Ver Animais do Dono").
        private string filtroDonoNIF = string.Empty;

        // Guarda os bytes da foto escolhida para o animal (null se não tiver foto).
        private byte[]? fotoSeleccionada = null;

        public GestaoAnimais()
        {
            InitializeComponent();
            CarregarDonos();
            ListarAnimais();
        }

        public GestaoAnimais(string donoNIF)
            : this()
        {
            this.filtroDonoNIF = donoNIF;
            ListarAnimais();
        }

        private void CarregarDonos()
        {
            cmbDono.DataSource = BusinessLayer.Dono.LerTodos();
            cmbDono.DisplayMember = "Nome";
            cmbDono.ValueMember = "NIF";
            cmbDono.SelectedIndex = -1;
        }

        private void ListarAnimais()
        {
            List<BusinessLayer.Animal> lista = BusinessLayer.Animal.LerTodos();

            // Se viemos do "Ver Animais do Dono", mostra apenas os animais desse dono.
            if (!string.IsNullOrEmpty(filtroDonoNIF))
            {
                List<BusinessLayer.Animal> filtrados = new List<BusinessLayer.Animal>();
                foreach (BusinessLayer.Animal animal in lista)
                {
                    if (animal.DonoNIF == filtroDonoNIF)
                        filtrados.Add(animal);
                }
                lista = filtrados;
            }

            dataGridViewAnimais.DataSource = lista;
            AplicarColunas();
        }

        // Esconde as colunas técnicas e renomeia a coluna do nome do dono.
        private void AplicarColunas()
        {
            if (dataGridViewAnimais.Columns.Count == 0)
                return;

            dataGridViewAnimais.Columns["AnimalID"].Visible = false;
            dataGridViewAnimais.Columns["DonoNIF"].Visible = false;
            dataGridViewAnimais.Columns["Foto"].Visible = false;
            dataGridViewAnimais.Columns["DonoNome"].HeaderText = "Dono";
        }

        private void btnEscolherFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Imagens (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                fotoSeleccionada = File.ReadAllBytes(dialogo.FileName);
                MostrarFoto(fotoSeleccionada);
            }
        }

        // Mostra a foto na PictureBox a partir dos bytes (ou limpa se for nula).
        private void MostrarFoto(byte[]? bytes)
        {
            if (bytes == null)
                pctFoto.Image = null;
            else
                pctFoto.Image = Image.FromStream(new MemoryStream(bytes));
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
                return;

            BusinessLayer.Animal animal = new BusinessLayer.Animal();
            animal.Nome = txtNome.Text;
            animal.Especie = txtEspecie.Text;
            animal.Raca = txtRaca.Text;
            animal.Peso = decimal.Parse(txtPeso.Text);
            animal.DonoNIF = cmbDono.SelectedValue!.ToString()!;
            animal.Foto = fotoSeleccionada;

            if (animal.Inserir())
            {
                MessageBox.Show("Animal adicionado com sucesso.");
                LimparCampos();
                ListarAnimais();
            }
            else
            {
                MessageBox.Show("Erro ao adicionar animal.");
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (animalSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione um animal na lista.");
                return;
            }

            if (!ValidarCampos())
                return;

            DialogResult resposta = MessageBox.Show("Tem a certeza que deseja atualizar este animal?",
                "Confirmar", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes)
                return;

            BusinessLayer.Animal animal = new BusinessLayer.Animal();
            animal.AnimalID = animalSeleccionadoID;
            animal.Nome = txtNome.Text;
            animal.Especie = txtEspecie.Text;
            animal.Raca = txtRaca.Text;
            animal.Peso = decimal.Parse(txtPeso.Text);
            animal.DonoNIF = cmbDono.SelectedValue!.ToString()!;
            animal.Foto = fotoSeleccionada;

            if (animal.Atualizar())
            {
                MessageBox.Show("Animal actualizado com sucesso.");
                LimparCampos();
                ListarAnimais();
            }
            else
            {
                MessageBox.Show("Animal não encontrado.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (animalSeleccionadoID == 0)
            {
                MessageBox.Show("Seleccione um animal na lista.");
                return;
            }

            DialogResult resposta = MessageBox.Show("Tem a certeza que deseja eliminar este animal?",
                "Confirmar", MessageBoxButtons.YesNo);
            if (resposta != DialogResult.Yes)
                return;

            BusinessLayer.Animal animal = new BusinessLayer.Animal();
            animal.AnimalID = animalSeleccionadoID;

            if (animal.Eliminar())
            {
                MessageBox.Show("Animal eliminado com sucesso.");
                LimparCampos();
                ListarAnimais();
            }
            else
            {
                MessageBox.Show("Animal não encontrado.");
            }
        }

        private void txtPesquisar_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPesquisar.Text))
            {
                ListarAnimais();
                return;
            }

            dataGridViewAnimais.DataSource = BusinessLayer.Animal.PesquisarPorNomeOuEspecie(txtPesquisar.Text);
            AplicarColunas();
        }

        private void dataGridViewAnimais_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            BusinessLayer.Animal animal = (BusinessLayer.Animal)dataGridViewAnimais.Rows[e.RowIndex].DataBoundItem;

            txtNome.Text = animal.Nome;
            txtEspecie.Text = animal.Especie;
            txtRaca.Text = animal.Raca;
            txtPeso.Text = animal.Peso.ToString();
            cmbDono.SelectedValue = animal.DonoNIF;
            animalSeleccionadoID = animal.AnimalID;

            fotoSeleccionada = animal.Foto;
            MostrarFoto(animal.Foto);
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Introduza o nome do animal.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEspecie.Text))
            {
                MessageBox.Show("Introduza a espécie.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtRaca.Text))
            {
                MessageBox.Show("Introduza a raça.");
                return false;
            }

            if (!decimal.TryParse(txtPeso.Text, out decimal peso) || peso <= 0)
            {
                MessageBox.Show("Introduza um peso válido (maior que zero).");
                return false;
            }

            if (cmbDono.SelectedValue == null)
            {
                MessageBox.Show("Seleccione um dono.");
                return false;
            }

            return true;
        }

        private void LimparCampos()
        {
            txtNome.Text = string.Empty;
            txtEspecie.Text = string.Empty;
            txtRaca.Text = string.Empty;
            txtPeso.Text = string.Empty;
            cmbDono.SelectedIndex = -1;
            animalSeleccionadoID = 0;
            fotoSeleccionada = null;
            MostrarFoto(null);
            txtNome.Focus();
        }
    }
}
