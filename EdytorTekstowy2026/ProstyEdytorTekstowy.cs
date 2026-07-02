
namespace EdytorTekstowy2026
{
    internal static class ProstyEdytorTekstowy
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(String[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            OknoEdytora OKNO1 = new OknoEdytora();

            ApplicationConfiguration.Initialize();
            if (args.Length > 0)
            {
                OKNO1.NazwaPliku = args[0];
            }
            Application.Run(OKNO1);
            OKNO1 = null;
        }
    }
}