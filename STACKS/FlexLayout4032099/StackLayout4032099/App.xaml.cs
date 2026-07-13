using Microsoft.Extensions.DependencyInjection;

namespace StackLayout4032099
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new StackLayout();
        }
    }
}