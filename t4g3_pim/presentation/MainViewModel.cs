using System.Collections.Generic;
using System.Linq;
using T4G3_PIM.Data;
using T4G3_PIM.Domain;

namespace T4G3_PIM.presentation;

//Calls the filterservice class from domain. 
public class MainViewModel
{
    public List<Product> Products { get; set; }
    public List<Product> FilteredProducts { get; set; }

    private FilterService _filterService = new FilterService();
    private DataReader _dataReader = new DataReader(); // calls data layer 


    public MainViewModel()
    {
        Products = _dataReader.GetProducts(); //Load from database
        
        FilteredProducts = new List<Product>(Products); //show all initially
        
    }
    
    private string _searchText;
    public string SearchText
    {
        get {return _searchText;}
        set
        {
            _searchText = value;
            ApplyFilter();
        }
    }

    public void ApplyFilter()
    {
        FilteredProducts = new List<Product>(
            _filterService.Filter(Products, _searchText ?? "")
        );
    }
    
}