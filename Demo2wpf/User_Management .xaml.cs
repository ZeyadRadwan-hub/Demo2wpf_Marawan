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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Demo2wpf
{
    /// <summary>
    /// Interaction logic for User_Management.xaml
    /// </summary>
    public partial class User_Management : Page
    {
        User1 User1;
        public User_Management()
        {
            InitializeComponent();
        }

        public User_Management(User1 u)
        {
            InitializeComponent();
            loded();
         
            this.User1 = u;
           
        }


        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            using (ManagementEntities dp = new ManagementEntities())
            {

                Task t = new Task
                {
                    TaskID = int.Parse(txtid.Text),
                    Title = txtt.Text,
                    Description = txtde.Text,
                    Status = Conm.Text,
                };
                dp.Tasks.Add(t);
                dp.SaveChanges();
                MessageBox.Show("Added");
            }
            loded();
        }

 

        private void loded()
        {
            using (ManagementEntities dp = new ManagementEntities())
            {
                var tasks = dp.Tasks.ToList();
                Data.ItemsSource = tasks;
                Conm.ItemsSource = tasks.Select(x => x.Status).Distinct().ToList();
            }
        }

        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = Data.SelectedItem as Task;
            using (ManagementEntities dp = new ManagementEntities())
            {
                var se = dp.Tasks.Where(x => x.TaskID == selectedTask.TaskID).FirstOrDefault();
                if(se != null)
                {
                    dp.Tasks.Remove(se);
                    dp.SaveChanges();
                    MessageBox.Show("Deleted");
                    loded();
                }
            }
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = Data.SelectedItem as Task;
            using (ManagementEntities dp = new ManagementEntities())
            {
                var taskToEdit = dp.Tasks.Where(x => x.TaskID == selectedTask.TaskID).FirstOrDefault();
                if (taskToEdit != null)
                {
                    taskToEdit.TaskID = int.Parse(txtid.Text);
                    taskToEdit.Title = txtt.Text;
                    taskToEdit.Description = txtde.Text;
                    taskToEdit.Status = Conm.Text;
                    dp.SaveChanges();
                    MessageBox.Show("Edited");
                    loded();
                }
            }
        }
    }
}
