using PR8;
using System.Configuration;
using System.Data;
using System.Windows;

namespace PR8
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ThemeHelper.ApplySaved();
        }
    }
}