using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using System;

namespace AvaloniaGUI;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}
public partial class MainWindow : Window
{
    private  TextBlock _selectedFileText;
    private Button _evaluateButton;

    public void MainWindowMethod()
    {
        MainWindowMethod(_selectedFileText);
    }

    public void MainWindowMethod(TextBlock _selectedFileText1)
    {
        InitializeComponent();
        _selectedFileText = this.FindControl<TextBlock>("SelectedFileText")
            ?? throw new InvalidOperationException("SelectedFileText was not found.");
        _evaluateButton = this.FindControl<Button>("EvaluateButton")
            ?? throw new InvalidOperationException("EvaluateButton was not found.");

        var browseButton = this.FindControl<Button>("BrowseButton")
            ?? throw new InvalidOperationException("BrowseButton was not found.");
        browseButton.Click += BrowseDwg;
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private async void BrowseDwg(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var dwgType = new FilePickerFileType("Civil 3D Drawings")
        {
            Patterns = new[] { "*.dwg" }
        };

        var options = new FilePickerOpenOptions
        {
            Title = "Select Civil 3D Drawing",
            AllowMultiple = false,
            FileTypeFilter = new[] { dwgType }
        };

        var files = await StorageProvider.OpenFilePickerAsync(options);
        if (files.Count == 0)
        {
            return;
        }

        var selectedFile = files[0];
        if (!selectedFile.Name.EndsWith(".dwg", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _selectedFileText.Text = selectedFile.Name;
        _evaluateButton.IsEnabled = true;
    }
}
