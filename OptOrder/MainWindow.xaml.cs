using System;
using System.Collections;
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
        private List<OrderRow> _allOrder = new List<OrderRow>();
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
            OrderGrid();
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
        private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

       
        private void SerchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<ProductRow> result = _allProducts;
            string selected = CategoryBox.SelectedItem as string;
            string serch = SerchBox.Text.Trim().ToLower();
            if (selected != null && selected != "Все категории")
            {
               result = result.Where(p => p.Category == selected);             
            }
            if (!string.IsNullOrEmpty(serch))
            {
                result = result.Where(p => p.Name.ToLower().Contains(serch) || p.Article.ToLower().Contains(serch));
            }
            var finalList = result.ToList();
            ProductsGrid.ItemsSource = finalList;
            CountText.Text = "Товаров: " + finalList.Count;

        }

        public void OrderGrid()
        {
            using (var conn = Db.Open())
            using (var cmd = new SQLiteCommand("SELECT p.Id, p.OrderDate, c.Name, d.Login, p.Status, p.Total FROM Orders p LEFT JOIN Clients c ON p.ClientId = c.Id LEFT JOIN Users d ON p.UserId = d.Id", conn))
            {
                _allOrder.Clear();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        _allOrder.Add(new OrderRow
                        {
                            Id = reader.GetInt32(0),
                            OrderDate = reader.GetString(1),
                            ClientName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            UserLogin = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Status = reader.GetString(4),
                            Total = Convert.ToDecimal(reader.GetValue(5))

                        });
                    }
                    OrdersGrid.ItemsSource = _allOrder;
                }
            }
        }

        private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var order = OrdersGrid.SelectedItem;
            if (order == null) 
            {
                OrderItemsGrid.Visibility = Visibility.Collapsed;
                TexStatys.Visibility = Visibility.Collapsed;
                StatysBox.Visibility = Visibility.Collapsed;
                NewStatysBox.Visibility = Visibility.Collapsed;
                Grid.SetColumnSpan(OrdersGrid,2);
            }
            else
            {
                Grid.SetColumnSpan(OrdersGrid, 1);

                OrderItemsGrid.Visibility = Visibility.Visible;
                TexStatys.Visibility = Visibility.Visible;
                StatysBox.Visibility = Visibility.Visible;
                NewStatysBox.Visibility = Visibility.Visible;
            }

        }

        private void NewOrder_Click(object sender, RoutedEventArgs e)
        {
            var order = new NewOrderWindow();
            order.ShowDialog();            
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var exit = new LoginWindow();
            exit.Show();
            Close();

        }
       
    }
}
