using System;
using System.Configuration;
using System.Windows.Forms;
using AthleticsModel.Service;
using log4net;
using log4net.Config;
using TrackEventManagerCS.GUI;
namespace TrackEventManagerCS
{
    internal static class Program
        {
            private static readonly ILog log = LogManager.GetLogger(typeof(Program));
    
            [STAThread]
            static void Main()
            {
                XmlConfigurator.Configure();
                log.Info("Aplicatia Client a pornit.");
    
                ApplicationConfiguration.Initialize();
    
                try
                {
                    IAthleticsServices service = new AthleticsServicesJsonProxy("127.0.0.1", 55555);
                    LoginForm loginForm = new LoginForm(service); 
                    
                    if (loginForm.ShowDialog() == DialogResult.OK)
                    {
                        log.Info("Autentificare reusita. Deschidere dashboard...");
                        Application.Run(new MainDashboard(service)); 
                    }
                    else
                    {
                        log.Info("Aplicatia se inchide din Login.");
                    }
                }
                catch (Exception ex)
                {
                    log.Fatal("Eroare la deschiderea aplicatiei client.", ex);
                    MessageBox.Show($"Eroare la deschiderea aplicatiei: {ex.Message}", "Eroare Fatala", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
}