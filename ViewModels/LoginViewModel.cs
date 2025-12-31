using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using System.Collections.Generic;

namespace MoneyManager.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        string _mobileNumber = string.Empty;
        string _password = string.Empty;
        bool _isBusy;
        string _errorMessage = string.Empty;

        readonly Command _submitCommand;
        readonly Command _cancelCommand;

        public LoginViewModel()
        {
            _submitCommand = new Command(async () => await ExecuteLoginAsync(), () => !IsBusy);
            _cancelCommand = new Command(ExecuteCancel, () => !IsBusy);
        }

        public string MobileNumber
        {
            get => _mobileNumber;
            set => SetProperty(ref _mobileNumber, value);
        }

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
                    _submitCommand.ChangeCanExecute();
                    _cancelCommand.ChangeCanExecute();
                }
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand SubmitCommand => _submitCommand;
        public ICommand CancelCommand => _cancelCommand;

        async Task ExecuteLoginAsync()
        {
            if (IsBusy)
                return;

            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(MobileNumber))
            {
                ErrorMessage = "Mobile number is required.";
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
                // Simulate an authentication call
                await Task.Delay(800);

                // Very basic validation: adjust to your backend rules
                if (MobileNumber.Length < 7 || Password.Length < 4)
                {
                    ErrorMessage = "Invalid credentials.";
                }
                else
                {
                    ErrorMessage = "Login successful.";
                    // TODO: navigate or raise event on success
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        void ExecuteCancel()
        {
            MobileNumber = string.Empty;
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