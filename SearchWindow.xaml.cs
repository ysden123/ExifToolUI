using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace ExifToolUI
{
    /// <summary>
    /// Interaction logic for SearchWindow.xaml
    /// </summary>
    public partial class SearchWindow : Window
    {
        private readonly ObservableCollection<KeyValuePair<string, string>> _results = [];
        private readonly ItemCollection _itemCollection;

        public SearchWindow(ItemCollection itemCollection)
        {
            InitializeComponent();
            _itemCollection = itemCollection;
            ResultsGrid.ItemsSource = _results;
        }

        private void FindButton_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchTextBox.Text.Trim();

            _results.Clear();

            foreach (var item in _itemCollection)
            {
                if (item is KeyValuePair<string, string> tag)
                {
                    if (tag.Key.Contains(query, StringComparison.OrdinalIgnoreCase))
                    {
                        _results.Add(tag);
                    }
                }
            }
        }

        private void MetadataDataGridRow_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is DataGridRow row && row.Item is KeyValuePair<string, string> tag)
            {
                Clipboard.SetText($"{tag.Key}: {tag.Value}");
                MessageBox.Show($"Copied to clipboard:\n{tag.Key}: {tag.Value}", "Copied", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
