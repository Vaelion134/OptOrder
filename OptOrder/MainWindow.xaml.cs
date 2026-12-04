using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Runtime.CompilerServices;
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
        private List<ProductRow> _allProducts = new List<ProductRow>();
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
            LoadCategories();
        }

        public void ProducProductsGrid()
        {
            using (var conn = Db.Open())
            using (var cmd = new SQLiteCommand("SELECT Article, p.Name, c.Name, Unit, BuyPrice, StockQty FROM Products p LEFT JOIN Categories c ON p.CategoryId = c.Id", conn))
            {
                _allProducts.Clear();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal buyPrice = Convert.ToDecimal(reader.GetValue(4));
                        decimal smallOpt = Math.Round(buyPrice * 1.25m, 2);
                        decimal bigOpt = Math.Round(smallOpt * 0.93m, 2);

                        _allProducts.Add(new ProductRow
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
                    ProductsGrid.ItemsSource = _allProducts;
                    CountText.Text = "Товаров: " + _allProducts.Count;
                }
            }
        }

        public void LoadCategories()
        {
            using(var conn = Db.Open())
            using (var cmd = new SQLiteCommand("SELECT Name FROM Categories", conn))
            {
                var list = new List<string> {"Все категории"};
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(reader.GetString(0));
                    }
                }       
                CategoryBox.ItemsSource = list;
                CategoryBox.SelectedIndex = 0;
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var exit = new LoginWindow();
            exit.Show();
            Close();

        }

        private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selected = CategoryBox.SelectedItem as string;
            if (selected == null) return;
            if (selected == "Все категории")
            {
                ProductsGrid.ItemsSource = _allProducts;
                CountText.Text = "Товаров: " + _allProducts.Count;
            }
            else
            {
                var filtered = _allProducts.Where(p => p.Category == selected).ToList();
                ProductsGrid.ItemsSource = filtered;
                CountText.Text = "Товаров: " + filtered.Count;
            }
        }
    }
}
