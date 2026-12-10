using QuickLauncher.Data;
using QuickLauncher.Services;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuickLauncher.Models;

namespace QuickLauncher
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
        private readonly LauncherService _launcher = new();
        private readonly LauncherDataService _data = new();
        private int? _editingItemId;
        public MainWindow()
        {
            InitializeComponent();

            //using var db = new LauncherDbContext();

            //int count = db.LauncherItems.Count();

            //MessageBox.Show($"Saved shortcuts: {count}");
            Loaded += MainWindow_Loaded;

        }
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadShortcutsAsync();
        }

        private async Task LoadShortcutsAsync()
        {
            var items = await _data.GetAllAsync();

            ShortcutPanel.Children.Clear();

            foreach (var item in items)
            {
                var row = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(5)
                };

                var launchButton = new Button
                {
                    Content = item.Name,
                    Width = 140,
                    Height = 40,
                    Tag = item
                };

                launchButton.Click += Shortcut_Click;

                var editButton = new Button
                {
                    Content = "Edit",
                    Width = 60,
                    Margin = new Thickness(5, 0, 0, 0),
                    Tag = item
                };

                editButton.Click += EditShortcut_Click;

                var deleteButton = new Button
                {
                    Content = "Delete",
                    Width = 60,
                    Margin = new Thickness(5, 0, 0, 0),
                    Tag = item
                };

                deleteButton.Click += DeleteShortcut_Click;

                row.Children.Add(launchButton);
                row.Children.Add(editButton);
                row.Children.Add(deleteButton);

                ShortcutPanel.Children.Add(row);
            }
        }
        private void Shortcut_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button)
                return;

            if (button.Tag is not LauncherItem item)
                return;

            try
            {
                _launcher.Launch(item.Target);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Launch failed");
            }
        }

        private async void AddShortcut_Click(object sender, RoutedEventArgs e)
        {
            string name = NameInput.Text.Trim();
            string target = TargetInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(target))
            {
                MessageBox.Show("Enter a name and a target.");
                return;
            }

            var type = TypeInput.SelectedIndex == 0
                ? LauncherType.Website
                : LauncherType.Application;

            try
            {
                await _data.AddAsync(name, target, type);

                NameInput.Clear();
                TargetInput.Clear();

                await LoadShortcutsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Save failed");
            }
        }

        private void EditShortcut_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not LauncherItem item)
                return;

            _editingItemId = item.Id;

            NameInput.Text = item.Name;
            TargetInput.Text = item.Target;
            TypeInput.SelectedIndex = item.Type == LauncherType.Website ? 0 : 1;
        }

        private async void DeleteShortcut_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not LauncherItem item)
                return;

            var result = MessageBox.Show(
                $"Delete '{item.Name}'?",
                "Confirm deletion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                bool deleted = await _data.DeleteAsync(item.Id);

                if (!deleted)
                {
                    MessageBox.Show("Shortcut not found.");
                    return;
                }

                await LoadShortcutsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Delete failed");
            }
        }

        private async void SaveChanges_Click(object sender, RoutedEventArgs e)
        {
            if (_editingItemId == null)
            {
                MessageBox.Show("Select a shortcut to edit first.");
                return;
            }

            string name = NameInput.Text.Trim();
            string target = TargetInput.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(target))
            {
                MessageBox.Show("Name and target cannot be empty.");
                return;
            }

            var type = TypeInput.SelectedIndex == 0
                ? LauncherType.Website
                : LauncherType.Application;

            try
            {
                bool updated = await _data.UpdateAsync(_editingItemId.Value, name, target, type);

                if (!updated)
                {
                    MessageBox.Show("Shortcut not found.");
                    return;
                }

                _editingItemId = null;

                NameInput.Clear();
                TargetInput.Clear();
                TypeInput.SelectedIndex = 0;

                await LoadShortcutsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Update failed");
            }
        }


        //private async void TestDatabase_Click(object sender, RoutedEventArgs e)
        //{
        //    try
        //    {
        //        var service = new LauncherDataService();

        //        // CREATE
        //        var item = await service.AddAsync(
        //            "GitHub",
        //            "https://github.com",
        //            LauncherType.Website);

        //        // READ
        //        var saved = await service.GetByIdAsync(item.Id);

        //        // UPDATE
        //        bool updated = await service.UpdateAsync(
        //            item.Id,
        //            "GitHub Updated",
        //            "https://github.com",
        //            LauncherType.Website);

        //        // READ ALL
        //        var allItems = await service.GetAllAsync();

        //        // DELETE
        //        bool deleted = await service.DeleteAsync(item.Id);

        //        MessageBox.Show(
        //            $"Created ID: {item.Id}\n" +
        //            $"Found: {saved?.Name}\n" +
        //            $"Updated: {updated}\n" +
        //            $"Total before deletion: {allItems.Count}\n" +
        //            $"Deleted: {deleted}");
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Database error");
        //    }
        //}
    }
}