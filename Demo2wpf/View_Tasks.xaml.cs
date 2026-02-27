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
    /// Interaction logic for View_Tasks.xaml
    /// </summary>
    public partial class View_Tasks : Page
    {
        User1 uu;
        public View_Tasks(User1 u)
        {
            InitializeComponent();
            this.uu = u;
            this.DataContext = uu;  
            loadTasks();
            
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectedTask = Data.SelectedItem as Task;

            if (selectedTask != null && com.SelectedItem != null)
            {
                using (ManagementEntities dp = new ManagementEntities())
                {
                    var tas = dp.Tasks.Where(x => x.TaskID == selectedTask.TaskID).FirstOrDefault();

                    if (tas != null)
                    {
                        tas.Status = com.SelectedItem.ToString();

                        dp.SaveChanges();

                        MessageBox.Show("Succsse");
                        loadTasks(); 
                    }
                }
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void loadTasks()
        {
            using (ManagementEntities dp = new ManagementEntities())
            {
               
                Data.ItemsSource = dp.Tasks.Where(x => x.Status != "Completed").ToList();
                ComData.ItemsSource = dp.Tasks.Where(x => x.Status == "Completed").ToList();
                com.ItemsSource = dp.Tasks.Select(x => x.Status).Distinct().ToList(); 
            }
        }
    }
}
