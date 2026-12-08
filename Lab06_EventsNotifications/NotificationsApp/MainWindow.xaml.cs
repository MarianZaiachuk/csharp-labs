using System.Windows;
using NotificationsApp.ViewModels;

namespace NotificationsApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
