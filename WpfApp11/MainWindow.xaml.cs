using System.Collections.ObjectModel;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Phone> phones = new();
        private Phone? tempPhone;

        public MainWindow()
        {
            InitializeComponent();

            phones.Add(new Phone { Model = "iPhone 10", Manufacturer = "Apple", Price = 58000 });
            phones.Add(new Phone { Model = "Redmi Note 10S", Manufacturer = "Xiaomi", Price = 28000 });
            phones.Add(new Phone { Model = "iPhone 12 Pro Max Super Idol", Manufacturer = "Apple", Price = 158000 });
            phones.Add(new Phone { Model = "3310", Manufacturer = "Nokia", Price = 800 });

            PhonesListBox.ItemsSource = phones;
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(PriceTextBox.Text, out var price))
            {
                MessageBox.Show("Цена должна быть числом.");
                return;
            }

            phones.Add(new Phone
            {
                Model = ModelTextBox.Text.Trim(),
                Manufacturer = ManufacturerTextBox.Text.Trim(),
                Price = price
            });

            ClearInputs();
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selected = PhonesListBox.SelectedItem as Phone;
            if (selected == null) return;

            phones.Remove(selected);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            tempPhone = PhonesListBox.SelectedItem as Phone;
            if (tempPhone == null) return;

            ModelTextBox.Text = tempPhone.Model;
            ManufacturerTextBox.Text = tempPhone.Manufacturer;
            PriceTextBox.Text = tempPhone.Price.ToString();

            AddButtonView.IsEnabled = false;
            EditButtonView.IsEnabled = false;
            DeleteButtonView.IsEnabled = false;
            PhonesListBox.IsEnabled = false;

            CancelButton.Visibility = Visibility.Visible;
            SaveButton.Visibility = Visibility.Visible;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            EndEditing();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (tempPhone == null) return;

            if (!int.TryParse(PriceTextBox.Text, out var price))
            {
                MessageBox.Show("Цена должна быть числом.");
                return;
            }

            tempPhone.Model = ModelTextBox.Text.Trim();
            tempPhone.Manufacturer = ManufacturerTextBox.Text.Trim();
            tempPhone.Price = price;

            PhonesListBox.Items.Refresh();

            EndEditing();
        }

        private void EndEditing()
        {
            tempPhone = null;

            ClearInputs();

            AddButtonView.IsEnabled = true;
            EditButtonView.IsEnabled = true;
            DeleteButtonView.IsEnabled = true;
            PhonesListBox.IsEnabled = true;

            CancelButton.Visibility = Visibility.Collapsed;
            SaveButton.Visibility = Visibility.Collapsed;
        }

        private void ClearInputs()
        {
            ModelTextBox.Text = string.Empty;
            ManufacturerTextBox.Text = string.Empty;
            PriceTextBox.Text = string.Empty;
        }
    }
}
