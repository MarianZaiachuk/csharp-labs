using System.Windows;
using RegexApp.ViewModels;

namespace RegexApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
