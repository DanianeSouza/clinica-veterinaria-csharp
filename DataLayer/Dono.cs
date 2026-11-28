using Microsoft.Data.SqlClient;
using System.Data;

namespace DataLayer
{
    /// <summary>
    /// Classe de acesso a dados da entidade Dono. Executa as queries SQL na base de dados.
    /// </summary>
    public class Dono
    {
        private static readonly string connectionString = Ligacao.ConnectionString;

        #region DataOperations

        /// <summary>
        /// Insere um novo dono na base de dados.
        /// </summary>
        public static bool Inserir(string nif, string nome, string contacto)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Donos (NIF, Nome, Contacto) VALUES (@NIF, @Nome, @Contacto)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NIF", nif);
                    cmd.Parameters.AddWithValue("@Nome", nome);
                    cmd.Parameters.AddWithValue("@Contacto", contacto);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }

        /// <summary>
        /// Devolve o dono com o NIF indicado como DataTable (1 linha), ou um DataTable vazio se não existir.
        /// </summary>
        public static DataTable Ler(string nif)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT NIF, Nome, Contacto FROM Donos WHERE NIF = @NIF";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NIF", nif);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// Devolve todos os donos da base de dados como DataTable.
        /// </summary>
        public static DataTable LerTodos()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT NIF, Nome, Contacto FROM Donos";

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
        /// Atualiza o nome e o contacto do dono com o NIF indicado.
        /// </summary>
        public static bool Atualizar(string nif, string nome, string contacto)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE Donos SET Nome = @Nome, Contacto = @Contacto WHERE NIF = @NIF";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nome", nome);
                    cmd.Parameters.AddWithValue("@Contacto", contacto);
                    cmd.Parameters.AddWithValue("@NIF", nif);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        /// <summary>
        /// Elimina o dono com o NIF indicado da base de dados.
        /// </summary>
        public static bool Eliminar(string nif)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Donos WHERE NIF = @NIF";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@NIF", nif);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        #endregion
    }
}
