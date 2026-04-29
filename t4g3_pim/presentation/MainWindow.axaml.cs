using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using T4G3_PIM.Domain;
namespace t4g3_pim;

public partial class MainWindow : Window
{
    private TextBox idBox = new TextBox { Watermark = "ID" };
    private TextBox nameBox = new TextBox { Watermark = "Name" };
    private TextBox priceBox = new TextBox { Watermark = "Price" };
    private TextBox descBox = new TextBox { Watermark = "Description" };
    private TextBox catBox = new TextBox { Watermark = "Category" };

    public MainWindow()
    {
        InitializeComponent();
    }
    
    public void OnCreateClicked(object? sender, RoutedEventArgs e){}
    public void OnReadClicked(object? sender, RoutedEventArgs e){}

    public void OnUpdateClicked(object? sender, RoutedEventArgs e)
    {
        var stack = new StackPanel { Spacing = 10, Margin = new Avalonia.Thickness(20) };
        
        stack.Children.Add(new TextBlock{Text="Update Product", FontSize=20, FontWeight=Avalonia.Media.FontWeight.Bold});
        
        stack.Children.Add(idBox);
        stack.Children.Add(new TextBlock { Text = "Product name:" });
        stack.Children.Add(nameBox);
        stack.Children.Add(new TextBlock { Text = "Category:" });
        stack.Children.Add(catBox);
        
        var getProductBtn=new Button{Content="Retrieve from database", Background=Avalonia.Media.Brushes.Green, Foreground=Avalonia.Media.Brushes.White};
        stack.Children.Add(getProductBtn);
        
        var saveProductBtn = new Button {Content="Save to database", Background =  Avalonia.Media.Brushes.Blue, Foreground = Avalonia.Media.Brushes.White};
        stack.Children.Add(saveProductBtn);
        
        getProductBtn.Click += (sender, args) =>
        {
            var product = Product.RetriveProductFromDb(idBox.Text);
            if (product is not null)
            {
                nameBox.Text = product.Name;
                catBox.Text = product.Category?.Name ?? "No Category";
            }
        };

        saveProductBtn.Click += (sender, args) =>
        {
            try
            {
                var updatedProduct = new Product
                {
                    ID = int.Parse(idBox.Text),
                    Name = nameBox.Text,
                    Category = new Category
                    {
                        ID = 1,
                        Name = catBox.Text
                    }
                };
                Product.SaveProductToDb(updatedProduct);

                saveProductBtn.Content = "Saved successfully";
                saveProductBtn.Background = Avalonia.Media.Brushes.DarkBlue;
            }
            catch (Exception ex)
            {
                saveProductBtn.Content = "Error!";
                saveProductBtn.Background = Avalonia.Media.Brushes.Red;
                Console.WriteLine($"Error: {ex.Message}");
            }
        };
        MainDisplayArea.Content = stack;
    }
    
    public void OnDeleteClicked(object? sender, RoutedEventArgs e){}
    
    public void OnTriggerPaneClicked(object sender, RoutedEventArgs e)
    {
        Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;
    }
}