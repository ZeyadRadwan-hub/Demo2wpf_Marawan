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
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Page
    {
        User1 u;
        public Login()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            using(ManagementEntities dp = new ManagementEntities())
            {
                string name = txtUserName.Text;
                string pass = txtpass.Password;

                if(string.IsNullOrEmpty(name) || string.IsNullOrEmpty(pass))
                {
                    MessageBox.Show("Please enter username and password");
                    return;
                }   

                u = dp.User1.Where(x => x.Name == name && x.Password == pass).FirstOrDefault();
                if (u.Role == "Employee")
                {
                    this.NavigationService.Navigate(new View_Tasks(u));
                }
                else
                {
                    this.NavigationService.Navigate(new User_Management(u));
                }
            }
        }
    }
}
