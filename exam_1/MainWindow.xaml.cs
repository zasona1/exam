using exam_1.Data;
using exam_1.Models;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace exam_1
{
    public partial class MainWindow : Window
    {
        private AppDbContext _context;
        private int _totalRecords;

        public MainWindow()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadFilterData();
            UpdateData();
        }

        private void LoadFilterData()
        {
            var manufacturers = _context.Manufacturers.ToList();
            manufacturers.Insert(0, new Manufacturer { Id = 0, Name = "Все производители" });
            FilterComboBox.ItemsSource = manufacturers;
            FilterComboBox.SelectedIndex = 0;
        }

        private void UpdateData()
        {
            if (_context == null) return;

            var query = _context.Products
                .Include(p => p.Manufacturer)
                .AsQueryable();

            _totalRecords = query.Count();

            string searchText = SearchTextBox.Text.ToLower();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(p =>
                    p.Name.ToLower().Contains(searchText) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText)));
            }

            if (FilterComboBox.SelectedItem is Manufacturer selectedManufacturer && selectedManufacturer.Id != 0)
            {
                query = query.Where(p => p.ManufacturerId == selectedManufacturer.Id);
            }

            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    query = query.OrderBy(p => p.Price);
                    break;
                case 2:
                    query = query.OrderByDescending(p => p.Price);
                    break;
            }

            var resultList = query.ToList();
            ProductsListView.ItemsSource = resultList;

            RecordsCountTextBlock.Text = $"{resultList.Count} из {_totalRecords}";
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateData();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }

        private void FilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateData();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            ProductWindow window = new ProductWindow(null);
            if (window.ShowDialog() == true)
            {
                _context = new AppDbContext();
                LoadFilterData();
                UpdateData();
            }
        }

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem is Product selectedProduct)
            {
                ProductWindow window = new ProductWindow(selectedProduct);
                if (window.ShowDialog() == true)
                {
                    _context = new AppDbContext();
                    UpdateData();
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите товар для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem is Product selectedProduct)
            {
                var result = MessageBox.Show($"Вы уверены, что хотите удалить товар {selectedProduct.Name}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _context.Products.Remove(selectedProduct);
                    _context.SaveChanges();
                    UpdateData();
                }
            }
        }
    }
}