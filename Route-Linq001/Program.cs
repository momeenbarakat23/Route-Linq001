using Route_Linq001;

var ProductList = new List<Product>
{
    new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18m, UnitsInStock = 39 },
    new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19m, UnitsInStock = 17 },
    new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10m, UnitsInStock = 13 },
    new Product { ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22m, UnitsInStock = 53 },
    new Product { ProductName = "Chef Anton's Gumbo Mix", Category = "Condiments", UnitPrice = 21.35m, UnitsInStock = 0 },
    new Product { ProductName = "Grandma's Boysenberry Spread", Category = "Condiments", UnitPrice = 25m, UnitsInStock = 120 },
    new Product { ProductName = "Uncle Bob's Organic Dried Pears", Category = "Produce", UnitPrice = 30m, UnitsInStock = 15 },
    new Product { ProductName = "Northwoods Cranberry Sauce", Category = "Condiments", UnitPrice = 40m, UnitsInStock = 6 },
    new Product { ProductName = "Mishi Kobe Niku", Category = "Meat/Poultry", UnitPrice = 97m, UnitsInStock = 29 },
    new Product { ProductName = "Ikura", Category = "Seafood", UnitPrice = 31m, UnitsInStock = 31 },
    new Product { ProductName = "Konbu", Category = "Seafood", UnitPrice = 6m, UnitsInStock = 24 },
    new Product { ProductName = "Tofu", Category = "Produce", UnitPrice = 23.25m, UnitsInStock = 35 },
    new Product { ProductName = "Genen Shouyu", Category = "Condiments", UnitPrice = 15.5m, UnitsInStock = 39 },
    new Product { ProductName = "Pavlova", Category = "Confections", UnitPrice = 17.45m, UnitsInStock = 29 },
    new Product { ProductName = "Alice Mutton", Category = "Meat/Poultry", UnitPrice = 39m, UnitsInStock = 0 },
    new Product { ProductName = "Carnarvon Tigers", Category = "Seafood", UnitPrice = 62.5m, UnitsInStock = 42 },
    new Product { ProductName = "Teatime Chocolate Biscuits", Category = "Confections", UnitPrice = 9.2m, UnitsInStock = 25 },
    new Product { ProductName = "Sir Rodney's Marmalade", Category = "Confections", UnitPrice = 81m, UnitsInStock = 40 },
    new Product { ProductName = "Boston Crab Meat", Category = "Seafood", UnitPrice = 18.4m, UnitsInStock = 123 },
    new Product { ProductName = "Jack's New England Clam Chowder", Category = "Seafood", UnitPrice = 9.65m, UnitsInStock = 85 }
};


#region q1
//var seafoodProducts = ProductList
//    .Where(p => p.Category == "Seafood");

//foreach (var p in seafoodProducts)
//{
//    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
//}
#endregion

#region Q2
//var names = ProductList.Select(p => p.ProductName);

//foreach (var name in names)
//{
//    Console.WriteLine(name);
//}
#endregion
#region Q3
//var sorted = ProductList
//    .OrderBy(p => p.UnitPrice);

//foreach (var p in sorted)
//{
//    Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
//}
#endregion

#region Q4
//var filtered = ProductList
//    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
#endregion

#region Q5
//var condiments = ProductList
//    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
#endregion

#region Q6
//var result = ProductList.Select(p => new
//{
//    Name = p.ProductName,
//    Price = p.UnitPrice,
//    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
//});

//foreach (var item in result)
//{
//    Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");
//}
#endregion

#region Q7
//var indexed = ProductList
//    .Select((p, index) => new { p.ProductName, Index = index + 1 });

//foreach (var item in indexed)
//{
//    Console.WriteLine($"{item.Index}. {item.ProductName}");
//}
//#endregion

//#region Q8
//var sortedProducts = ProductList
//    .OrderBy(p => p.Category)
//    .ThenByDescending(p => p.UnitPrice);
#endregion

#region Q9
//var beverages = ProductList
//    .Where(p => p.Category == "Beverages")
//    .OrderByDescending(p => p.UnitsInStock);

//foreach (var p in beverages)
//{
//    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
//}
#endregion

#region Q10

//var orders = new List<Order>() { new Order { CustomerID = "1", OrderDate = new DateTime() } };

//var resultOrder = from o in orders
//                  where o.OrderDate.Year >= 1997
//                  select new
//                  {
//                      o.CustomerID,
//                      o.OrderDate
//                  };
#endregion

#region Q11
//var resultProd = ProductList
//    .Select((p, i) => new
//    {
//        Position = i + 1,
//        p.ProductName
//    });
#endregion

#region Q12
//string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

//var sorted = Arr
//    .OrderBy(w => w.Length)
//    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

//foreach (var word in sorted)
//{
//    Console.WriteLine(word);
//}
#endregion

#region Q13
string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

var resultDig = digits
    .Where(d => d.Length > 1 && d[1] == 'i')
    .Reverse();

foreach (var d in resultDig)
{
    Console.WriteLine(d);
}
#endregion



