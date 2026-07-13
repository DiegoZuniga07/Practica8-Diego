using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio09Grid4032099
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new EjercicioGrid();
        }
    }
}