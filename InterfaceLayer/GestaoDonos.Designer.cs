namespace InterfaceLayer
{
    partial class GestaoDonos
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
            lblNIF = new Label();
            txtNIF = new TextBox();
            lblNome = new Label();
            txtNome = new TextBox();
            lblContacto = new Label();
            txtContacto = new TextBox();
            btnAdicionar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            dataGridViewDonos = new DataGridView();
            btnVerAnimais = new Button();
            btnVoltar = new Button();
            groupBoxDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDonos).BeginInit();
            SuspendLayout();

            // lblTitulo
            lblTitulo.Location = new Point(15, 15);
            lblTitulo.Size = new Size(785, 45);
            lblTitulo.BackColor = Color.FromArgb(79, 129, 189);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Text = "Gestão de Donos";

            // groupBoxDados
            groupBoxDados.Controls.Add(lblNIF);
            groupBoxDados.Controls.Add(txtNIF);
            groupBoxDados.Controls.Add(lblNome);
            groupBoxDados.Controls.Add(txtNome);
            groupBoxDados.Controls.Add(lblContacto);
            groupBoxDados.Controls.Add(txtContacto);
            groupBoxDados.Location = new Point(15, 75);
            groupBoxDados.Size = new Size(785, 140);
            groupBoxDados.Text = "Dados do Dono";

            // lblNIF
            lblNIF.AutoSize = true;
            lblNIF.Location = new Point(20, 35);
            lblNIF.Text = "NIF:";

            // txtNIF
            txtNIF.Location = new Point(110, 32);
            txtNIF.Size = new Size(640, 27);

            // lblNome
            lblNome.AutoSize = true;
            lblNome.Location = new Point(20, 70);
            lblNome.Text = "Nome:";

            // txtNome
            txtNome.Location = new Point(110, 67);
            txtNome.Size = new Size(640, 27);

            // lblContacto
            lblContacto.AutoSize = true;
            lblContacto.Location = new Point(20, 105);
            lblContacto.Text = "Contacto:";

            // txtContacto
            txtContacto.Location = new Point(110, 102);
            txtContacto.Size = new Size(640, 27);

            // btnAdicionar
            btnAdicionar.Location = new Point(15, 230);
            btnAdicionar.Size = new Size(110, 40);
            btnAdicionar.BackColor = Color.FromArgb(91, 155, 213);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.FlatAppearance.BorderSize = 0;
            btnAdicionar.Cursor = Cursors.Hand;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.Click += new EventHandler(btnAdicionar_Click);

            // btnEditar
            btnEditar.Location = new Point(135, 230);
            btnEditar.Size = new Size(110, 40);
            btnEditar.BackColor = Color.FromArgb(237, 156, 66);
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Text = "Atualizar";
            btnEditar.Click += new EventHandler(btnEditar_Click);

            // btnEliminar
            btnEliminar.Location = new Point(255, 230);
            btnEliminar.Size = new Size(110, 40);
            btnEliminar.BackColor = Color.FromArgb(217, 110, 110);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += new EventHandler(btnEliminar_Click);

            // dataGridViewDonos
            dataGridViewDonos.Location = new Point(15, 285);
            dataGridViewDonos.Size = new Size(785, 200);
            dataGridViewDonos.ReadOnly = true;
            dataGridViewDonos.MultiSelect = false;
            dataGridViewDonos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewDonos.AllowUserToAddRows = false;
            dataGridViewDonos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewDonos.BackgroundColor = Color.White;
            dataGridViewDonos.BorderStyle = BorderStyle.None;
            dataGridViewDonos.RowHeadersVisible = false;
            dataGridViewDonos.EnableHeadersVisualStyles = false;
            dataGridViewDonos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(91, 155, 213);
            dataGridViewDonos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewDonos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewDonos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewDonos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewDonos.GridColor = Color.FromArgb(225, 232, 240);
            dataGridViewDonos.RowTemplate.Height = 30;
            dataGridViewDonos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 250);
            dataGridViewDonos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(91, 155, 213);
            dataGridViewDonos.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridViewDonos.CellClick += new DataGridViewCellEventHandler(dataGridViewDonos_CellClick);

            // btnVerAnimais
            btnVerAnimais.Location = new Point(15, 500);
            btnVerAnimais.Size = new Size(200, 40);
            btnVerAnimais.BackColor = Color.FromArgb(92, 184, 124);
            btnVerAnimais.ForeColor = Color.White;
            btnVerAnimais.FlatStyle = FlatStyle.Flat;
            btnVerAnimais.FlatAppearance.BorderSize = 0;
            btnVerAnimais.Cursor = Cursors.Hand;
            btnVerAnimais.Text = "Ver Animais do Dono";
            btnVerAnimais.Click += new EventHandler(btnVerAnimais_Click);

            // btnVoltar
            btnVoltar.Location = new Point(600, 500);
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
            txtNIF.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtContacto.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewDonos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnVerAnimais.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVoltar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // GestaoDonos
            MinimumSize = new Size(831, 615);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 560);
            BackColor = Color.FromArgb(222, 235, 247);
            Controls.Add(lblTitulo);
            Controls.Add(groupBoxDados);
            Controls.Add(btnAdicionar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(dataGridViewDonos);
            Controls.Add(btnVerAnimais);
            Controls.Add(btnVoltar);
            Text = "Gestão de Donos";
            StartPosition = FormStartPosition.CenterScreen;

            groupBoxDados.ResumeLayout(false);
            groupBoxDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewDonos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private GroupBox groupBoxDados;
        private Label lblNIF;
        private TextBox txtNIF;
        private Label lblNome;
        private TextBox txtNome;
        private Label lblContacto;
        private TextBox txtContacto;
        private Button btnAdicionar;
        private Button btnEditar;
        private Button btnEliminar;
        private DataGridView dataGridViewDonos;
        private Button btnVerAnimais;
        private Button btnVoltar;
    }
}
