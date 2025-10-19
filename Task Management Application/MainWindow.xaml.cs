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
using Task_Management_Application.Data;

namespace Task_Management_Application
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            Task_DB _cotext = new Task_DB();

            var outed = _cotext.User.FirstOrDefault(a => a.Name == username &&   a.Password == password);
            if (outed == null)
            {
                MessageBox.Show("~~~~~~~~~~~~~Please#enter#the#available#entries~~~~~~~~~~~~~");
                return;
            }

            if (outed.Role == "Manager")
            {
                MessageBox.Show("~~~~~~~~~~~~~this#is#Acount#Manager~~~~~~~~~~~~~");
                User_Management Manage = new User_Management();
                Manage.Show();
                this.Close();
            }
            else if (outed.Role == "Employee")
            {
                MessageBox.Show("~~~~~~~~~~~~~this#is#Normal#Acount~~~~~~~~~~~~~");
                View_Tasks view = new View_Tasks();
                view.Show();
                this.Close();
            }
        }

    }
}