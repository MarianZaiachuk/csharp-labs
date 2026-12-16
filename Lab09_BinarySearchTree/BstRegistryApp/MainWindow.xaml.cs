using System.Windows;
using BstRegistryApp.ViewModels;

namespace BstRegistryApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
