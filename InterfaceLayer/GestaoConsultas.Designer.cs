namespace InterfaceLayer
{
    partial class GestaoConsultas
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
            lblAnimal = new Label();
            cmbAnimal = new ComboBox();
            lblData = new Label();
            dtpData = new DateTimePicker();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            lblValor = new Label();
            txtValor = new TextBox();
            btnAdicionar = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            dataGridViewConsultas = new DataGridView();
            btnObservacoes = new Button();
            btnHistorico = new Button();
            btnVoltar = new Button();
            groupBoxDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewConsultas).BeginInit();
            SuspendLayout();

            // lblTitulo
            lblTitulo.Location = new Point(15, 15);
            lblTitulo.Size = new Size(785, 45);
            lblTitulo.BackColor = Color.FromArgb(237, 156, 66);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Text = "Consultas";

            // groupBoxDados
            groupBoxDados.Controls.Add(lblAnimal);
            groupBoxDados.Controls.Add(cmbAnimal);
            groupBoxDados.Controls.Add(lblData);
            groupBoxDados.Controls.Add(dtpData);
            groupBoxDados.Controls.Add(lblMotivo);
            groupBoxDados.Controls.Add(txtMotivo);
            groupBoxDados.Controls.Add(lblValor);
            groupBoxDados.Controls.Add(txtValor);
            groupBoxDados.Location = new Point(15, 75);
            groupBoxDados.Size = new Size(785, 170);
            groupBoxDados.Text = "Dados da Consulta";

            // lblAnimal
            lblAnimal.AutoSize = true;
            lblAnimal.Location = new Point(20, 33);
            lblAnimal.Text = "Animal:";

            // cmbAnimal
            cmbAnimal.Location = new Point(110, 30);
            cmbAnimal.Size = new Size(640, 28);
            cmbAnimal.DropDownStyle = ComboBoxStyle.DropDownList;

            // lblData
            lblData.AutoSize = true;
            lblData.Location = new Point(20, 68);
            lblData.Text = "Data:";

            // dtpData
            dtpData.Location = new Point(110, 65);
            dtpData.Size = new Size(250, 27);
            dtpData.Format = DateTimePickerFormat.Short;

            // lblMotivo
            lblMotivo.AutoSize = true;
            lblMotivo.Location = new Point(20, 103);
            lblMotivo.Text = "Motivo:";

            // txtMotivo
            txtMotivo.Location = new Point(110, 100);
            txtMotivo.Size = new Size(640, 27);

            // lblValor
            lblValor.AutoSize = true;
            lblValor.Location = new Point(20, 138);
            lblValor.Text = "Valor:";

            // txtValor
            txtValor.Location = new Point(110, 135);
            txtValor.Size = new Size(640, 27);

            // btnAdicionar
            btnAdicionar.Location = new Point(15, 260);
            btnAdicionar.Size = new Size(110, 40);
            btnAdicionar.BackColor = Color.FromArgb(237, 156, 66);
            btnAdicionar.ForeColor = Color.White;
            btnAdicionar.FlatStyle = FlatStyle.Flat;
            btnAdicionar.FlatAppearance.BorderSize = 0;
            btnAdicionar.Cursor = Cursors.Hand;
            btnAdicionar.Text = "Adicionar";
            btnAdicionar.Click += new EventHandler(btnAdicionar_Click);

            // btnEditar
            btnEditar.Location = new Point(135, 260);
            btnEditar.Size = new Size(110, 40);
            btnEditar.BackColor = Color.FromArgb(240, 180, 110);
            btnEditar.ForeColor = Color.White;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.Cursor = Cursors.Hand;
            btnEditar.Text = "Atualizar";
            btnEditar.Click += new EventHandler(btnEditar_Click);

            // btnEliminar
            btnEliminar.Location = new Point(255, 260);
            btnEliminar.Size = new Size(110, 40);
            btnEliminar.BackColor = Color.FromArgb(217, 110, 110);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.Text = "Eliminar";
            btnEliminar.Click += new EventHandler(btnEliminar_Click);

            // dataGridViewConsultas
            dataGridViewConsultas.Location = new Point(15, 315);
            dataGridViewConsultas.Size = new Size(785, 170);
            dataGridViewConsultas.ReadOnly = true;
            dataGridViewConsultas.MultiSelect = false;
            dataGridViewConsultas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewConsultas.AllowUserToAddRows = false;
            dataGridViewConsultas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewConsultas.BackgroundColor = Color.White;
            dataGridViewConsultas.BorderStyle = BorderStyle.None;
            dataGridViewConsultas.RowHeadersVisible = false;
            dataGridViewConsultas.EnableHeadersVisualStyles = false;
            dataGridViewConsultas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(237, 156, 66);
            dataGridViewConsultas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridViewConsultas.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewConsultas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewConsultas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewConsultas.GridColor = Color.FromArgb(242, 230, 215);
            dataGridViewConsultas.RowTemplate.Height = 30;
            dataGridViewConsultas.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 244, 233);
            dataGridViewConsultas.DefaultCellStyle.SelectionBackColor = Color.FromArgb(237, 156, 66);
            dataGridViewConsultas.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridViewConsultas.CellClick += new DataGridViewCellEventHandler(dataGridViewConsultas_CellClick);

            // btnObservacoes
            btnObservacoes.Location = new Point(15, 500);
            btnObservacoes.Size = new Size(220, 40);
            btnObservacoes.BackColor = Color.FromArgb(91, 155, 213);
            btnObservacoes.ForeColor = Color.White;
            btnObservacoes.FlatStyle = FlatStyle.Flat;
            btnObservacoes.FlatAppearance.BorderSize = 0;
            btnObservacoes.Cursor = Cursors.Hand;
            btnObservacoes.Text = "Abrir Observações Clínicas";
            btnObservacoes.Click += new EventHandler(btnObservacoes_Click);

            // btnHistorico
            btnHistorico.Location = new Point(245, 500);
            btnHistorico.Size = new Size(200, 40);
            btnHistorico.BackColor = Color.FromArgb(237, 156, 66);
            btnHistorico.ForeColor = Color.White;
            btnHistorico.FlatStyle = FlatStyle.Flat;
            btnHistorico.FlatAppearance.BorderSize = 0;
            btnHistorico.Cursor = Cursors.Hand;
            btnHistorico.Text = "Histórico do Animal";
            btnHistorico.Click += new EventHandler(btnHistorico_Click);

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
            cmbAnimal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtMotivo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtValor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewConsultas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnObservacoes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnHistorico.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVoltar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // GestaoConsultas
            MinimumSize = new Size(831, 615);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(815, 560);
            BackColor = Color.FromArgb(252, 240, 224);
            Controls.Add(lblTitulo);
            Controls.Add(groupBoxDados);
            Controls.Add(btnAdicionar);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(dataGridViewConsultas);
            Controls.Add(btnObservacoes);
            Controls.Add(btnHistorico);
            Controls.Add(btnVoltar);
            Text = "Consultas";
            StartPosition = FormStartPosition.CenterScreen;

            groupBoxDados.ResumeLayout(false);
            groupBoxDados.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewConsultas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private GroupBox groupBoxDados;
        private Label lblAnimal;
        private ComboBox cmbAnimal;
        private Label lblData;
        private DateTimePicker dtpData;
        private Label lblMotivo;
        private TextBox txtMotivo;
        private Label lblValor;
        private TextBox txtValor;
        private Button btnAdicionar;
        private Button btnEditar;
        private Button btnEliminar;
        private DataGridView dataGridViewConsultas;
        private Button btnObservacoes;
        private Button btnHistorico;
        private Button btnVoltar;
    }
}
