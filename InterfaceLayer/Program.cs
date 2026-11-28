namespace InterfaceLayer
{
    internal static class Program
    {
        /// <summary>
        /// O ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Para personalizar a configuração do aplicativo, como definir configurações de DPI alto ou fonte padrão,
            // veja https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MenuPrincipal());
        }
    }
}
