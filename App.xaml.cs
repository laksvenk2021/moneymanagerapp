namespace MoneyManager
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Use IPlatformApplication.Current.Services as per the deprecation notice.
            var loginPage = IPlatformApplication.Current.Services.GetRequiredService<Pages.LoginPage>();
            return new Window(loginPage);
        }
    }
}