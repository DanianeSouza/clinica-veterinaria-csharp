namespace InterfaceLayer
{
    partial class Estatisticas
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
            groupBoxAnimal = new GroupBox();
            lblAnimalMaisConsultas = new Label();
            groupBoxTotal = new GroupBox();
            lblTotalFaturado = new Label();
            groupBoxEspecie = new GroupBox();
            lblEspecieMaisFrequente = new Label();
            btnVoltar = new Button();
            groupBoxAnimal.SuspendLayout();
            groupBoxTotal.SuspendLayout();
            groupBoxEspecie.SuspendLayout();
            SuspendLayout();

            // lblTitulo
            lblTitulo.Location = new Point(15, 15);
            lblTitulo.Size = new Size(610, 45);
            lblTitulo.BackColor = Color.FromArgb(155, 114, 176);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Text = "Estatísticas";

            // groupBoxAnimal
            groupBoxAnimal.Controls.Add(lblAnimalMaisConsultas);
            groupBoxAnimal.Location = new Point(15, 75);
            groupBoxAnimal.Size = new Size(610, 80);
            groupBoxAnimal.Text = "Animal com mais consultas:";

            // lblAnimalMaisConsultas
            lblAnimalMaisConsultas.AutoSize = true;
            lblAnimalMaisConsultas.Location = new Point(20, 40);
            lblAnimalMaisConsultas.Font = new Font("Segoe UI", 11F);
            lblAnimalMaisConsultas.Text = "-";

            // groupBoxTotal
            groupBoxTotal.Controls.Add(lblTotalFaturado);
            groupBoxTotal.Location = new Point(15, 170);
            groupBoxTotal.Size = new Size(610, 80);
            groupBoxTotal.Text = "Total faturado:";

            // lblTotalFaturado
            lblTotalFaturado.AutoSize = true;
            lblTotalFaturado.Location = new Point(20, 40);
            lblTotalFaturado.Font = new Font("Segoe UI", 11F);
            lblTotalFaturado.Text = "-";

            // groupBoxEspecie
            groupBoxEspecie.Controls.Add(lblEspecieMaisFrequente);
            groupBoxEspecie.Location = new Point(15, 265);
            groupBoxEspecie.Size = new Size(610, 80);
            groupBoxEspecie.Text = "Espécie mais frequente:";

            // lblEspecieMaisFrequente
            lblEspecieMaisFrequente.AutoSize = true;
            lblEspecieMaisFrequente.Location = new Point(20, 40);
            lblEspecieMaisFrequente.Font = new Font("Segoe UI", 11F);
            lblEspecieMaisFrequente.Text = "-";

            // btnVoltar
            btnVoltar.Location = new Point(425, 375);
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
            groupBoxAnimal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxTotal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxEspecie.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnVoltar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;

            // Estatisticas
            MinimumSize = new Size(656, 490);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(640, 435);
            BackColor = Color.FromArgb(238, 230, 244);
            Controls.Add(lblTitulo);
            Controls.Add(groupBoxAnimal);
            Controls.Add(groupBoxTotal);
            Controls.Add(groupBoxEspecie);
            Controls.Add(btnVoltar);
            Text = "Estatísticas";
            StartPosition = FormStartPosition.CenterScreen;

            groupBoxAnimal.ResumeLayout(false);
            groupBoxAnimal.PerformLayout();
            groupBoxTotal.ResumeLayout(false);
            groupBoxTotal.PerformLayout();
            groupBoxEspecie.ResumeLayout(false);
            groupBoxEspecie.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private GroupBox groupBoxAnimal;
        private Label lblAnimalMaisConsultas;
        private GroupBox groupBoxTotal;
        private Label lblTotalFaturado;
        private GroupBox groupBoxEspecie;
        private Label lblEspecieMaisFrequente;
        private Button btnVoltar;
    }
}
