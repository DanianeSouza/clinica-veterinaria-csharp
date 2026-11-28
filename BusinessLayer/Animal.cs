using System.Data;

namespace BusinessLayer
{
    /// <summary>
    /// Classe de lógica de negócio da entidade Animal.
    /// </summary>
    public class Animal
    {
        #region Propriedades

        private int animalID;

        /// <summary>
        /// Obtém ou define o id do animal. Chave primária (gerada pela base de dados).
        /// </summary>
        public int AnimalID
        {
            get { return animalID; }
            set { animalID = value; }
        }

        private string nome = string.Empty;

        /// <summary>
        /// Obtém ou define o nome do animal.
        /// </summary>
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        private string especie = string.Empty;

        /// <summary>
        /// Obtém ou define a espécie do animal.
        /// </summary>
        public string Especie
        {
            get { return especie; }
            set { especie = value; }
        }

        private string raca = string.Empty;

        /// <summary>
        /// Obtém ou define a raça do animal.
        /// </summary>
        public string Raca
        {
            get { return raca; }
            set { raca = value; }
        }

        private decimal peso;

        /// <summary>
        /// Obtém ou define o peso do animal.
        /// </summary>
        public decimal Peso
        {
            get { return peso; }
            set { peso = value; }
        }

        private string donoNIF = string.Empty;

        /// <summary>
        /// Obtém ou define o NIF do dono (chave estrangeira).
        /// </summary>
        public string DonoNIF
        {
            get { return donoNIF; }
            set { donoNIF = value; }
        }

        private string donoNome = string.Empty;

        /// <summary>
        /// Obtém ou define o nome do dono. Resolvido em C# para apresentação (não está guardado nesta tabela).
        /// </summary>
        public string DonoNome
        {
            get { return donoNome; }
            set { donoNome = value; }
        }

        private byte[]? foto;

        /// <summary>
        /// Obtém ou define a foto do animal (bytes da imagem). Pode ser nula se o animal não tiver foto.
        /// </summary>
        public byte[]? Foto
        {
            get { return foto; }
            set { foto = value; }
        }

        #endregion

        #region Construtores

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Animal"/> com valores por omissão.
        /// </summary>
        public Animal()
        {
            this.animalID = 0;
            this.nome = string.Empty;
            this.especie = string.Empty;
            this.raca = string.Empty;
            this.peso = 0;
            this.donoNIF = string.Empty;
            this.donoNome = string.Empty;
            this.foto = null;
        }

        /// <summary>
        /// Inicializa uma nova instância de <see cref="Animal"/> com os valores indicados.
        /// </summary>
        public Animal(int animalID, string nome, string especie, string raca, decimal peso, string donoNIF)
            : this()
        {
            this.animalID = animalID;
            this.nome = nome;
            this.especie = especie;
            this.raca = raca;
            this.peso = peso;
            this.donoNIF = donoNIF;
        }

        #endregion

        #region Métodos

        /// <summary>
        /// Insere o animal na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Inserir()
        {
            return DataLayer.Animal.Inserir(this.nome, this.especie, this.raca, this.peso, this.donoNIF, this.foto);
        }

        /// <summary>
        /// Lê o animal da base de dados pelo id e preenche as propriedades da instância.
        /// </summary>
        public bool Ler()
        {
            DataTable dt = DataLayer.Animal.Ler(this.animalID);

            if (dt.Rows.Count == 0)
                return false;

            this.nome = dt.Rows[0]["Nome"].ToString()!;
            this.especie = dt.Rows[0]["Especie"].ToString()!;
            this.raca = dt.Rows[0]["Raca"].ToString()!;
            this.peso = (decimal)dt.Rows[0]["Peso"];
            this.donoNIF = dt.Rows[0]["DonoNIF"].ToString()!;
            this.foto = LerFoto(dt.Rows[0]);
            return true;
        }

        /// <summary>
        /// Devolve todos os animais da base de dados, com o nome do dono resolvido em C#.
        /// </summary>
        public static List<Animal> LerTodos()
        {
            DataTable dtAnimais = DataLayer.Animal.LerTodos();
            DataTable dtDonos = DataLayer.Dono.LerTodos();

            List<Animal> lista = new List<Animal>();
            foreach (DataRow row in dtAnimais.Rows)
            {
                Animal animal = new Animal(
                    (int)row["AnimalID"],
                    row["Nome"].ToString()!,
                    row["Especie"].ToString()!,
                    row["Raca"].ToString()!,
                    (decimal)row["Peso"],
                    row["DonoNIF"].ToString()!);

                animal.DonoNome = ProcurarNomeDono(dtDonos, animal.DonoNIF);
                animal.Foto = LerFoto(row);

                lista.Add(animal);
            }

            return lista;
        }

        /// <summary>
        /// Devolve todos os animais cujo nome ou espécie contém o texto procurado.
        /// A filtragem é feita em C#.
        /// </summary>
        public static List<Animal> PesquisarPorNomeOuEspecie(string texto)
        {
            List<Animal> todos = LerTodos();

            List<Animal> resultado = new List<Animal>();
            foreach (Animal animal in todos)
            {
                if (animal.Nome.ToLower().Contains(texto.ToLower()) ||
                    animal.Especie.ToLower().Contains(texto.ToLower()))
                {
                    resultado.Add(animal);
                }
            }

            return resultado;
        }

        /// <summary>
        /// Atualiza o animal na base de dados com os valores atuais das propriedades.
        /// </summary>
        public bool Atualizar()
        {
            return DataLayer.Animal.Atualizar(this.animalID, this.nome, this.especie, this.raca, this.peso, this.donoNIF, this.foto);
        }

        /// <summary>
        /// Elimina o animal da base de dados pelo id.
        /// </summary>
        public bool Eliminar()
        {
            return DataLayer.Animal.Eliminar(this.animalID);
        }

        /// <summary>
        /// Auxiliar que procura o nome de um dono pelo NIF num DataTable de donos.
        /// </summary>
        private static string ProcurarNomeDono(DataTable dtDonos, string nif)
        {
            foreach (DataRow row in dtDonos.Rows)
            {
                if (row["NIF"].ToString() == nif)
                    return row["Nome"].ToString()!;
            }

            return string.Empty;
        }

        /// <summary>
        /// Auxiliar que lê a coluna Foto de uma linha, devolvendo null se estiver vazia.
        /// </summary>
        private static byte[]? LerFoto(DataRow row)
        {
            if (row["Foto"] == DBNull.Value)
                return null;

            return (byte[])row["Foto"];
        }

        #endregion
    }
}
