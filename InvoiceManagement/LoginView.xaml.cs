using System;
using System.Windows;
using System.Windows.Controls;

namespace InvoiceManagement.Views
{
    public partial class LoginView : UserControl
    {
        private const string CorrectPassword = "Test12345";

        public LoginView()
        {
            InitializeComponent();

            Loaded += (s, e) => PasswordBox.Focus();
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            LoginButton.IsEnabled = !string.IsNullOrEmpty(PasswordBox.Password);

            HideErrorMessage();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string enteredPassword = PasswordBox.Password;

            if (enteredPassword == CorrectPassword)
            {
                ShowSuccessMessage();

                MessageBox.Show("Вход выполнен успешно!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                PasswordBox.Clear();
                LoginButton.IsEnabled = false;
            }
            else
            {
                ShowErrorMessage("Неверный пароль. Попробуйте снова.");

                PasswordBox.Focus();
                PasswordBox.SelectAll();
            }
        }

        private void ShowErrorMessage(string message)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(5);
            timer.Tick += (s, e) =>
            {
                HideErrorMessage();
                timer.Stop();
            };
            timer.Start();
        }

        private void HideErrorMessage()
        {
            ErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        private void ShowSuccessMessage()
        {
            ErrorTextBlock.Text = "✓ Успешный вход!";
            ErrorTextBlock.Foreground = System.Windows.Media.Brushes.LightGreen;
            ErrorTextBlock.Visibility = Visibility.Visible;

            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, e) =>
            {
                ErrorTextBlock.Visibility = Visibility.Collapsed;
                ErrorTextBlock.Foreground = System.Windows.Media.Brushes.Red;
                timer.Stop();
            };
            timer.Start();
        }
    }
}
