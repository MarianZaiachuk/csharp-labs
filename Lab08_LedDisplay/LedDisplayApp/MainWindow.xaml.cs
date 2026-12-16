using System.Windows;
using LedDisplayApp.ViewModels;

namespace LedDisplayApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
