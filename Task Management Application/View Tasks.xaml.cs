using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Task_Management_Application.Data;

namespace Task_Management_Application
{
    /// <summary>
    /// Interaction logic for View_Tasks.xaml
    /// </summary>
    public partial class View_Tasks : Window
    {

        public View_Tasks()
        {
            InitializeComponent();
        }

        Task_DB _context = new Task_DB();
        public void Loadpindingtasks()
        {
            var Loadpindingtasks = _context.Tasks
                .Where(t => t.Status == "Pending" || t.Status == "In Progress").ToList();
                Datagrid.ItemsSource = Loadpindingtasks;
                
        }

        public void completedtasks()
        {
            var completedtasks = _context.Tasks
                .Where(c => c.Status == "Completed").ToList();
                CompletedGrid.ItemsSource = completedtasks;
        }

        private void UpdateStatusButton_Click(object sender, RoutedEventArgs e)
        {

            if (!int.TryParse(TaskIdTB.Text, out int taskid))
            {
                MessageBox.Show("~~~~~~~~~~~~~Please#enter#a#valid#Task#ID~~~~~~~~~~~~~");
            }

            string newstatus = (StatusCB.SelectedItem as ComboBoxItem).Content.ToString();

            var tacktoupdate = _context.Tasks.FirstOrDefault(a => a.TaskID == taskid);

            if (tacktoupdate == null)
            {
                MessageBox.Show("~~~~~~~~~~~~~Task#not#found~~~~~~~~~~~~~");
                return;
            }
            tacktoupdate.Status = newstatus;
            _context.SaveChanges();


            Loadpindingtasks();
            completedtasks();

            MessageBox.Show("~~~~~~~~~~~~~Task#status#updated#successfully~~~~~~~~~~~~~");
        }
    }
}
