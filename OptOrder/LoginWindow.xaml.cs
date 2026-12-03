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
using System.Data.SQLite;

namespace OptOrder
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Log_Click(object sender, RoutedEventArgs e)
        {
            using (var conn = Db.Open())
            using (var cmd = new SQLiteCommand("Select PasswordHash, Role FROM Users WHERE Login = @login", conn))
            {
                cmd.Parameters.AddWithValue("@login", Log.Text.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read() && BCrypt.Net.BCrypt.Verify(Pass.Password, reader.GetString(0)))
                    {
                        var main = new MainWindow(Log.Text.Trim(), reader.GetString(1));
                        main.Show();
                        Close();
                        return;
                    }
                }
            }
            MessageBox.Show("Неверный логин или пароль"); 
        }
    }
}
