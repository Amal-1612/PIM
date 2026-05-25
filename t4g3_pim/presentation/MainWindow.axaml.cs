using System.Linq;
using Avalonia.Layout;
using T4G3_PIM.t4g3_pim.presentation;

namespace T4G3_PIM.presentation;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Npgsql;
using System.Linq;
using Avalonia.Data;
using T4G3_PIM.Domain;
using T4G3_PIM.Data;



public partial class MainWindow : Window
{
    private StackPanel? _cachedUpdateStack = null;
    
    private TextBox idBox = new TextBox { Watermark = "ID" };
    private TextBox nameBox = new TextBox { Watermark = "Name" };
    private TextBox priceBox = new TextBox { Watermark = "Price" };
    private TextBox descBox = new TextBox { Watermark = "Description" };
    private ComboBox categoryBox = new ComboBox ();
    private ComboBox statusBox = new ComboBox //status
    {
        ItemsSource = new List<string>
        {
            "Active",
            "Discontinued"
        }
    };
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
        PrepareGlobalTextBoxes();
        
        //Fix for crash
        (nameBox.Parent as Panel)?.Children.Remove(nameBox);
        (priceBox.Parent as Panel)?.Children.Remove(priceBox);
        (descBox.Parent as Panel)?.Children.Remove(descBox);
        (categoryBox.Parent as Panel)?.Children.Remove(categoryBox); 
        (statusBox.Parent as Panel)?.Children.Remove(statusBox);
        var stack = new StackPanel { Spacing = 10, Margin = new Avalonia.Thickness(20) };
        
        stack.Children.Add(new TextBlock{Text="Add New Product", FontSize=20, FontWeight=Avalonia.Media.FontWeight.Bold});
        stack.Children.Add(nameBox);
        stack.Children.Add(priceBox);
        stack.Children.Add(descBox);
        stack.Children.Add(categoryBox);
        stack.Children.Add(statusBox); //status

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
        
        var reader = new DataReader();
        var categories = reader.GetCategories();

        categoryBox.ItemsSource = categories;
    }
    
    //metode som virker til at gemme
    public async void OnSaveToDb(object? sender, RoutedEventArgs e)
    { 
        //Checks if the attributes are filled out
        if (string.IsNullOrWhiteSpace(nameBox.Text) ||
            string.IsNullOrWhiteSpace(priceBox.Text) ||
            categoryBox.SelectedItem == null)
        {
            MainDisplayArea.Content = new TextBlock
            {
                Text = "All Boxes should be filled out", Foreground = Brushes.Orange, FontWeight = FontWeight.Bold
            };
            return; 
        }
    
        if (!decimal.TryParse(priceBox.Text, out decimal enteredPrice))
        {
            MainDisplayArea.Content = new TextBlock { Text = "Please enter a valid number for price", Foreground = Brushes.Orange };
            return;
        }

        try 
        {
            using var con = new NpgsqlConnection(ConnectionString);
            await con.OpenAsync(); 

            // 2. SQL-kommandoen
            string productSql = "INSERT INTO products (name, category_id) VALUES (@n, @c) RETURNING id;";
    
            int newProductId;
            using (var cmd = new NpgsqlCommand(productSql, con))
            {
                cmd.Parameters.AddWithValue("n", nameBox.Text ?? "Uden navn");
            
                var selected = categoryBox.SelectedItem as Category;
                if (selected == null)
                {
                    MainDisplayArea.Content = new TextBlock { Text = "Please select a category", Foreground = Brushes.Orange };
                    return;
                }
                cmd.Parameters.AddWithValue("c", selected.ID);
            
                newProductId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
        
            string priceSql = "INSERT INTO prices (product_id, value) VALUES (@prodId, @val);";
            using (var priceCmd = new NpgsqlCommand(priceSql, con))
            {
                priceCmd.Parameters.AddWithValue("prodId", newProductId);
                priceCmd.Parameters.AddWithValue("val", enteredPrice);
                await priceCmd.ExecuteNonQueryAsync();
            }

            MainDisplayArea.Content = new TextBlock { Text = "✅ Succes! The product and price are saved in the database.", Foreground = Avalonia.Media.Brushes.Green };
        }
        catch (Exception ex)
        {
            MainDisplayArea.Content = new TextBlock { Text = "❌ Connection error: " + ex.Message, Foreground = Avalonia.Media.Brushes.Red };
        }
    }

    private void PrepareGlobalTextBoxes()
    {
        var globals = new List<Control>
        {
            idBox, nameBox, priceBox, categoryBox, descBox, statusBox
        };

        foreach (var control in globals)
        {
            if (control.Parent is Panel oldPanel)
            {
                oldPanel.Children.Remove(control);
            }
        }
    }

    public void OnUpdateClicked(object? sender, RoutedEventArgs e)
    {

        (idBox.Parent as Panel)?.Children.Remove(idBox);

        var stack = new StackPanel { Spacing = 10, Margin = new Avalonia.Thickness(20) };
        stack.Children.Add(new TextBlock
            { Text = "Update Product", FontSize = 20, FontWeight = Avalonia.Media.FontWeight.Bold });

        stack.Children.Add(new TextBlock { Text = "Enter product id to retrieve data:" });
        stack.Children.Add(idBox);

        var nameBoxLocal = new TextBox { Watermark = "Name" };
        var priceBoxLocal = new TextBox { Watermark = "Price" };
        var categoryBoxLocal = new ComboBox
            { HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };
        var supplierDropLocal = new ComboBox
            { HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };

        var statusBoxLocal = new ComboBox
        {
            HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Stretch,
            ItemsSource = new List<string>
            {
                "Active", "Discontinued"
            }
        };

        stack.Children.Add(new TextBlock { Text = "Product name:" });
        stack.Children.Add(nameBoxLocal);

        stack.Children.Add(new TextBlock { Text = "Price:" });
        stack.Children.Add(priceBoxLocal);

        stack.Children.Add(new TextBlock { Text = "Category:" });
        stack.Children.Add(categoryBoxLocal);

        stack.Children.Add(new TextBlock { Text = "Supplier:" });
        stack.Children.Add(supplierDropLocal);
        
        stack.Children.Add(new TextBlock { Text = "Status:" });
        stack.Children.Add(statusBoxLocal);

        stack.Children.Add(new TextBlock { Text = "Specifications:", FontWeight = Avalonia.Media.FontWeight.SemiBold });
        StackPanel specsContainer = new StackPanel { Spacing = 5 };
        stack.Children.Add(specsContainer);
        List<Specifications> loadedSpecs = new();

        var getProductBtn = new Button
        {
            Content = "Retrieve from database", Background = Avalonia.Media.Brushes.Green,
            Foreground = Avalonia.Media.Brushes.White
        };
        stack.Children.Add(getProductBtn);

        var saveProductBtn = new Button
        {
            Content = "Save to database", Background = Avalonia.Media.Brushes.Blue,
            Foreground = Avalonia.Media.Brushes.White
        };
        stack.Children.Add(saveProductBtn);

        var historyContainer = new StackPanel { Spacing = 5, Margin = new Avalonia.Thickness(0, 20, 0, 0) };
        stack.Children.Add(historyContainer);

        DataReader initialReader = new DataReader();
        var allCategories = initialReader.GetCategories();
        categoryBoxLocal.ItemsSource = allCategories;

        getProductBtn.Click += (s, args) =>
        {
            if (!int.TryParse(idBox.Text, out int pid)) return;

            DataReader reader = new();
            var product = reader.GetProduct(pid);

            if (product is not null)
            {
                nameBoxLocal.Text = product.Name;
                priceBoxLocal.Text = product.Price.ToString();

                if (product.Category != null && allCategories != null)
                {
                    var matchingCategory = allCategories.FirstOrDefault(c => c.ID == product.Category.ID);
                    categoryBoxLocal.SelectedItem = matchingCategory;
                }

                if (!string.IsNullOrEmpty(product.Status))
                {
                    var items = statusBoxLocal.ItemsSource as List<string>;
                    var matchingStatus = items?.FirstOrDefault(st => st.Equals(product.Status, StringComparison.OrdinalIgnoreCase));
                    statusBoxLocal.SelectedItem = matchingStatus;
                }
                else
                {
                    statusBoxLocal.SelectedIndex = -1;
                }

                loadedSpecs = reader.GetSpecificationsFromProduct(product.ID);
                specsContainer.Children.Clear();
                foreach (var spec in loadedSpecs)
                {
                    var specRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
                    specRow.Children.Add(new TextBlock { Text = spec.Key + ":", Width = 100 });
                    var valBox = new TextBox { Text = spec.Value, Width = 200, Tag = spec.ID };
                    specRow.Children.Add(valBox);
                    specsContainer.Children.Add(specRow);
                }

                var suppliers = reader.GetSuppliers();
                supplierDropLocal.ItemsSource = suppliers;
                if (product.Suppliers != null)
                {
                    supplierDropLocal.SelectedItem = suppliers.FirstOrDefault(sup => sup.ID == product.Suppliers.ID);
                }

                var history = reader.GetProductHistory(pid);
                var HistoryGrid = new DataGrid
                    { ItemsSource = history, Height = 200, IsReadOnly = true, AutoGenerateColumns = true };

                historyContainer.Children.Clear();
                historyContainer.Children.Add(new TextBlock { Text = "Recent changes:", FontWeight = FontWeight.Bold });
                historyContainer.Children.Add(HistoryGrid);
            }
        };

        saveProductBtn.Click += async (s, args) =>
        {
            try
            {
                if (!decimal.TryParse(priceBoxLocal.Text, out decimal updatedPrice))
                {
                    saveProductBtn.Content = "Invalid Price";
                    saveProductBtn.Background = Avalonia.Media.Brushes.Red;
                    return;
                }

                var updatedProduct = new Product
                {
                    ID = int.Parse(idBox.Text),
                    Name = nameBoxLocal.Text,
                    Price = updatedPrice,
                    Category = categoryBoxLocal.SelectedItem as Category,
                    Suppliers = supplierDropLocal.SelectedItem as Suppliers,
                    Status = statusBoxLocal.SelectedItem as string ?? "Active" 
                };

            
                Product.SaveProductToDb(updatedProduct);
                using (var conn = new NpgsqlConnection(ConnectionString))
                {
                    await conn.OpenAsync();


                    string oldStatusSql = "SELECT status FROM products WHERE id = @pid;";
                    string oldStatus = "Unkown";
                    using (var getCmd = new NpgsqlCommand(oldStatusSql, conn))
                    {
                        getCmd.Parameters.AddWithValue("pid", updatedProduct.ID);
                        var dbResult = await getCmd.ExecuteScalarAsync();
                        if (dbResult != null && dbResult != DBNull.Value)
                        {
                            string rawStatus = dbResult.ToString()!;
                            if (!string.IsNullOrEmpty(rawStatus))
                            {
                                oldStatus = char.ToUpper(rawStatus[0]) + rawStatus.Substring(1);
                            }
                        }
                    }

                    string updateStatusSql = "UPDATE products SET status = @status WHERE id = @pid";
                    using (var statusCmd = new NpgsqlCommand(updateStatusSql, conn))
                    {
                        statusCmd.Parameters.AddWithValue("status", updatedProduct.Status.ToLower());
                        statusCmd.Parameters.AddWithValue("pid", updatedProduct.ID);
                        await statusCmd.ExecuteNonQueryAsync();
                    }

                    if (!string.Equals(oldStatus, updatedProduct.Status, StringComparison.OrdinalIgnoreCase))
                    {
                        string logStatus =
                            @"INSERT INTO product_change (product_id, change, old_value, new_text) VALUES (@pid, 'Status', @oldStatus, @newStatus);";
                        using (var logCmd = new NpgsqlCommand(logStatus, conn))
                        {
                            logCmd.Parameters.AddWithValue("pid", updatedProduct.ID);
                            logCmd.Parameters.AddWithValue("oldStatus", oldStatus);
                            logCmd.Parameters.AddWithValue("newStatus", updatedProduct.Status);
                            await logCmd.ExecuteNonQueryAsync();
                        }
                    }


                    string checkSql = "SELECT COUNT(1) FROM prices WHERE product_id = @pid";
                    using var checkCmd = new NpgsqlCommand(checkSql, conn);
                    checkCmd.Parameters.AddWithValue("pid", updatedProduct.ID);
                    long exists = (long)await checkCmd.ExecuteScalarAsync();

                    string writePriceSql = exists > 0
                        ? "UPDATE prices SET value = @val WHERE product_id = @pid"
                        : "INSERT INTO prices (product_id, value) VALUES (@pid, @val)";

                    using var priceCmd = new NpgsqlCommand(writePriceSql, conn);
                    priceCmd.Parameters.AddWithValue("pid", updatedProduct.ID);
                    priceCmd.Parameters.AddWithValue("val", updatedPrice);
                    await priceCmd.ExecuteNonQueryAsync();
                }

                saveProductBtn.Content = "Saved successfully";
                saveProductBtn.Background = Avalonia.Media.Brushes.DarkBlue;
            }
            catch (Exception ex)
            {
                saveProductBtn.Content = "Error!";
                saveProductBtn.Background = Avalonia.Media.Brushes.Red;
                Console.WriteLine($"Error updating product elements: {ex.Message}");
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
       //Tidligere knapper er flyttet over til READProductsView i stedet:

       TableArea.Content = null;
       MainDisplayArea.Content = new READProductsView();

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
            string targetName = DeleteProductBox.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(targetName))
            {
                MainDisplayArea.Content = new TextBlock { Text = "Please enter a product name first.", Foreground = Brushes.Orange };
                return;
            }
            ShowDeleteConfirmation(targetName);
        };

        stack.Children.Add(deleteButton);

        MainDisplayArea.Content = stack;
    }

    private void ShowDeleteConfirmation(string productName)
    {
        var confirmationStack = new StackPanel { Spacing = 15, Margin = new Avalonia.Thickness(20) };
        
        confirmationStack.Children.Add(new TextBlock
        {
            Text =
                $"Are you sure you want to delete '{productName}'?",
            TextWrapping = TextWrapping.Wrap,
            FontSize = 14
        });

        var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 15 };

        var confirmBtn = new Button
        {
            Content = "Yes",
            Background = Brushes.Gray,
            Foreground = Brushes.White,
            Padding = new Avalonia.Thickness(12, 6)
        };

        var cancelBtn = new Button
        {
            Content = "No",
            Background = Brushes.Gray,
            Foreground = Brushes.White,
            Padding = new Avalonia.Thickness(12, 6)
        };

        confirmBtn.Click += async (_, _) =>
        {
            MainDisplayArea.Content = new TextBlock { Text = "Processing deletion...", Foreground = Brushes.Gray };
            await OnDeleteFromDb(productName);
        };

        cancelBtn.Click += (s, e) => { OnDeleteClicked(s, e); };

        buttonPanel.Children.Add(confirmBtn);
        buttonPanel.Children.Add(cancelBtn);
        confirmationStack.Children.Add(buttonPanel);

        // Swap content area to display confirmation screen
        MainDisplayArea.Content = confirmationStack;
    }

    public async Task OnDeleteFromDb(string? name)
    {
        try
        {
            string connectionString = "Host=localhost;Port=5433;Username=pim;Password=pim;Database=pim_db";

            using var con = new NpgsqlConnection(connectionString);
            await con.OpenAsync();

            
            //method to get id from inputted product name
            int? productID = null;
            string getID = "Select id FROM products WHERE name = @name";
            using var getIDcmd = new NpgsqlCommand(getID, con);
            {
                getIDcmd.Parameters.AddWithValue("name", name);
                var result = await getIDcmd.ExecuteScalarAsync();
                productID = Convert.ToInt32(result);
            }

            string deletePrice = "DELETE FROM prices WHERE product_id = @pid";
            using var deletePriceCmd = new NpgsqlCommand(deletePrice, con);
            {
                deletePriceCmd.Parameters.AddWithValue("pid", productID.Value);
                var result = await deletePriceCmd.ExecuteNonQueryAsync();
            }
            
            string deleteSpecification = "DELETE FROM specifications WHERE product_id = @pid";
            using var deleteSpecificationCmd = new NpgsqlCommand(deleteSpecification, con);
            {
                deleteSpecificationCmd.Parameters.AddWithValue("pid", productID.Value);
                var result = await deleteSpecificationCmd.ExecuteNonQueryAsync();
            }
            
            string product_sql = "DELETE FROM products WHERE id = @pid";
            
            using var cmd = new NpgsqlCommand(product_sql, con);
            cmd.Parameters.AddWithValue("pid", productID.Value);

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
