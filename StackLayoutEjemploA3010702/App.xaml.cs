using Microsoft.Extensions.DependencyInjection;

namespace StackLayoutEjemploA3010702
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new StackLayoutPage();
        }
    }
}