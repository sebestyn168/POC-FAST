namespace FAST.POC.Blazor.MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "FAST.POC.Blazor.MAUI" };
        }
    }
}
