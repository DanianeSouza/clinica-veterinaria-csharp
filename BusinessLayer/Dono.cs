using System.Data;

namespace BusinessLayer
{
    /// <summary>
    /// Classe de lógica de negócio da entidade Dono.
    /// </summary>
    public class Dono
    {
        #region Propriedades

        private string nif = string.Empty;

        /// <summary>
        /// Obtém ou define o NIF do dono. Chave primária.
        /// </summary>
        public string NIF
        {
            get { return nif; }
            set { nif = value; }
        }

        private string nome = string.Empty;

        /// <summary>
        /// Obtém ou define o nome do dono.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        private string contacto = string.Empty;

        /// <summary>
        /// Obtém ou define o contacto do dono.
        /// </summary>
        public string Contacto
        {
            get { return contacto; }
            set { contacto = value; }
        }

        #endregion

        #region Construtores

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Dono"/> com valores por omissão.
        /// </summary>
        public Dono()
        {
            this.nif = string.Empty;
            this.nome = string.Empty;
            this.contacto = string.Empty;
        }

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Dono"/> com os valores indicados.
        /// </summary>
        public Dono(string nif, string nome, string contacto)
            : this()
        {
            this.nif = nif;
            this.nome = nome;
            this.contacto = contacto;
        }

        #endregion

        #region Métodos

        /// <summary>
        /// Insere o dono na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Inserir()
        {
            return DataLayer.Dono.Inserir(this.nif, this.nome, this.contacto);
        }

        /// <summary>
        /// Lê o dono da base de dados pelo NIF e preenche as propriedades da instância.
        /// </summary>
        public bool Ler()
        {
            DataTable dt = DataLayer.Dono.Ler(this.nif);

            if (dt.Rows.Count == 0)
                return false;

            this.nome = dt.Rows[0]["Nome"].ToString()!;
            this.contacto = dt.Rows[0]["Contacto"].ToString()!;
            return true;
        }

        /// <summary>
        /// Devolve todos os donos da base de dados.
        /// </summary>
        public static List<Dono> LerTodos()
        {
            DataTable dt = DataLayer.Dono.LerTodos();

            List<Dono> lista = new List<Dono>();
            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new Dono(row["NIF"].ToString()!, row["Nome"].ToString()!, row["Contacto"].ToString()!));
            }

            return lista;
        }

        /// <summary>
        /// Atualiza o dono na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Atualizar()
        {
            return DataLayer.Dono.Atualizar(this.nif, this.nome, this.contacto);
        }

        /// <summary>
        /// Elimina o dono da base de dados pelo NIF.
        /// </summary>
        public bool Eliminar()
        {
            return DataLayer.Dono.Eliminar(this.nif);
        }

        /// <summary>
        /// Regra de negócio: verifica se este dono tem animais associados.
        /// Um dono só pode ser eliminado se não tiver animais.
        /// </summary>
        public bool TemAnimaisAssociados()
        {
            DataTable dt = DataLayer.Animal.LerTodos();

            foreach (DataRow row in dt.Rows)
            {
                if (row["DonoNIF"].ToString() == this.nif)
                    return true;
            }

            return false;
        }

        #endregion
    }
}
