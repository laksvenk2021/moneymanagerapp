using Microsoft.Maui.Controls;
using MoneyManager.ViewModels;
using System;
using MoneyManager.Models; // Add this using directive to resolve OnboardingUser type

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

            // Subscribe to VM events for navigation or password expiry flow
            if (BindingContext is LoginViewModel vm)
            {
                vm.LoginSucceeded += user => OnLoginSucceeded(user);
                vm.RequirePasswordChange += user => OnRequirePasswordChange(user);
            }
        }

        async void OnCreateAccountClicked(object? sender, EventArgs e)
        {
            // Push onboarding page onto the navigation stack
            await Navigation.PushModalAsync(new NavigationPage(new OnboardingPage()));
        }

        async void OnCancelClicked(object? sender, EventArgs e)
        {
            // Close modal or navigate back
            if (Navigation.ModalStack.Count > 0)
                await Navigation.PopModalAsync();
            else if (Navigation.NavigationStack.Count > 1)
                await Navigation.PopAsync();
        }

        private void OnLoginSucceeded(OnboardingUser? user)
        {
            // Navigate to the app main page (replace with your app's root)
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Example: replace current page with a NavigationPage that has a MainPage
                // await Navigation.PushAsync(new MainPage());
                await DisplayAlert("Signed in", $"Welcome {user?.Name}", "OK");
            });
        }

        private void OnRequirePasswordChange(OnboardingUser? user)
        {
            MainThread.BeginInvokeOnMainThread(async () =>
            {
                // Prompt user to update password - navigate to a change-password UI
                await DisplayAlert("Password expired", "Your password is older than 30 days. Please update it.", "OK");
                // Example: await Navigation.PushAsync(new ChangePasswordPage(user));
            });
        }
    }
}