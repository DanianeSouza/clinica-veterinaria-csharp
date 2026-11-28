namespace InterfaceLayer
{
    partial class GestaoAnimais
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            groupBoxDados = new GroupBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblEspecie = new Label();
            txtEspecie = new TextBox();
            lblRaca = new Label();
            txtRaca = new TextBox();
            lblPeso = new Label();
            txtPeso = new TextBox();
            lblDono = new Label();
            cmbDono = new ComboBox();
            pctFoto = new PictureBox();
            btnEscolherFoto = new Button();
            btnAdicionar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            lblPesquisar = new Label();
            txtPesquisar = new TextBox();
            dataGridViewAnimais = new DataGridView();
            btnVoltar = new Button();
            groupBoxDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctFoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimais).BeginInit();
            SuspendLayout();

            // lblTitulo
            lblTitulo.Location = new Point(15, 15);
            lblTitulo.Size = new Size(785, 45);
            lblTitulo.BackColor = Color.FromArgb(92, 184, 124);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Text = "Gestão de Animais";

            // groupBoxDados
            groupBoxDados.Controls.Add(lblNome);
            groupBoxDados.Controls.Add(txtNome);
            groupBoxDados.Controls.Add(lblEspecie);
            groupBoxDados.Controls.Add(txtEspecie);
            groupBoxDados.Controls.Add(lblRaca);
            groupBoxDados.Controls.Add(txtRaca);
            groupBoxDados.Controls.Add(lblPeso);
            groupBoxDados.Controls.Add(txtPeso);
            groupBoxDados.Controls.Add(lblDono);
            groupBoxDados.Controls.Add(cmbDono);
            groupBoxDados.Controls.Add(pctFoto);
            groupBoxDados.Controls.Add(btnEscolherFoto);
            groupBoxDados.Location = new Point(15, 75);
            groupBoxDados.Size = new Size(785, 210);
            groupBoxDados.Text = "Dados do Animal";

            // lblNome
            lblNome.AutoSize = true;
            lblNome.Location = new Point(20, 33);
            lblNome.Text = "Nome:";

            // txtNome
            txtNome.Location = new Point(110, 30);
            txtNome.Size = new Size(450, 27);

            // lblEspecie
            lblEspecie.AutoSize = true;
            lblEspecie.Location = new Point(20, 68);
            lblEspecie.Text = "Espécie:";

            // txtEspecie
            txtEspecie.Location = new Point(110, 65);
            txtEspecie.Size = new Size(450, 27);

            // lblRaca
            lblRaca.AutoSize = true;
            lblRaca.Location = new Point(20, 103);
            lblRaca.Text = "Raça:";

            // txtRaca
            txtRaca.Location = new Point(110, 100);
            txtRaca.Size = new Size(450, 27);

            // lblPeso
            lblPeso.AutoSize = true;
            lblPeso.Location = new Point(20, 138);
            lblPeso.Text = "Peso:";

            // txtPeso
            txtPeso.Location = new Point(110, 135);
            txtPeso.Size = new Size(450, 27);

            // lblDono
            lblDono.AutoSize = true;
            lblDono.Location = new Point(20, 173);
            lblDono.Text = "Dono:";

            // cmbDono
            cmbDono.Location = new Point(110, 170);
            cmbDono.Size = new Size(450, 28);
            cmbDono.DropDownStyle = ComboBoxStyle.DropDownList;

            // pctFoto
            pctFoto.Location = new Point(595, 28);
            pctFoto.Size = new Size(170, 125);
            pctFoto.BorderStyle = BorderStyle.FixedSingle;
            pctFoto.SizeMode = PictureBoxSizeMode.Zoom;
            pctFoto.BackColor = Color.White;
            pctFoto.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            // btnEscolherFoto
            btnEscolherFoto.Location = new Point(595, 160);
            btnEscolherFoto.Size = new Size(170, 30);
            btnEscolherFoto.BackColor = Color.FromArgb(92, 184, 124);
            btnEscolherFoto.ForeColor = Color.White;
            btnEscolherFoto.FlatStyle = FlatStyle.Flat;
            btnEscolherFoto.FlatAppearance.BorderSize = 0;
            btnEscolherFoto.Cursor = Cursors.Hand;
            btnEscolherFoto.Text = "Escolher Foto";
            btnEscolherFoto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEscolherFoto.Click += new EventHandler(btnEscolherFoto_Click);

            // btnAdicionar
            btnAdicionar.Location = new Point(15, 300);
            btnAdicionar.Size = new Size(110, 40);
            btnAdicionar.BackColor = Color.FromArgb(92, 184, 124);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.FlatAppearance.BorderSize = 0;
            btnAdicionar.Cursor = Cursors.Hand;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.Click += new EventHandler(btnAdicionar_Click);

            // btnEditar
            btnEditar.Location = new Point(135, 300);
            btnEditar.Size = new Size(110, 40);
            btnEditar.BackColor = Color.FromArgb(237, 156, 66);
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Text = "Atualizar";
            btnEditar.Click += new EventHandler(btnEditar_Click);

            // btnEliminar
            btnEliminar.Location = new Point(255, 300);
            btnEliminar.Size = new Size(110, 40);
            btnEliminar.BackColor = Color.FromArgb(217, 110, 110);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += new EventHandler(btnEliminar_Click);

            // lblPesquisar
            lblPesquisar.AutoSize = true;
            lblPesquisar.Location = new Point(15, 360);
            lblPesquisar.Text = "Pesquisar por Nome ou Espécie:";

            // txtPesquisar
            txtPesquisar.Location = new Point(250, 357);
            txtPesquisar.Size = new Size(550, 27);
            txtPesquisar.TextChanged += new EventHandler(txtPesquisar_TextChanged);

            // dataGridViewAnimais
            dataGridViewAnimais.Location = new Point(15, 395);
            dataGridViewAnimais.Size = new Size(785, 180);
            dataGridViewAnimais.ReadOnly = true;
            dataGridViewAnimais.MultiSelect = false;
            dataGridViewAnimais.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAnimais.AllowUserToAddRows = false;
            dataGridViewAnimais.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAnimais.BackgroundColor = Color.White;
            dataGridViewAnimais.BorderStyle = BorderStyle.None;
            dataGridViewAnimais.RowHeadersVisible = false;
            dataGridViewAnimais.EnableHeadersVisualStyles = false;
            dataGridViewAnimais.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(92, 184, 124);
            dataGridViewAnimais.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewAnimais.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewAnimais.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewAnimais.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewAnimais.GridColor = Color.FromArgb(226, 238, 230);
            dataGridViewAnimais.RowTemplate.Height = 30;
            dataGridViewAnimais.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 247, 241);
            dataGridViewAnimais.DefaultCellStyle.SelectionBackColor = Color.FromArgb(92, 184, 124);
            dataGridViewAnimais.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridViewAnimais.CellClick += new DataGridViewCellEventHandler(dataGridViewAnimais_CellClick);

            // btnVoltar
            btnVoltar.Location = new Point(600, 590);
            btnVoltar.Size = new Size(200, 40);
            btnVoltar.BackColor = Color.FromArgb(127, 127, 127);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.FlatAppearance.BorderSize = 0;
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.Text = "Voltar ao Menu";
            btnVoltar.Click += new EventHandler(btnVoltar_Click);

            // Anchors (interface responsiva ao redimensionar a janela)
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxDados.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPesquisar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewAnimais.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnVoltar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // GestaoAnimais
            MinimumSize = new Size(831, 700);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 645);
            BackColor = Color.FromArgb(228, 241, 233);
            Controls.Add(lblTitulo);
            Controls.Add(groupBoxDados);
            Controls.Add(btnAdicionar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(lblPesquisar);
            Controls.Add(txtPesquisar);
            Controls.Add(dataGridViewAnimais);
            Controls.Add(btnVoltar);
            Text = "Gestão de Animais";
            StartPosition = FormStartPosition.CenterScreen;

            groupBoxDados.ResumeLayout(false);
            groupBoxDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctFoto).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAnimais).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private GroupBox groupBoxDados;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblEspecie;
        private TextBox txtEspecie;
        private Label lblRaca;
        private TextBox txtRaca;
        private Label lblPeso;
        private TextBox txtPeso;
        private Label lblDono;
        private ComboBox cmbDono;
        private PictureBox pctFoto;
        private Button btnEscolherFoto;
        private Button btnAdicionar;
        private Button btnEditar;
        private Button btnEliminar;
        private Label lblPesquisar;
        private TextBox txtPesquisar;
        private DataGridView dataGridViewAnimais;
        private Button btnVoltar;
    }
}
