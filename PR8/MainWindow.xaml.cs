using PR8.Pages;
using PR8;
using PR8.Pages;
using System.Windows;
using System.Windows.Controls;

namespace PR8
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        private void ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            ThemeHelper.Toggle();
        }
    }
}