using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoCaT
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppCompositionRoot.Configure();

            var services = ServiceManager.Instance;
            var powerSource = AppCompositionRoot.CreateTopAreaPowerSource();
            var businessContextSource = AppCompositionRoot.CreateTopAreaBusinessContextSource();
            AppServicesProvider.Configure(services);
            try
            {
                Application.Run(new FormMain(services, powerSource, businessContextSource));
            }
            finally
            {
                services.Dispose();
            }
        }
    }
}