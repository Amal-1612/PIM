using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.VisualTree;
using Avalonia.Interactivity;
using Npgsql;
using T4G3_PIM.Domain;
namespace T4G3_PIM.presentation;


public partial class MainWindow : Window
{ 
    private TextBox nameBox = new TextBox { Watermark = "Name" };
    private TextBox priceBox = new TextBox { Watermark = "Price" };
    private TextBox descBox = new TextBox { Watermark = "Description" };
    private TextBox catBox = new TextBox { Watermark = "Category" };
    private TextBox DeleteProductBox = new TextBox { Watermark = "Product name" };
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
        
        //knap som gør at man kan trykke
        var saveBtn=new Button
        {
            Content="Save to database", 
            Background=Avalonia.Media.Brushes.Green, 
            Foreground=Avalonia.Media.Brushes.White
        };
        //knappen skal køre onsave.. når ma trykkeer på den
        saveBtn.Click += OnSaveToDb;
        
        stack.Children.Add(saveBtn);
        
        //her vises hele stakken i det område som er klar
        MainDisplayArea.Content = stack;
    }
    
    //metode som virker til at gemme
    public async void OnSaveToDb(object? sender, RoutedEventArgs e)
    {
        try 
        {
            // 1. Forbindelses-strengen (Login til Docker)
            string connectionString = "Host=localhost;Port=5433;Username=pim;Password=pim;Database=pim_db";

        
            using var con = new NpgsqlConnection(connectionString);
            await con.OpenAsync(); 

            // 2. SQL-kommandoen
            string sql = "INSERT INTO products (name, category_id) VALUES (@n, @c)";
        
            using var cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue("n", nameBox.Text ?? "Uden navn");
            cmd.Parameters.AddWithValue("c", 1); 
            
            await cmd.ExecuteNonQueryAsync();

            MainDisplayArea.Content = new TextBlock { Text = "✅ Succes! The product is saved in the database.", Foreground = Avalonia.Media.Brushes.Green };
        }
        catch (Exception ex)
        {
            MainDisplayArea.Content = new TextBlock { Text = "❌ Connection error: " + ex.Message, Foreground = Avalonia.Media.Brushes.Red };
        }
    }
 
    
    public void OnReadClicked(object? sender, RoutedEventArgs e){}
    public void OnUpdateClicked(object? sender, RoutedEventArgs e){}
    public void OnDeleteClicked(object? sender, RoutedEventArgs e)
    {
        var stack = new StackPanel { Spacing = 10, Margin = new Avalonia.Thickness(20) };

        stack.Children.Add(new TextBlock
        {
            Text = "Product to Delete",
            FontSize = 20,
            FontWeight = Avalonia.Media.FontWeight.Bold
        });

        stack.Children.Add(DeleteProductBox);

        var deleteButton = new Button
        {
            Content = "Delete Product",
            Background=Avalonia.Media.Brushes.Green,
            Foreground=Avalonia.Media.Brushes.White
        };

        deleteButton.Click += OnDeleteFromDb;

        stack.Children.Add(deleteButton);

        MainDisplayArea.Content = stack;
    }

    public async void OnDeleteFromDb(object? sender, RoutedEventArgs e)
    {
        try
        {
            string connectionString = "Host=localhost;Port=5433;Username=pim;Password=pim;Database=pim_db";

            using var con = new NpgsqlConnection(connectionString);
            await con.OpenAsync();

            string sql = "DELETE FROM products WHERE name = @name";

            using var cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue("name", DeleteProductBox.Text ?? "");

            int counter = await cmd.ExecuteNonQueryAsync();

            MainDisplayArea.Content = new TextBlock
            {
                Text = counter > 0
                    ? "Product deleted"
                    : "No product with that name",
                Foreground = counter > 0
                    ? Avalonia.Media.Brushes.Green
                    : Avalonia.Media.Brushes.Red
            };
        }
        catch (Exception ex)
        {
           MainDisplayArea.Content = new TextBlock { Text = "Failure in product deletion " + ex.Message, Foreground = Avalonia.Media.Brushes.Red };
        }
    }
    
    public void OnTriggerPaneClicked(object sender, RoutedEventArgs e)
    {
        Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;
    }
}
