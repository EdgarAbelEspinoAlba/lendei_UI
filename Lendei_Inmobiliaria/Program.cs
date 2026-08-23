using Lendei_Inmobiliaria.IU;

namespace Lendei_Inmobiliaria
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763))
            {
                MessageBox.Show(
                    "Esta aplicación requiere Windows 10 ó superior.",
                    "Sistema no compatible",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ApplicationConfiguration.Initialize();
            Application.Run(new BootContext());
        }

        public class BootContext : ApplicationContext
        {
            private readonly Splash splash = new Splash();

            public BootContext()
            {
                splash.Show();
                InitAsync();
            }

            private async void InitAsync()
            {
                try
                {
                    splash.SetStatus("Cargando configuración...");
                    await Task.Delay(800);

                    splash.SetStatus("Conectando servicios...");
                    await Task.Delay(800);

                    splash.SetStatus("Preparando interfaz...");
                    await Task.Delay(800);

                    splash.SetStatus("Listo");
                    await Task.Delay(800);

                    var login = new Login();
                    login.FormClosed += (s, e) => ExitThread();

                    splash.Hide();
                    login.Show();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al iniciar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ExitThread();
                }
                finally
                {
                    splash.Dispose();
                }
            }
        }
    }
}