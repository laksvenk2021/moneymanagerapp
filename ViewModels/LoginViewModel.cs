using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MoneyManager.Models;
using MoneyManager.Services;
using Microsoft.Maui.Controls;

namespace MoneyManager.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        string _email = string.Empty;
        string _password = string.Empty;
        bool _isBusy;
        string _errorMessage = string.Empty;

        readonly Command _loginCommand;

        public LoginViewModel()
        {
            _loginCommand = new Command(async () => await ExecuteLoginAsync(), () => !IsBusy);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        // Plaintext only in VM; never persisted
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (SetProperty(ref _isBusy, value))
                    _loginCommand.ChangeCanExecute();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand => _loginCommand;

        // Raised when authentication succeeds
        public event Action<OnboardingUser?>? LoginSucceeded;

        // Raised when authentication requires password update
        public event Action<OnboardingUser?>? RequirePasswordChange;

        async Task ExecuteLoginAsync()
        {
            if (IsBusy)
                return;

            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Email is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Password is required.";
                return;
            }

            IsBusy = true;

            try
            {
                var user = await DatabaseService.GetUserByEmailAsync(Email.Trim());
                if (user == null)
                {
                    ErrorMessage = "Invalid email or password.";
                    return;
                }

                // decrypt stored password and compare
                string decrypted;
                try
                {
                    decrypted = await SecurityService.DecryptAsync(user.Password);
                }
                catch
                {
                    ErrorMessage = "Invalid email or password.";
                    return;
                }

                if (decrypted != Password)
                {
                    ErrorMessage = "Invalid email or password.";
                    return;
                }

                // check for password expiry
                if (DatabaseService.IsPasswordExpired(user, 30))
                {
                    RequirePasswordChange?.Invoke(user);
                    return;
                }

                // Success
                LoginSucceeded?.Invoke(user);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
                // clear plaintext password from VM
                Password = string.Empty;
            }
        }

        protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string? propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return false;

            backingStore = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}