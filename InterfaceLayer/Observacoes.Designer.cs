namespace InterfaceLayer
{
    partial class Observacoes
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
            lblAnimal = new Label();
            lblHistorico = new Label();
            txtHistorico = new TextBox();
            lblNova = new Label();
            txtDescricao = new TextBox();
            btnGuardar = new Button();
            btnVoltar = new Button();
            SuspendLayout();

            // lblTitulo
            lblTitulo.Location = new Point(15, 15);
            lblTitulo.Size = new Size(610, 45);
            lblTitulo.BackColor = Color.FromArgb(91, 155, 213);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Text = "Observações Clínicas";

            // lblAnimal
            lblAnimal.AutoSize = true;
            lblAnimal.Location = new Point(15, 70);
            lblAnimal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblAnimal.Text = "Animal:";

            // lblHistorico
            lblHistorico.AutoSize = true;
            lblHistorico.Location = new Point(15, 105);
            lblHistorico.Text = "Observações registadas:";

            // txtHistorico
            txtHistorico.Location = new Point(15, 130);
            txtHistorico.Size = new Size(610, 200);
            txtHistorico.Multiline = true;
            txtHistorico.ReadOnly = true;
            txtHistorico.ScrollBars = ScrollBars.Vertical;

            // lblNova
            lblNova.AutoSize = true;
            lblNova.Location = new Point(15, 345);
            lblNova.Text = "Nova observação:";

            // txtDescricao
            txtDescricao.Location = new Point(15, 370);
            txtDescricao.Size = new Size(610, 90);
            txtDescricao.Multiline = true;

            // btnGuardar
            btnGuardar.Location = new Point(15, 475);
            btnGuardar.Size = new Size(150, 40);
            btnGuardar.BackColor = Color.FromArgb(91, 155, 213);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Text = "Guardar";
            btnGuardar.Click += new EventHandler(btnGuardar_Click);

            // btnVoltar
            btnVoltar.Location = new Point(475, 475);
            btnVoltar.Size = new Size(150, 40);
            btnVoltar.BackColor = Color.FromArgb(127, 127, 127);
            btnVoltar.ForeColor = Color.White;
            btnVoltar.FlatStyle = FlatStyle.Flat;
            btnVoltar.FlatAppearance.BorderSize = 0;
            btnVoltar.Cursor = Cursors.Hand;
            btnVoltar.Text = "Fechar";
            btnVoltar.Click += new EventHandler(btnVoltar_Click);

            // Anchors (interface responsiva ao redimensionar a janela)
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtHistorico.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblNova.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            txtDescricao.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnGuardar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnVoltar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // Observacoes
            MinimumSize = new Size(656, 590);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 535);
            BackColor = Color.FromArgb(222, 235, 247);
            Controls.Add(lblTitulo);
            Controls.Add(lblAnimal);
            Controls.Add(lblHistorico);
            Controls.Add(txtHistorico);
            Controls.Add(lblNova);
            Controls.Add(txtDescricao);
            Controls.Add(btnGuardar);
            Controls.Add(btnVoltar);
            Text = "Observações Clínicas";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblAnimal;
        private Label lblHistorico;
        private TextBox txtHistorico;
        private Label lblNova;
        private TextBox txtDescricao;
        private Button btnGuardar;
        private Button btnVoltar;
    }
}
