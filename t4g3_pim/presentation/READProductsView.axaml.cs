using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Markup.Xaml;
using T4G3_PIM.Data;
using T4G3_PIM.Domain;

namespace T4G3_PIM.t4g3_pim.presentation;

public partial class READProductsView : UserControl
{
    private readonly DataReader _dataReader = new DataReader();
    private readonly FilterService _filterService = new FilterService();
    
    private List<Product> _products; 
    private List<Category> _categories;
    private List<Prices> _prices;
    private List<Specifications> _specifications;
    private List<Suppliers> _suppliers;

    private IEnumerable<IFilterable> _activeData;

    private string _activeType; 
    
    public READProductsView()
    {
        InitializeComponent();

        _products = _dataReader.GetProducts();
        _categories = _dataReader.GetCategories();
        _prices = _dataReader.GetPrices();
        _specifications = _dataReader.GetSpecifications();
        _suppliers = _dataReader.GetSuppliers();
        
        BtnProducts.Click += (_, _) =>       {_activeType = "products";              Show(_products);};
        BtnCategories.Click += (_, _) =>     {_activeType = "categories";            Show(_categories); };
        BtnPrices.Click += (_, _) =>         {_activeType = "prices";                Show(_prices); };
        BtnSpecifications.Click += (_, _) => {_activeType = "specifications";        Show(_specifications);}; 
        BtnSuppliers.Click += (_, _) =>      {_activeType = "suppliers";             Show(_suppliers);};

        SearchBox.TextChanged += (_, _) =>
        {
            if (_activeData != null)
                Render(_filterService.Filter(_activeData, SearchBox.Text ?? ""));
        };
        
        _activeType = "products";
        Show(_products);
    }

    private void Show<T>(List<T> data) where T : IFilterable
    {
        _activeData = data.Cast<IFilterable>();
        SearchBox.Text = "";
        Render(_activeData);
    }

    private void Render(IEnumerable<IFilterable> data)
    {
        var grid = new DataGrid
        {
            AutoGenerateColumns = false,
            IsReadOnly = true,
            MaxHeight = 500,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
        };
        
        //Definerer kolonnerne baseret på hvilken tabel blev valgt:

        switch (_activeType)
        {
            case "products":
                grid.Columns.Add(new DataGridTextColumn{
                    Header = "ID", 
                    Binding = new Binding("ID") });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Name",
                    Binding = new Binding("Name") 
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Category",
                    Binding = new Binding("Category.Name")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Status",
                    Binding = new Binding("Status")
                });
                break;
            case "categories":
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "ID", 
                    Binding = new Binding("ID") 
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Name",
                    Binding = new Binding("Name")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Description",
                    Binding = new Binding("Description")
                });
                break;
            case "prices":
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "ID",
                    Binding = new Binding("ID")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Product ID",
                    Binding = new Binding("ProductID")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Value",
                    Binding = new Binding("Value")
                });
                break;
            case "specifications":
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "ID",
                    Binding = new Binding("ID")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Product ID",
                    Binding = new Binding("ProductID")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Key",
                    Binding = new Binding("Key")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Value",
                    Binding = new Binding("Value")
                });
                break;
            case "suppliers":
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "ID",
                    Binding = new Binding("ID")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Name",
                    Binding = new Binding("Name")
                });
                grid.Columns.Add(new DataGridTextColumn
                {
                    Header = "Phone",
                    Binding = new Binding("Phone")
                });
                break;
        }
        
        grid.ItemsSource = data.ToList();
        ResultArea.Content = grid;
    }
}