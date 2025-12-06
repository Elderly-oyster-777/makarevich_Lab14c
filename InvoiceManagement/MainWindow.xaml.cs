using System.Windows;
using InvoiceManagement.Views;

namespace InvoiceManagement
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Устанавливаем LoginView как начальный контент
            MainContent.Content = new LoginView();
        }
    }
}