using Microsoft.Maui.Controls;
using MoneyManager.ViewModels;

namespace MoneyManager.Pages
{
    public partial class OnboardingPage : ContentPage
    {
        readonly OnboardingViewModel _viewModel;

        // parameterless for designer
        public OnboardingPage()
            : this(null)
        {
        }

        public OnboardingPage(OnboardingViewModel? viewModel = null)
        {
            InitializeComponent();
            _viewModel = viewModel ?? new OnboardingViewModel();
            BindingContext = _viewModel;

            // navigate back when saved
            _viewModel.Saved += async () =>
            {
                if (Navigation.ModalStack.Count > 0)
                    await Navigation.PopModalAsync();
                else if (Navigation.NavigationStack.Count > 0)
                    await Navigation.PopAsync();
            };
        }
    }
}