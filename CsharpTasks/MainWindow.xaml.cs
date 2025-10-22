using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Xml.Linq;

namespace CsharpTasks
{
    public interface IPlantProduct
    {
        string Name { get; set; }
        bool IsRipe { get; }
        string Harvest();
        string GetVitaminInfo();
    }

    public interface IStockable
    {
        int StockQuantity { get; }
        string AddToStock(int quantity);
        string RemoveFromStock(int quantity);
    }

    public class Fruit : IPlantProduct, IStockable
    {
        public string Name { get; set; }
        public bool IsRipe { get; private set; }
        public int StockQuantity { get; private set; }
        public bool IsSweet { get; set; }
        public string SortName { get; set; }

        public Fruit(string name, string sortName, bool isSweet)
        {
            Name = name;
            SortName = sortName;
            IsSweet = isSweet;
        }

        public string Harvest()
        {
            IsRipe = true;
            return $"[Fruit]: {Name} (Variety: {SortName}) has been harvested. It is ripe!";
        }
        public string GetVitaminInfo()
        {
            return $"[Fruit]: {Name} is rich in Vitamin C and fructose.";
        }

        public string AddToStock(int quantity)
        {
            StockQuantity += quantity;
            return $"[Stock]: Added {quantity} kg of '{Name}'. In stock: {StockQuantity} kg.";
        }
        public string RemoveFromStock(int quantity)
        {
            if (StockQuantity >= quantity)
            {
                StockQuantity -= quantity;
                return $"[Stock]: Shipped {quantity} kg of '{Name}'. Remaining: {StockQuantity} kg.";
            }
            return $"[Stock]: ERROR! Not enough '{Name}' in stock. (Need: {quantity}, Have: {StockQuantity})";
        }

        public string MakeJuice()
        {
            return $"[Action]: Making fresh juice from {Name}...";
        }
        public string CheckForPits()
        {
            return $"[Action]: Checking {Name} for pits.";
        }

        public override string ToString()
        {
            return $"[Fruit] {Name} ({SortName}) - In Stock: {StockQuantity} kg. (Ripe: {IsRipe})";
        }
    }

    public class Vegetable : IPlantProduct, IStockable
    {
        public string Name { get; set; }
        public bool IsRipe { get; private set; }
        public int StockQuantity { get; private set; }
        public bool IsRootVegetable { get; set; }
        public string Color { get; set; }

        public Vegetable(string name, string color, bool isRoot)
        {
            Name = name;
            Color = color;
            IsRootVegetable = isRoot;
        }

        public string Harvest()
        {
            IsRipe = true;
            return $"[Vegetable]: {Name} (Color: {Color}) has been harvested. It is fresh!";
        }
        public string GetVitaminInfo()
        {
            return $"[Vegetable]: {Name} is rich in fiber and Vitamin A.";
        }

        public string AddToStock(int quantity)
        {
            StockQuantity += quantity;
            return $"[Stock]: Added {quantity} kg of '{Name}'. In stock: {StockQuantity} kg.";
        }
        public string RemoveFromStock(int quantity)
        {
            if (StockQuantity >= quantity)
            {
                StockQuantity -= quantity;
                return $"[Stock]: Shipped {quantity} kg of '{Name}'. Remaining: {StockQuantity} kg.";
            }
            return $"[Stock]: ERROR! Not enough '{Name}' in stock. (Need: {quantity}, Have: {StockQuantity})";
        }

        public string MakeSalad()
        {
            return $"[Action]: Slicing {Name} for a salad.";
        }
        public string CleanFromDirt()
        {
            return IsRootVegetable ? $"[Action]: {Name} is being thoroughly washed from dirt." : $"[Action]: {Name} is being rinsed.";
        }

        public override string ToString()
        {
            return $"[Vegetable] {Name} ({Color}) - In Stock: {StockQuantity} kg. (Ripe: {IsRipe})";
        }
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<IStockable> database = new ObservableCollection<IStockable>();

        public MainWindow()
        {
            InitializeComponent();
            ProductListBox.ItemsSource = database;
            ToggleInputFields();
        }

        private void RadioButton_Type_Checked(object sender, RoutedEventArgs e)
        {
            ToggleInputFields();
        }

        private void ToggleInputFields()
        {
            if (RadioFruit == null || RadioVegetable == null) return;

            if (RadioFruit.IsChecked == true)
            {
                FruitFields.Visibility = Visibility.Visible;
                VegetableFields.Visibility = Visibility.Collapsed;
            }
            else
            {
                FruitFields.Visibility = Visibility.Collapsed;
                VegetableFields.Visibility = Visibility.Visible;
            }
        }

        private void ProductListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductListBox.SelectedItem == null)
            {
                FruitActions.Visibility = Visibility.Collapsed;
                VegetableActions.Visibility = Visibility.Collapsed;
                return;
            }

            if (ProductListBox.SelectedItem is Fruit)
            {
                FruitActions.Visibility = Visibility.Visible;
                VegetableActions.Visibility = Visibility.Collapsed;
            }
            else if (ProductListBox.SelectedItem is Vegetable)
            {
                FruitActions.Visibility = Visibility.Collapsed;
                VegetableActions.Visibility = Visibility.Visible;
            }
        }

        private void RefreshListBoxItem()
        {
            ProductListBox.Items.Refresh();
        }

        private void Log(string message)
        {
            LogTextBlock.Text = message + "\n" + LogTextBlock.Text;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string name = TxtName.Text;
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Name cannot be empty.", "Validation Error");
                    return;
                }

                if (RadioFruit.IsChecked == true)
                {
                    Fruit newFruit = new Fruit(name, TxtSort.Text, CheckIsSweet.IsChecked ?? false);
                    database.Add(newFruit);
                    Log($"Created fruit: {name}");
                }
                else
                {
                    Vegetable newVeg = new Vegetable(name, TxtColor.Text, CheckIsRoot.IsChecked ?? false);
                    database.Add(newVeg);
                    Log($"Created vegetable: {name}");
                }

                TxtName.Clear();
                TxtSort.Clear();
                TxtColor.Clear();
                CheckIsSweet.IsChecked = false;
                CheckIsRoot.IsChecked = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error");
            }
        }

        private int GetQuantity()
        {
            if (int.TryParse(TxtQuantity.Text, out int quantity) && quantity > 0)
            {
                return quantity;
            }
            MessageBox.Show("Please enter a valid positive quantity.", "Error");
            return -1;
        }

        private void HarvestButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is IPlantProduct product)
            {
                Log(product.Harvest());
                RefreshListBoxItem();
            }
        }

        private void AddStockButton_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity == -1) return;

            if (ProductListBox.SelectedItem is IStockable product)
            {
                Log(product.AddToStock(quantity));
                RefreshListBoxItem();
            }
        }

        private void RemoveStockButton_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity == -1) return;

            if (ProductListBox.SelectedItem is IStockable product)
            {
                Log(product.RemoveFromStock(quantity));
                RefreshListBoxItem();
            }
        }

        private void InfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is IPlantProduct product)
            {
                Log(product.GetVitaminInfo());
            }
        }

        private void JuiceButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is Fruit fruit)
            {
                Log(fruit.MakeJuice());
            }
        }
        private void PitsButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is Fruit fruit)
            {
                Log(fruit.CheckForPits());
            }
        }

        private void SaladButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is Vegetable veg)
            {
                Log(veg.MakeSalad());
            }
        }
        private void CleanButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductListBox.SelectedItem is Vegetable veg)
            {
                Log(veg.CleanFromDirt());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OrganizationView sorterControl = new OrganizationView();
            Window newWindow = new Window
            {
                Title = "Organization sorter",
                Content = sorterControl,
                Width = 600,
                Height = 450,
                Owner = this
            };
            newWindow.Show();

        }
    }
}