using System;
using System.Windows.Forms;

namespace MouseMacroPlayer
{
    internal static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // ApplicationConfiguration.Initialize():
            //   - Application.EnableVisualStyles()
            //   - Application.SetCompatibleTextRenderingDefault(false)
            //   - DPI 모드: .csproj의 ApplicationHighDpiMode(PerMonitorV2) 적용
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
