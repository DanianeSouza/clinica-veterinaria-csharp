using Microsoft.Data.SqlClient;
using System.Data;

namespace DataLayer
{
    /// <summary>
    /// Classe de acesso a dados da entidade Observacao (tabela ObservacoesClincias).
    /// Executa as queries SQL na base de dados.
    /// </summary>
    public class Observacao
    {
        private static readonly string connectionString = Ligacao.ConnectionString;

        #region DataOperations

        /// <summary>
        /// Insere uma nova observação clínica de uma consulta na base de dados.
        /// </summary>
        public static bool Inserir(int consultaID, string descricao)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "INSERT INTO ObservacoesClincias (ConsultaID, Descricao) VALUES (@ConsultaID, @Descricao)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ConsultaID", consultaID);
                    cmd.Parameters.AddWithValue("@Descricao", descricao);

                    cmd.ExecuteNonQuery();
                }
            }

            return true;
        }

        /// <summary>
        /// Devolve todas as observações clínicas de uma consulta como DataTable.
        /// </summary>
        public static DataTable LerPorConsulta(int consultaID)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT ObservacaoID, ConsultaID, Descricao, DataRegisto FROM ObservacoesClincias WHERE ConsultaID = @ConsultaID";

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
        /// Devolve todas as observações clínicas da base de dados como DataTable.
        /// </summary>
        public static DataTable LerTodos()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT ObservacaoID, ConsultaID, Descricao, DataRegisto FROM ObservacoesClincias";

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
        /// Elimina a observação clínica com o id indicado da base de dados.
        /// </summary>
        public static bool Eliminar(int observacaoID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM ObservacoesClincias WHERE ObservacaoID = @ObservacaoID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ObservacaoID", observacaoID);

                    int linhasAfetadas = cmd.ExecuteNonQuery();
                    return linhasAfetadas > 0;
                }
            }
        }

        #endregion
    }
}
