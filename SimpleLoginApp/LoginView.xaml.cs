using System.Windows;
using System.Windows.Controls;

namespace SimpleLoginApp
{
    public partial class LoginView : UserControl
    {
        private const string ValidUsername = "student";
        private const string ValidPassword = "pass123";

        public LoginView()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ShowError("Пожалуйста, заполните все поля");
                return;
            }

            if (username == ValidUsername && password == ValidPassword)
            {
                HideError();
                MessageBox.Show($"Добро пожаловать, {username}!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                UsernameTextBox.Clear();
                PasswordBox.Clear();
                UsernameTextBox.Focus();
            }
            else
            {
                ShowError("Неверные данные. Имя: student, пароль: pass123");
            }
        }

        private void ShowError(string message)
        {
            ErrorMessageTextBlock.Text = message;
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }

        private void HideError()
        {
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;
        }
    }
}
