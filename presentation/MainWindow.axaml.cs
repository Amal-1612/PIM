using Avalonia.Controls;
using Avalonia.Interactivity;
namespace t4g3_pim;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    public void OnCreateClicked(object? sender, RoutedEventArgs e){}
    public void OnReadClicked(object? sender, RoutedEventArgs e){}
    public void OnUpdateClicked(object? sender, RoutedEventArgs e){}
    public void OnDeleteClicked(object? sender, RoutedEventArgs e){}
    
    public void OnTriggerPaneClicked(object sender, RoutedEventArgs e)
    {
        Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;
    }
}