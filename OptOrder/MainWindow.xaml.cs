using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace OptOrder
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
        public MainWindow(string login, string role)
        {
            InitializeComponent();
            UserText.Text = login + " (" + role + ")";
            if(role != "Admin")
            {
                ClientsTab.Visibility = Visibility.Collapsed;
                UsersTab.Visibility = Visibility.Collapsed;
            }
            ProducProductsGrid();
        }

        public void ProducProductsGrid()
        {
            using (var conn = Db.Open())
            using (var cmd = new SQLiteCommand("SELECT Article, p.Name, c.Name, Unit, BuyPrice, StockQty FROM Products p LEFT JOIN Categories c ON p.CategoryId = c.Id", conn))
            {
                var list = new List<ProductRow>();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal buyPrice = Convert.ToDecimal(reader.GetValue(4));
                        decimal smallOpt = Math.Round(buyPrice * 1.25m, 2);
                        decimal bigOpt = Math.Round(smallOpt * 0.93m, 2);

                        list.Add(new ProductRow
                        {
                            Article = reader.GetString(0),
                            Name = reader.GetString(1),
                            Category = reader.GetString(2),
                            Unit = reader.GetString(3),
                            SmallOptPrice = smallOpt,
                            BigOptPrice = bigOpt,
                            StockQty = reader.GetInt32(5)

                        });
                    }
                    ProductsGrid.ItemsSource = list;
                    CountText.Text = "Товаров: " + list.Count;
                }
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var exit = new LoginWindow();
            exit.Show();
            Close();

        }

        
    }
}
