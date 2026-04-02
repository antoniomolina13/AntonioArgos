using AntonioArgos.ViewModels;
using AntonioArgos.Views;
using Microsoft.Extensions.DependencyInjection;

namespace AntonioArgos
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new LoginPage());

        }
    }
}