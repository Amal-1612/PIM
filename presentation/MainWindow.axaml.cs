using Avalonia.Controls;
using Avalonia.Interactivity;
namespace t4g3_pim;

public partial class MainWindow : Window
{ 
    private TextBox nameBox = new TextBox { Watermark = "Name" };
    private TextBox priceBox = new TextBox { Watermark = "Price" };
    private TextBox descBox = new TextBox { Watermark = "Description" };
    private TextBox catBox = new TextBox { Watermark = "Category" };
    public MainWindow()
    {
        InitializeComponent();
        
    }

    public void OnCreateClicked(object? sender, RoutedEventArgs e)
    {
        var stack = new StackPanel { Spacing = 10, Margin = new Avalonia.Thickness(20) };
        
        stack.Children.Add(new TextBlock{Text="Add New Product", FontSize=20, FontWeight=Avalonia.Media.FontWeight.Bold});
        stack.Children.Add(nameBox);
        stack.Children.Add(priceBox);
        stack.Children.Add(descBox);
        stack.Children.Add(catBox);
        
        var saveBtn=new Button{Content="Save to database", Background=Avalonia.Media.Brushes.Green, Foreground=Avalonia.Media.Brushes.White};
        saveBtn.Click += OnSaveToBd;
        
        stack.Children.Add(saveBtn);

        MainDisplayArea.Content = stack;
    }
    
    public void OnReadClicked(object? sender, RoutedEventArgs e){}
    public void OnUpdateClicked(object? sender, RoutedEventArgs e){}
    public void OnDeleteClicked(object? sender, RoutedEventArgs e){}
    
    public void OnTriggerPaneClicked(object sender, RoutedEventArgs e)
    {
        Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;
    }
}