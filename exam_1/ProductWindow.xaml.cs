using exam_1.Data;
using exam_1.Models;
using System.Windows;

namespace exam_1
{
    public partial class ProductWindow : Window
    {
        private AppDbContext _context;
        private Product _currentProduct;
        private bool _isNewProduct;

        public ProductWindow(Product product = null)
        {
            InitializeComponent();
            _context = new AppDbContext();

            LoadComboBoxes();

            if (product == null)
            {
                _currentProduct = new Product { Unit = "шт." };
                _isNewProduct = true;
                DeleteButton.Visibility = Visibility.Collapsed;
            }
            else
            {
                _currentProduct = _context.Products.Find(product.Article);
                _isNewProduct = false;
                ArticleTextBox.IsReadOnly = true;
            }

            DataContext = _currentProduct;
            FillData();
        }

        private void LoadComboBoxes()
        {
            CategoryComboBox.ItemsSource = _context.Categories.ToList();
            ManufacturerComboBox.ItemsSource = _context.Manufacturers.ToList();
            SupplierComboBox.ItemsSource = _context.Suppliers.ToList();
        }

        private void FillData()
        {
            ArticleTextBox.Text = _currentProduct.Article;
            NameTextBox.Text = _currentProduct.Name;
            PriceTextBox.Text = _currentProduct.Price.ToString();
            DiscountTextBox.Text = _currentProduct.DiscountPercent.ToString();
            StockTextBox.Text = _currentProduct.StockQuantity.ToString();
            DescriptionTextBox.Text = _currentProduct.Description;
            PhotoTextBox.Text = _currentProduct.PhotoPath;

            if (!_isNewProduct)
            {
                CategoryComboBox.SelectedValue = _currentProduct.CategoryId;
                ManufacturerComboBox.SelectedValue = _currentProduct.ManufacturerId;
                SupplierComboBox.SelectedValue = _currentProduct.SupplierId;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentProduct.Article = ArticleTextBox.Text;
                _currentProduct.Name = NameTextBox.Text;
                _currentProduct.Price = decimal.Parse(PriceTextBox.Text);
                _currentProduct.DiscountPercent = int.Parse(DiscountTextBox.Text);
                _currentProduct.StockQuantity = int.Parse(StockTextBox.Text);
                _currentProduct.Description = DescriptionTextBox.Text;
                _currentProduct.PhotoPath = PhotoTextBox.Text;

                _currentProduct.CategoryId = (int)CategoryComboBox.SelectedValue;
                _currentProduct.ManufacturerId = (int)ManufacturerComboBox.SelectedValue;
                _currentProduct.SupplierId = (int)SupplierComboBox.SelectedValue;

                if (_isNewProduct)
                {
                    _context.Products.Add(_currentProduct);
                }

                _context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: Проверьте правильность заполнения полей.\n\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы уверены, что хотите удалить этот товар?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                _context.Products.Remove(_currentProduct);
                _context.SaveChanges();
                this.DialogResult = true;
                this.Close();
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}