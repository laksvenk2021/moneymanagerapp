using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using MoneyManager.Models;
using MoneyManager.Services;
using Microsoft.Maui.Controls;

namespace MoneyManager.ViewModels
{
    public class OnboardingViewModel : INotifyPropertyChanged
    {
        string _name = string.Empty;
        string _mobileNumber = string.Empty;
        string _email = string.Empty;
        string _password = string.Empty;
        bool _isBusy;
        string _errorMessage = string.Empty;

        readonly Command _saveCommand;
        readonly Command _cancelCommand;

        public OnboardingViewModel()
        {
            _saveCommand = new Command(async () => await ExecuteSaveAsync(), () => !IsBusy);
            _cancelCommand = new Command(ExecuteCancel, () => !IsBusy);
        }

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public string MobileNumber
        {
            get => _mobileNumber;
            set => SetProperty(ref _mobileNumber, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        // New: plaintext password in VM only (never persisted)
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
                {
                    _saveCommand.ChangeCanExecute();
                    _cancelCommand.ChangeCanExecute();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand SaveCommand => _saveCommand;
        public ICommand CancelCommand => _cancelCommand;

        // Event raised when a user is saved successfully
        public event Action? Saved;

        async Task ExecuteSaveAsync()
        {
            if (IsBusy)
                return;

            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Name is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(MobileNumber))
            {
                ErrorMessage = "Mobile number is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Email))
            {
                ErrorMessage = "Email is required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 6)
            {
                ErrorMessage = "Password is required (min 6 chars).";
                return;
            }

            IsBusy = true;

            try
            {
                var user = new OnboardingUser
                {
                    Name = Name.Trim(),
                    MobileNumber = MobileNumber.Trim(),
                    Email = Email.Trim(),
                    CreatedUtc = DateTime.UtcNow
                };

                // Debug: ensure VM password is present before encrypting
                Debug.WriteLine($"[Onboarding] Plain password length: {Password?.Length}");

                // Encrypt password before storing
                user.Password = await SecurityService.EncryptAsync(Password);

                // Check encryption result
                Debug.WriteLine($"[Onboarding] Encrypted password length: {user.Password?.Length}");
                if (string.IsNullOrEmpty(user.Password))
                {
                    ErrorMessage = "Failed to encrypt password.";
                    return;
                }

                user.PasswordUpdatedUtc = DateTime.UtcNow;

                await DatabaseService.SaveUserAsync(user);

                // Re-query saved record to verify persistence (helps diagnose schema problems)
                var saved = await DatabaseService.GetUserByEmailAsync(user.Email);
                Debug.WriteLine($"[Onboarding] Saved.Pwd length: {saved?.Password?.Length}");

                if (saved == null)
                {
                    ErrorMessage = "Failed to save account.";
                    return;
                }

                if (string.IsNullOrEmpty(saved.Password))
                {
                    ErrorMessage = "Account saved but password column is empty — possible DB schema mismatch.";
                    return;
                }

                ErrorMessage = "Account created.";
                Saved?.Invoke();

                // Clear plaintext password from VM
                Password = string.Empty;
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Save failed: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        void ExecuteCancel()
        {
            Name = string.Empty;
            MobileNumber = string.Empty;
            Email = string.Empty;
            Password = string.Empty;
            ErrorMessage = string.Empty;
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