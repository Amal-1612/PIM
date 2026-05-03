using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

namespace T4G3_PIM.Domain;

public class FilterService
{
    //use IEnumerable to iterate over ALL the tables (foreach in visual basics).
    public IEnumerable<T> Filter<T>(IEnumerable<T> items, string search)
        where T : IFilterable
    {
        var result = new List<T>();

        foreach (var item in items)
        {
            var fields = item.GetFilterFields();

            foreach (var field in fields)
            {
                if (!string.IsNullOrEmpty(field) && field.Contains(search, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(item);
                    break;
                }
            }
        }
        
        return result;
    }
}