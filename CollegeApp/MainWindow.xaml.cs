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

namespace CollegeApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var u = Session.CurrentUser;
            lblUser.Text = u != null
                ? $"{u.FullName} ({u.Role})"
                : "—";
        }

        private void btnStudents_Click(object sender, RoutedEventArgs e)
            => new StudentsWindow { Owner = this }.ShowDialog();

        private void btnGrades_Click(object sender, RoutedEventArgs e)
            => new GradesWindow { Owner = this }.ShowDialog();

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Выйти из аккаунта?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question)
                != MessageBoxResult.Yes)
                return;

            Session.Clear();

            Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var login = new LoginWindow();
            if (login.ShowDialog() == true)
            {
                var newMain = new MainWindow();
                Application.Current.MainWindow = newMain;
                newMain.Show();
                Close();

                Application.Current.ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            else
            {
                Application.Current.Shutdown();
            }
        }
        private void btnStatement_Click(object sender, RoutedEventArgs e)
    => new StatementWindow { Owner = this }.ShowDialog();

        private void btnReport_Click(object sender, RoutedEventArgs e)
            => new GroupReportWindow { Owner = this }.ShowDialog();
    }
}
