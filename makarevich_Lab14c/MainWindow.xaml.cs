using makarevich_Lab14c.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace makarevich_Lab14c
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Person person = new Person { Name = "Denis", Age = 18 };

        public List<Person> People = new List<Person>
{
    new Person { Name = "Denis", Age = 30 },
    new Person { Name = "Anton", Age = 18 },
    new Person { Name = "Vladimir", Age = 10 },
    new Person { Name = "Stas", Age = 50 }
};

        public MainWindow()
        {
            InitializeComponent();
            ListBoxNames.ItemsSource = People;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            foreach (var item in ListBoxNames.SelectedItems)
            {
                var person = (Person)item;
                MessageBox.Show(person.Name);
            }
        }
    }
}