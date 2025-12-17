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
using KR_December_Mikheeva.Pages;

namespace KR_December_Mikheeva.Pages
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LogInB_Click(object sender, RoutedEventArgs e)
        {
            int Admin = 1;
            int Professor = 2;
            int Student = 3;
            string login = LoginTB.Text;
            string pass = PassTB.Text;
            if(string.IsNullOrWhiteSpace(login)||string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Вы заплнили не все поля");
                return;
            }
            var LogedStudent = App.DB.Users.FirstOrDefault(x => x.Login ==login && x.Password==pass && x.idRole == Student);
            var LogedAdmin = App.DB.Users.FirstOrDefault(x => x.Login == login && x.Password == pass && x.idRole == Admin);
            var LogedProfessor = App.DB.Users.FirstOrDefault(x => x.Login == login && x.Password == pass && x.idRole == Professor);
            if(LogedAdmin != null)
            {
                NavigationService.Navigate(new AdminPage());

            }
            if (LogedStudent != null)
            {
                NavigationService.Navigate(new StudentPage());
            }
            if (LogedProfessor != null)
            {
                NavigationService.Navigate(new ProfessorPage());
            }
            if(LogedAdmin==null&& LogedStudent==null&& LogedProfessor == null)
            {
                MessageBox.Show("Такого пользователя не существует");
                return;
            }
        }
    }
}
