using Microsoft.Maui.Controls;
using MoneyManager.ViewModels;

namespace MoneyManager.Pages
{
    public partial class LoginPage : ContentPage
    {
        // Parameterless ctor for the XAML designer and tooling.
        public LoginPage()
            : this(null)
        {
        }

        // DI-friendly ctor used at runtime. Designer will call the parameterless ctor above.
        public LoginPage(LoginViewModel? viewModel = null)
        {
            InitializeComponent();
            BindingContext = viewModel ?? new LoginViewModel();
        }
    }
}