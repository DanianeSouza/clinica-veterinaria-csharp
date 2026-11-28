using System.Data;

namespace BusinessLayer
{
    /// <summary>
    /// Classe de lógica de negócio da entidade Consulta.
    /// </summary>
    public class Consulta
    {
        #region Propriedades

        private int consultaID;

        /// <summary>
        /// Obtém ou define o id da consulta. Chave primária (gerada pela base de dados).
        /// </summary>
        public int ConsultaID
        {
            get { return consultaID; }
            set { consultaID = value; }
        }

        private int animalID;

        /// <summary>
        /// Obtém ou define o id do animal (chave estrangeira).
        /// </summary>
        public int AnimalID
        {
            get { return animalID; }
            set { animalID = value; }
        }

        private DateTime data;

        /// <summary>
        /// Obtém ou define a data da consulta.
        /// </summary>
        public DateTime Data
        {
            get { return data; }
            set { data = value; }
        }

        private string motivo = string.Empty;

        /// <summary>
        /// Obtém ou define o motivo da consulta.
        /// </summary>
        public string Motivo
        {
            get { return motivo; }
            set { motivo = value; }
        }

        private decimal valor;

        /// <summary>
        /// Obtém ou define o valor cobrado na consulta.
        /// </summary>
        public decimal Valor
        {
            get { return valor; }
            set { valor = value; }
        }

        private string animalNome = string.Empty;

        /// <summary>
        /// Obtém ou define o nome do animal. Resolvido em C# para apresentação (não está guardado nesta tabela).
        /// </summary>
        public string AnimalNome
        {
            get { return animalNome; }
            set { animalNome = value; }
        }

        #endregion

        #region Construtores

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Consulta"/> com valores por omissão.
        /// </summary>
        public Consulta()
        {
            this.consultaID = 0;
            this.animalID = 0;
            this.data = DateTime.Today;
            this.motivo = string.Empty;
            this.valor = 0;
            this.animalNome = string.Empty;
        }

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Consulta"/> com os valores indicados.
        /// </summary>
        public Consulta(int consultaID, int animalID, DateTime data, string motivo, decimal valor)
            : this()
        {
            this.consultaID = consultaID;
            this.animalID = animalID;
            this.data = data;
            this.motivo = motivo;
            this.valor = valor;
        }

        #endregion

        #region Métodos

        /// <summary>
        /// Insere a consulta na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Inserir()
        {
            return DataLayer.Consulta.Inserir(this.animalID, this.data, this.motivo, this.valor);
        }

        /// <summary>
        /// Lê a consulta da base de dados pelo id e preenche as propriedades da instância.
        /// </summary>
        public bool Ler()
        {
            DataTable dt = DataLayer.Consulta.Ler(this.consultaID);

            if (dt.Rows.Count == 0)
                return false;

            this.animalID = (int)dt.Rows[0]["AnimalID"];
            this.data = (DateTime)dt.Rows[0]["Data"];
            this.motivo = dt.Rows[0]["Motivo"].ToString()!;
            this.valor = (decimal)dt.Rows[0]["Valor"];
            return true;
        }

        /// <summary>
        /// Devolve todas as consultas da base de dados, com o nome do animal resolvido em C#.
        /// </summary>
        public static List<Consulta> LerTodos()
        {
            DataTable dtConsultas = DataLayer.Consulta.LerTodos();
            DataTable dtAnimais = DataLayer.Animal.LerTodos();

            List<Consulta> lista = new List<Consulta>();
            foreach (DataRow row in dtConsultas.Rows)
            {
                Consulta consulta = new Consulta(
                    (int)row["ConsultaID"],
                    (int)row["AnimalID"],
                    (DateTime)row["Data"],
                    row["Motivo"].ToString()!,
                    (decimal)row["Valor"]);

                consulta.AnimalNome = ProcurarNomeAnimal(dtAnimais, consulta.AnimalID);

                lista.Add(consulta);
            }

            return lista;
        }

        /// <summary>
        /// Devolve o histórico de consultas de um animal, ordenado cronologicamente.
        /// A filtragem e a ordenação são feitas em C#.
        /// </summary>
        public static List<Consulta> ConsultasDeAnimal(int animalID)
        {
            List<Consulta> todas = LerTodos();

            List<Consulta> resultado = new List<Consulta>();
            foreach (Consulta consulta in todas)
            {
                if (consulta.AnimalID == animalID)
                    resultado.Add(consulta);
            }

            resultado.Sort((a, b) => a.Data.CompareTo(b.Data));

            return resultado;
        }

        /// <summary>
        /// Atualiza a consulta na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Atualizar()
        {
            return DataLayer.Consulta.Atualizar(this.consultaID, this.animalID, this.data, this.motivo, this.valor);
        }

        /// <summary>
        /// Elimina a consulta da base de dados pelo id.
        /// </summary>
        public bool Eliminar()
        {
            return DataLayer.Consulta.Eliminar(this.consultaID);
        }

        /// <summary>
        /// Auxiliar que procura o nome de um animal pelo id num DataTable de animais.
        /// </summary>
        private static string ProcurarNomeAnimal(DataTable dtAnimais, int animalID)
        {
            foreach (DataRow row in dtAnimais.Rows)
            {
                if ((int)row["AnimalID"] == animalID)
                    return row["Nome"].ToString()!;
            }

            return string.Empty;
        }

        #endregion
    }
}
