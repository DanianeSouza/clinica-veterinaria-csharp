using Microsoft.Data.SqlClient;
using System.Data;

namespace DataLayer
{
    /// <summary>
    /// Classe de acesso a dados da entidade Consulta. Executa as queries SQL na base de dados.
    /// </summary>
    public class Consulta
    {
        private static readonly string connectionString = Ligacao.ConnectionString;

        #region DataOperations

        /// <summary>
        /// Insere uma nova consulta na base de dados.
        /// </summary>
        public static bool Inserir(int animalID, DateTime data, string motivo, decimal valor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO Consultas (AnimalID, Data, Motivo, Valor) VALUES (@AnimalID, @Data, @Motivo, @Valor)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AnimalID", animalID);
                    cmd.Parameters.AddWithValue("@Data", data);
                    cmd.Parameters.AddWithValue("@Motivo", motivo);
                    cmd.Parameters.AddWithValue("@Valor", valor);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }

        /// <summary>
        /// Devolve a consulta com o id indicado como DataTable (1 linha), ou um DataTable vazio se não existir.
        /// </summary>
        public static DataTable Ler(int consultaID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT ConsultaID, AnimalID, Data, Motivo, Valor FROM Consultas WHERE ConsultaID = @ConsultaID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConsultaID", consultaID);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }

            return dt;
        }

        /// <summary>
        /// Devolve todas as consultas da base de dados como DataTable.
        /// </summary>
        public static DataTable LerTodos()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT ConsultaID, AnimalID, Data, Motivo, Valor FROM Consultas";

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
        /// Atualiza os dados da consulta com o id indicado.
        /// </summary>
        public static bool Atualizar(int consultaID, int animalID, DateTime data, string motivo, decimal valor)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "UPDATE Consultas SET AnimalID = @AnimalID, Data = @Data, Motivo = @Motivo, Valor = @Valor WHERE ConsultaID = @ConsultaID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@AnimalID", animalID);
                    cmd.Parameters.AddWithValue("@Data", data);
                    cmd.Parameters.AddWithValue("@Motivo", motivo);
                    cmd.Parameters.AddWithValue("@Valor", valor);
                    cmd.Parameters.AddWithValue("@ConsultaID", consultaID);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        /// <summary>
        /// Elimina a consulta com o id indicado da base de dados.
        /// </summary>
        public static bool Eliminar(int consultaID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Consultas WHERE ConsultaID = @ConsultaID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConsultaID", consultaID);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        #endregion
    }
}
