using Microsoft.Extensions.DependencyInjection;

namespace Video_05_Valer
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Button());
        }
    }
}