namespace InterfaceLayer
{
    partial class MenuPrincipal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            pnlBotoes = new Panel();
            btnDonos = new Button();
            btnAnimais = new Button();
            btnConsultas = new Button();
            btnEstatisticas = new Button();
            pnlBotoes.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitulo.BackColor = Color.FromArgb(79, 129, 189);
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Padding = new Padding(15, 0, 0, 0);
            lblTitulo.Size = new Size(650, 50);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Clínica Veterinária – Menu";
            lblTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBotoes
            // 
            pnlBotoes.Anchor = AnchorStyles.None;
            pnlBotoes.BackColor = Color.FromArgb(222, 235, 247);
            pnlBotoes.Controls.Add(btnDonos);
            pnlBotoes.Controls.Add(btnAnimais);
            pnlBotoes.Controls.Add(btnConsultas);
            pnlBotoes.Controls.Add(btnEstatisticas);
            pnlBotoes.Location = new Point(40, 101);
            pnlBotoes.Name = "pnlBotoes";
            pnlBotoes.Size = new Size(610, 250);
            pnlBotoes.TabIndex = 1;
            // 
            // btnDonos
            // 
            btnDonos.BackColor = Color.FromArgb(91, 155, 213);
            btnDonos.Cursor = Cursors.Hand;
            btnDonos.FlatAppearance.BorderSize = 0;
            btnDonos.FlatStyle = FlatStyle.Flat;
            btnDonos.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnDonos.ForeColor = Color.White;
            btnDonos.Location = new Point(0, 0);
            btnDonos.Name = "btnDonos";
            btnDonos.Size = new Size(290, 110);
            btnDonos.TabIndex = 0;
            btnDonos.Text = "Donos";
            btnDonos.UseVisualStyleBackColor = false;
            btnDonos.Click += btnDonos_Click;
            // 
            // btnAnimais
            // 
            btnAnimais.BackColor = Color.FromArgb(92, 184, 124);
            btnAnimais.Cursor = Cursors.Hand;
            btnAnimais.FlatAppearance.BorderSize = 0;
            btnAnimais.FlatStyle = FlatStyle.Flat;
            btnAnimais.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnAnimais.ForeColor = Color.White;
            btnAnimais.Location = new Point(320, 0);
            btnAnimais.Name = "btnAnimais";
            btnAnimais.Size = new Size(290, 110);
            btnAnimais.TabIndex = 1;
            btnAnimais.Text = "Animais";
            btnAnimais.UseVisualStyleBackColor = false;
            btnAnimais.Click += btnAnimais_Click;
            // 
            // btnConsultas
            // 
            btnConsultas.BackColor = Color.FromArgb(237, 156, 66);
            btnConsultas.Cursor = Cursors.Hand;
            btnConsultas.FlatAppearance.BorderSize = 0;
            btnConsultas.FlatStyle = FlatStyle.Flat;
            btnConsultas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnConsultas.ForeColor = Color.White;
            btnConsultas.Location = new Point(0, 140);
            btnConsultas.Name = "btnConsultas";
            btnConsultas.Size = new Size(290, 110);
            btnConsultas.TabIndex = 2;
            btnConsultas.Text = "Consultas";
            btnConsultas.UseVisualStyleBackColor = false;
            btnConsultas.Click += btnConsultas_Click;
            // 
            // btnEstatisticas
            // 
            btnEstatisticas.BackColor = Color.FromArgb(155, 114, 176);
            btnEstatisticas.Cursor = Cursors.Hand;
            btnEstatisticas.FlatAppearance.BorderSize = 0;
            btnEstatisticas.FlatStyle = FlatStyle.Flat;
            btnEstatisticas.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnEstatisticas.ForeColor = Color.White;
            btnEstatisticas.Location = new Point(320, 140);
            btnEstatisticas.Name = "btnEstatisticas";
            btnEstatisticas.Size = new Size(290, 110);
            btnEstatisticas.TabIndex = 3;
            btnEstatisticas.Text = "Estatísticas";
            btnEstatisticas.UseVisualStyleBackColor = false;
            btnEstatisticas.Click += btnEstatisticas_Click;
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(222, 235, 247);
            ClientSize = new Size(690, 383);
            Controls.Add(lblTitulo);
            Controls.Add(pnlBotoes);
            MinimumSize = new Size(706, 430);
            Name = "MenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Clínica Veterinária";
            pnlBotoes.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitulo;
        private Panel pnlBotoes;
        private Button btnDonos;
        private Button btnAnimais;
        private Button btnConsultas;
        private Button btnEstatisticas;
    }
}
