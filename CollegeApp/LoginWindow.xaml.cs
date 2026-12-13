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

namespace CollegeApp
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            txtLogin.Focus();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            lblError.Text = "";

            try
            {
                var user = AuthHelper.Authenticate(
                    txtLogin.Text.Trim(),
                    txtPassword.Password);

                if (user == null)
                {
                    lblError.Text = "Неверный логин или пароль.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                Session.CurrentUser = user;
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка подключения к БД.\n" + ex.Message;
            }
        }
    }
}
