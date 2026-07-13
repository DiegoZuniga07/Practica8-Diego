using Microsoft.Extensions.DependencyInjection;

namespace Controles4032099
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new EjemploControlesPresentacion();
        }
    }
}