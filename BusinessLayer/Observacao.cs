using System.Data;

namespace BusinessLayer
{
    /// <summary>
    /// Classe de lógica de negócio da entidade Observacao (observações clínicas).
    /// As observações são guardadas na base de dados (tabela ObservacoesClincias)
    /// e também num ficheiro .txt por animal.
    /// </summary>
    public class Observacao
    {
        #region Propriedades

        private int observacaoID;

        /// <summary>
        /// Obtém ou define o id da observação. Chave primária (gerada pela base de dados).
        /// </summary>
        public int ObservacaoID
        {
            get { return observacaoID; }
            set { observacaoID = value; }
        }

        private int consultaID;

        /// <summary>
        /// Obtém ou define o id da consulta (chave estrangeira).
        /// </summary>
        public int ConsultaID
        {
            get { return consultaID; }
            set { consultaID = value; }
        }

        private string descricao = string.Empty;

        /// <summary>
        /// Obtém ou define a descrição da observação.
        /// </summary>
        public string Descricao
        {
            get { return descricao; }
            set { descricao = value; }
        }

        #endregion

        #region Construtores

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Observacao"/> com valores por omissão.
        /// </summary>
        public Observacao()
        {
            this.observacaoID = 0;
            this.consultaID = 0;
            this.descricao = string.Empty;
        }

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Observacao"/> com os valores indicados.
        /// </summary>
        public Observacao(int consultaID, string descricao)
            : this()
        {
            this.consultaID = consultaID;
            this.descricao = descricao;
        }

        #endregion

        #region Métodos

        /// <summary>
        /// Insere a observação na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Inserir()
        {
            return DataLayer.Observacao.Inserir(this.consultaID, this.descricao);
        }

        /// <summary>
        /// Devolve todas as observações de uma consulta.
        /// </summary>
        public static List<Observacao> LerPorConsulta(int consultaID)
        {
            DataTable dt = DataLayer.Observacao.LerPorConsulta(consultaID);

            List<Observacao> lista = new List<Observacao>();
            foreach (DataRow row in dt.Rows)
            {
                Observacao observacao = new Observacao((int)row["ConsultaID"], row["Descricao"].ToString()!);
                observacao.ObservacaoID = (int)row["ObservacaoID"];
                lista.Add(observacao);
            }

            return lista;
        }

        /// <summary>
        /// EXTRA: acrescenta uma observação ao ficheiro .txt do animal.
        /// Um ficheiro por animal, guardado na pasta "ObservacoesClinicas" ao lado da aplicação.
        /// </summary>
        public static void GuardarEmFicheiro(int animalID, string animalNome, string descricao)
        {
            string pasta = Path.Combine(AppContext.BaseDirectory, "ObservacoesClinicas");

            if (!Directory.Exists(pasta))
                Directory.CreateDirectory(pasta);

            string caminho = Path.Combine(pasta, "Animal_" + animalID + ".txt");

            string linha = DateTime.Now.ToString("yyyy-MM-dd HH:mm") + " | " + animalNome + " | " + descricao;

            File.AppendAllText(caminho, linha + Environment.NewLine);
        }

        /// <summary>
        /// EXTRA: lê todas as observações guardadas no ficheiro .txt do animal.
        /// Devolve uma string vazia se o ficheiro não existir.
        /// </summary>
        public static string LerDoFicheiro(int animalID)
        {
            string pasta = Path.Combine(AppContext.BaseDirectory, "ObservacoesClinicas");
            string caminho = Path.Combine(pasta, "Animal_" + animalID + ".txt");

            if (!File.Exists(caminho))
                return string.Empty;

            return File.ReadAllText(caminho);
        }

        #endregion
    }
}
