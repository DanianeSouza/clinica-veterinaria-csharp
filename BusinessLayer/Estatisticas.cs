namespace BusinessLayer
{
    /// <summary>
    /// Classe de lógica de negócio que calcula as estatísticas da clínica.
    /// Todos os cálculos são feitos em C# a partir das listas devolvidas pelas outras classes de negócio.
    /// </summary>
    public class Estatisticas
    {
        #region Métodos

        /// <summary>
        /// Devolve o animal com mais consultas, formatado como "Nome (N consultas)".
        /// </summary>
        public static string AnimalComMaisConsultas()
        {
            List<Consulta> consultas = Consulta.LerTodos();

            if (consultas.Count == 0)
                return "Sem dados";

            // Conta as consultas por id de animal.
            Dictionary<int, int> contagem = new Dictionary<int, int>();
            foreach (Consulta consulta in consultas)
            {
                if (contagem.ContainsKey(consulta.AnimalID))
                    contagem[consulta.AnimalID] = contagem[consulta.AnimalID] + 1;
                else
                    contagem[consulta.AnimalID] = 1;
            }

            // Procura o animal com a contagem mais alta.
            int melhorAnimalID = 0;
            int maisConsultas = 0;
            foreach (KeyValuePair<int, int> par in contagem)
            {
                if (par.Value > maisConsultas)
                {
                    maisConsultas = par.Value;
                    melhorAnimalID = par.Key;
                }
            }

            // Procura o nome desse animal.
            string nome = string.Empty;
            foreach (Consulta consulta in consultas)
            {
                if (consulta.AnimalID == melhorAnimalID)
                {
                    nome = consulta.AnimalNome;
                    break;
                }
            }

            return nome + " (" + maisConsultas + " consultas)";
        }

        /// <summary>
        /// Devolve o total faturado em todas as consultas.
        /// </summary>
        public static decimal TotalFaturado()
        {
            List<Consulta> consultas = Consulta.LerTodos();

            decimal total = 0;
            foreach (Consulta consulta in consultas)
            {
                total = total + consulta.Valor;
            }

            return total;
        }

        /// <summary>
        /// Devolve a espécie mais frequente, formatada como "Especie (N animais)".
        /// </summary>
        public static string EspecieMaisFrequente()
        {
            List<Animal> animais = Animal.LerTodos();

            if (animais.Count == 0)
                return "Sem dados";

            // Conta os animais por espécie.
            Dictionary<string, int> contagem = new Dictionary<string, int>();
            foreach (Animal animal in animais)
            {
                if (contagem.ContainsKey(animal.Especie))
                    contagem[animal.Especie] = contagem[animal.Especie] + 1;
                else
                    contagem[animal.Especie] = 1;
            }

            // Procura a espécie com a contagem mais alta.
            string melhorEspecie = string.Empty;
            int maisAnimais = 0;
            foreach (KeyValuePair<string, int> par in contagem)
            {
                if (par.Value > maisAnimais)
                {
                    maisAnimais = par.Value;
                    melhorEspecie = par.Key;
                }
            }

            return melhorEspecie + " (" + maisAnimais + " animais)";
        }

        #endregion
    }
}
