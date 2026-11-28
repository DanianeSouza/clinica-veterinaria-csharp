namespace DataLayer
{
    /// <summary>
    /// Ponto unico de onde vem a ligacao a base de dados (sem palavra-passe no codigo).
    /// Ordem: variavel de ambiente CLINICA_DB, depois o ficheiro opcional
    /// Ligacao.Local.cs (so neste computador, fora do GitHub) e, por fim,
    /// a ligacao padrao com autenticacao do Windows.
    /// </summary>
    public static partial class Ligacao
    {
        private const string Padrao =
            "Data Source=localhost,1433;Initial Catalog=ClinicaVeterinaria;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";

        static partial void CarregarLocal(ref string? valor);

        public static string ConnectionString
        {
            get
            {
                string? valor = Environment.GetEnvironmentVariable("CLINICA_DB");
                if (string.IsNullOrWhiteSpace(valor)) CarregarLocal(ref valor);
                return string.IsNullOrWhiteSpace(valor) ? Padrao : valor;
            }
        }
    }
}
