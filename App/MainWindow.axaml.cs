using Avalonia.Controls;

namespace App;

public partial class MainWindow : Window
{
    public string WelcomeText { get; } = "Welcome to Avalonia!";

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
    }
}