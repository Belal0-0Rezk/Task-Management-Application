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
using Task_Management_Application.Models;

namespace Task_Management_Application
{
    /// <summary>
    /// Interaction logic for User_Management.xaml
    /// </summary>
    public partial class User_Management : Window
    {
        public User_Management()
        {
            InitializeComponent();
        }

        Task_DB _context = new Task_DB();
        public void Loadtasks()
        {
            var Loadingtasks = _context.Tasks.ToList();
            DataGrid1.ItemsSource = Loadingtasks;
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            string title = TitleTBUser.Text;
            string desc = DecTBUser.Text;
            string statusadd = (StatusCBUser.SelectedItem as ComboBoxItem)?.Content.ToString();
            string employee = EmpNameTBUser.Text;

            var addnewrecored = _context.Tasks.FirstOrDefault(a => a.Employee == employee && a.Title == title && a.Description == desc && a.Status == statusadd);
            if (addnewrecored != null)
            {
                MessageBox.Show("~~~~~~~~~~~~~this#task#already#Exisit~~~~~~~~~~~~~");
                return;
            }
            else 
            { 
                    Tasks newtask = new Tasks
                    {
                        Employee = employee,
                        Title = title,
                        Description = desc,
                        Status = statusadd
                    };
                _context.Tasks.Add(newtask);
                _context.SaveChanges();

                Loadtasks();
            }


        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TaskIdTBUser.Text, out int taskid))
            {
                MessageBox.Show("Please enter avalied Task id");
                return;
            }

            var Edite = _context.Tasks.FirstOrDefault(a => a.TaskID == taskid);
            if (Edite == null)
            {
                MessageBox.Show("Please Enter Avalied entiers");
            }

            Edite.Employee = EmpNameTBUser.Text;
            Edite.Title = TitleTBUser.Text;
            Edite.Description = DecTBUser.Text;
            Edite.Status = (StatusCBUser.SelectedItem as ComboBoxItem).Content.ToString();

            _context.SaveChanges();

            Loadtasks();
            MessageBox.Show("Successful Operation");

        }

        private void DeleteeUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TaskIdTBUser.Text, out int taskid))
            {
                MessageBox.Show("Please Enter Avalied Id");
                return;
            }

            var deletetask = _context.Tasks.FirstOrDefault(b => b.TaskID == taskid);
            if(deletetask == null)
            {
                MessageBox.Show("Sorry this is not found in System");
            }

            deletetask.Employee = EmpNameTBUser.Text;
            deletetask.Title = TitleTBUser.Text;
            deletetask.Description = DecTBUser.Text;
            deletetask.Status = (StatusCBUser.SelectedItem as ComboBoxItem).Content.ToString();


            _context.Remove(deletetask);
            _context.SaveChanges();

            Loadtasks();
        }
    }
}
