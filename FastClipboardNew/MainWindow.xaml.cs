using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FastClipboardNew.Models;
using FastClipboardNew.ViewModels;
using FastClipboardNew.Views;

namespace FastClipboardNew;

public partial class MainWindow : Window
{
    private MainViewModel _vm = null!;
    private SettingsPanel? _settingsPanel;

    public MainWindow()
    {
        InitializeComponent();
    }

    public void Initialize(MainViewModel viewModel)
    {
        _vm = viewModel;
        DataContext = _vm;

        _vm.Settings.PropertyChanged += OnSettingsChanged;
        _vm.PropertyChanged += OnVmPropertyChanged;
    }

    private void OnVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MainViewModel.IsSettingsOpen))
        {
            if (_vm.IsSettingsOpen)
                ShowSettingsPanel();
            else
                HideSettingsPanel();
        }
    }

    private void OnSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AppSettings.FontColor))
        {
            // Re-bind or refresh font color
            InvalidateVisual();
        }
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            MaximizeOrRestore();
        }
        else
        {
            DragMove();
        }
    }

    private void MaximizeOrRestore()
    {
        if (WindowState == WindowState.Maximized)
            WindowState = WindowState.Normal;
        else
            WindowState = WindowState.Maximized;
    }

    private void GearButton_Click(object sender, RoutedEventArgs e)
    {
        _vm.IsSettingsOpen = !_vm.IsSettingsOpen;
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void BlockTextBox_LostFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox tb && tb.DataContext is ClipBlock block)
        {
            _vm.EndEditCommand.Execute(block);
        }
    }

    private void BlockTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && sender is TextBox tb && tb.DataContext is ClipBlock block)
        {
            _vm.CancelEditCommand.Execute(block);
            e.Handled = true;
        }
    }

    private void Overlay_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _vm.IsSettingsOpen = false;
    }

    private void ShowSettingsPanel()
    {
        SettingsOverlay.Visibility = Visibility.Visible;

        if (_settingsPanel == null)
        {
            var svm = _vm.CreateSettingsViewModel();
            _settingsPanel = new SettingsPanel
            {
                DataContext = svm
            };
            _settingsPanel.CloseRequested += () => _vm.IsSettingsOpen = false;

            var border = new Border
            {
                Background = FindResource("SurfaceBrush") as System.Windows.Media.Brush,
                CornerRadius = new CornerRadius(0, 8, 8, 0),
                Child = _settingsPanel
            };

            Grid.SetColumn(border, 1);
            SettingsOverlay.Children.Add(border);
        }

        _settingsPanel!.Visibility = Visibility.Visible;
    }

    private void HideSettingsPanel()
    {
        SettingsOverlay.Visibility = Visibility.Collapsed;
    }
}
