using Microsoft.Data.SqlClient;
using System.Data;

namespace DataLayer
{
    /// <summary>
    /// Classe de acesso a dados da entidade Animal. Executa as queries SQL na base de dados.
    /// </summary>
    public class Animal
    {
        private static readonly string connectionString = Ligacao.ConnectionString;

        #region DataOperations

        /// <summary>
        /// Insere um novo animal na base de dados (a foto pode ser nula).
        /// </summary>
        public static bool Inserir(string nome, string especie, string raca, decimal peso, string donoNIF, byte[]? foto)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Animais (Nome, Especie, Raca, Peso, DonoNIF, Foto) VALUES (@Nome, @Especie, @Raca, @Peso, @DonoNIF, @Foto)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", nome);
                    cmd.Parameters.AddWithValue("@Especie", especie);
                    cmd.Parameters.AddWithValue("@Raca", raca);
                    cmd.Parameters.AddWithValue("@Peso", peso);
                    cmd.Parameters.AddWithValue("@DonoNIF", donoNIF);
                    cmd.Parameters.AddWithValue("@Foto", (object?)foto ?? DBNull.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }

        /// <summary>
        /// Devolve o animal com o id indicado como DataTable (1 linha), ou um DataTable vazio se não existir.
        /// </summary>
        public static DataTable Ler(int animalID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT AnimalID, Nome, Especie, Raca, Peso, DonoNIF, Foto FROM Animais WHERE AnimalID = @AnimalID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AnimalID", animalID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// Devolve todos os animais da base de dados como DataTable.
        /// </summary>
        public static DataTable LerTodos()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT AnimalID, Nome, Especie, Raca, Peso, DonoNIF, Foto FROM Animais";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// Atualiza os dados do animal com o id indicado (a foto pode ser nula).
        /// </summary>
        public static bool Atualizar(int animalID, string nome, string especie, string raca, decimal peso, string donoNIF, byte[]? foto)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE Animais SET Nome = @Nome, Especie = @Especie, Raca = @Raca, Peso = @Peso, DonoNIF = @DonoNIF, Foto = @Foto WHERE AnimalID = @AnimalID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", nome);
                    cmd.Parameters.AddWithValue("@Especie", especie);
                    cmd.Parameters.AddWithValue("@Raca", raca);
                    cmd.Parameters.AddWithValue("@Peso", peso);
                    cmd.Parameters.AddWithValue("@DonoNIF", donoNIF);
                    cmd.Parameters.AddWithValue("@Foto", (object?)foto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@AnimalID", animalID);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        /// <summary>
        /// Elimina o animal com o id indicado da base de dados.
        /// </summary>
        public static bool Eliminar(int animalID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Animais WHERE AnimalID = @AnimalID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AnimalID", animalID);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        #endregion
    }
}
