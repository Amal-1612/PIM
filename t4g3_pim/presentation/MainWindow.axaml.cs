using T4G3_PIM.t4g3_pim.presentation;

namespace T4G3_PIM.presentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Npgsql;
using T4G3_PIM.Domain;
using T4G3_PIM.Data;



public partial class MainWindow : Window
{ 
    private TextBox idBox = new TextBox { Watermark = "ID" };
    private TextBox nameBox = new TextBox { Watermark = "Name" };
    private TextBox priceBox = new TextBox { Watermark = "Price" };
    private TextBox descBox = new TextBox { Watermark = "Description" };
    private TextBox catBox = new TextBox { Watermark = "Category" };
    
    // 1. Forbindelses-strengen (Login til Docker)
    private readonly string ConnectionString = "Host=localhost;Port=5433;Username=pim;Password=pim;Database=pim_db";
    
    public MainWindow()
    { 
     
        InitializeComponent();
        
    }
    // ─────────────────────── Hjælper metode til at vise fejl ───────────────────────

    private void ShowError(Exception ex)
    {
        MainDisplayArea.Content = new TextBlock
        {
            Text       = "❌ Error: " + ex.Message,
            Foreground = Brushes.Red,
            TextWrapping = Avalonia.Media.TextWrapping.Wrap
        };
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
            using var con = new NpgsqlConnection(ConnectionString);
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
    
    
    //Viser datagrid i et gitter.
    private static Border WrapInBorder(string title, DataGrid grid)
    {
        var label = new TextBlock
        {
            Text       = title,
            FontSize   = 16,
            FontWeight = FontWeight.Bold,
            Margin     = new Avalonia.Thickness(0, 0, 0, 6)
        };

        var stack = new StackPanel { Spacing = 4 };
        stack.Children.Add(label);
        stack.Children.Add(grid);

        return new Border
        {
            BorderBrush     = Brushes.Gray,
            BorderThickness = new Avalonia.Thickness(1),
            CornerRadius    = new Avalonia.CornerRadius(4),
            Padding         = new Avalonia.Thickness(10),
            Child           = stack
        };
    }
    

    // ─────────────────────── READ ───────────────────────

    public void OnReadClicked(object? sender, RoutedEventArgs e)
    {
        // Fjerner tidligere resultater
        TableArea.Content = null;

        var header = new TextBlock
        {
            Text       = "Select a table to view:",
            FontSize   = 16,
            FontWeight = FontWeight.Medium,
            Margin     = new Avalonia.Thickness(0, 0, 0, 8)
        };

        Button Btn(string label) => new Button
        {
            Content    = label,
            Background = Brushes.SteelBlue,
            Foreground = Brushes.White,
            Padding    = new Avalonia.Thickness(10, 5)
        };

        var btnProducts       = Btn("Products");
        var btnCategories     = Btn("Categories");
        var btnPrices         = Btn("Prices");
        var btnSpecifications = Btn("Specifications");
        var btnSuppliers      = Btn("Suppliers");

        btnProducts      .Click += (_, _) => ShowTable("products");
        btnCategories    .Click += (_, _) => ShowTable("categories");
        btnPrices        .Click += (_, _) => ShowTable("prices");
        btnSpecifications.Click += (_, _) => ShowTable("specifications");
        btnSuppliers     .Click += (_, _) => ShowTable("suppliers");
        
        //Added new search button:

        var btnReadView = new Button
        {
            Content = "Search for product",
            Background = Brushes.SteelBlue,
            Foreground = Brushes.White,
            Padding = new Avalonia.Thickness(10, 5)
        };

        btnReadView.Click += (_, _) =>
        {
            TableArea.Content = new READProductsView(); //Den her linje bruger READProductsView
        };

        var btnRow = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing     = 10
        };
        btnRow.Children.Add(btnProducts);
        btnRow.Children.Add(btnCategories);
        btnRow.Children.Add(btnPrices);
        btnRow.Children.Add(btnSpecifications);
        btnRow.Children.Add(btnSuppliers);
        
        //Tilføj "search" knap:
        btnRow.Children.Add(btnReadView);

        var stack = new StackPanel { Spacing = 10 };
        stack.Children.Add(header);
        stack.Children.Add(btnRow);

        //Giver plads til tabellen
        var resultArea = new ContentControl { Name = "ResultArea" };
        stack.Children.Add(resultArea);

        //Gemmer resultArea ss ShowTable kan update den
        _resultArea = resultArea;

        MainDisplayArea.Content = stack;
    }

    
    private ContentControl? _resultArea;

    private void ShowTable(string tableName)
    {
        try
        {
            using var con = new NpgsqlConnection(ConnectionString);
            con.Open();

            using var cmd    = new NpgsqlCommand($"SELECT * FROM {tableName}", con);
            using var reader = cmd.ExecuteReader();

            //Bygger række liste ud fra kolonnerne
            var columnNames = new List<string>();
            for (int i = 0; i < reader.FieldCount; i++)
                columnNames.Add(reader.GetName(i));

            var rows = new List<Dictionary<string, object?>>();
            while (reader.Read())
            {
                var row = new Dictionary<string, object?>();
                foreach (var col in columnNames)
                    row[col] = reader.IsDBNull(reader.GetOrdinal(col))
                               ? null
                               : reader.GetValue(reader.GetOrdinal(col));
                rows.Add(row);
            }

            // Byg DataGrid kolonner så tabellerne fremvises. 
            var grid = new Avalonia.Controls.DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly          = true,
                ItemsSource         = rows,
                MaxHeight           = 450,
                HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto
            };

            foreach (var col in columnNames)
            {
                grid.Columns.Add(new Avalonia.Controls.DataGridTextColumn 
                {
                    Header  = col,
                    Binding = new Avalonia.Data.Binding($"[{col}]"),
                    Width   = DataGridLength.Auto
                });
            }

            var rowCount = new TextBlock
            {
                Text   = $"{rows.Count} row(s) returned",
                Margin = new Avalonia.Thickness(0, 6, 0, 0),
                Foreground = Brushes.Gray
            };

            var panel = new StackPanel { Spacing = 4 };
            panel.Children.Add(WrapInBorder(tableName.ToUpper(), grid));
            panel.Children.Add(rowCount);

            if (_resultArea != null)
                _resultArea.Content = panel;
            else
                TableArea.Content = panel;
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
    }
    
    public void OnDeleteClicked(object? sender, RoutedEventArgs e)
    {
        TextBox DeleteProductBox = new TextBox { Watermark = "Product name" };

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

        deleteButton.Click += async (_, _) =>
        {
            await OnDeleteFromDb(DeleteProductBox.Text);
        };

        stack.Children.Add(deleteButton);

        MainDisplayArea.Content = stack;
    }

    public async Task OnDeleteFromDb(string? name)
    {
        try
        {
            string connectionString = "Host=localhost;Port=5433;Username=pim;Password=pim;Database=pim_db";

            using var con = new NpgsqlConnection(connectionString);
            await con.OpenAsync();

            string sql = "DELETE FROM products WHERE name = @name";

            using var cmd = new NpgsqlCommand(sql, con);
            cmd.Parameters.AddWithValue("name", name ?? "");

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
    
    public void OnTriggerPaneClicked(object? sender, RoutedEventArgs e)
    {
        Sidebar.IsPaneOpen = !Sidebar.IsPaneOpen;
    }
}
