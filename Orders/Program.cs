using System;
using System.Globalization;
using System.Linq;
using System.Threading;

namespace Orders
{
    class Program
    {
        static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            var mapper = new dataMapper();
            var categories = mapper.getAllCategories();
            var products = mapper.getAllProducts();
            var orders = mapper.getAllOrders();    

            // Names of the 5 most expensive products
            var first = products
                .OrderByDescending(p => p.unit_price)
                .Take(5)
                .Select(p => p.nome);
            Console.WriteLine(string.Join(Environment.NewLine, first));

            Console.WriteLine(new string('-', 10));

            // Number of products in each category
            var second = products
                .GroupBy(p => p.catId)
                .Select(grp => new 
                {
                    
                    Category = _.First(c => c.Id == grp.Key).NAME, 
                    Count = grp.Count() 
                
                })
                .ToList();

            foreach (var item in second)
            {
                Console.WriteLine("{0}: {1}", item.Category, item.Count);
            }

            Console.WriteLine(new string('-', 10));

            // The 5 top products (by order quantity)
            var third = orders
                .GroupBy(o => o.product_id)
                .Select(grp => new { Product = __.First(p => p.id == grp.Key).nome, Quantities = grp.Sum(grpgrp => grpgrp.quant) })
                .OrderByDescending(q => q.Quantities)
                .Take(5);
            foreach (var item in third)
            {
                Console.WriteLine("{0}: {1}", item.Product, item.Quantities);
            }

            Console.WriteLine(new string('-', 10));

            // The most profitable category
            var category = orders
              .GroupBy(o => o.product_id)
                .Select(g =>
                {
                    var product = products.First(p => p.id == g.Key);
                    return new
                    {
                        catId = product.catId,
                        price = product.unit_price,
                        quantity = g.Sum(p => p.quant)
                    };
                })
                .GroupBy(x => x.catId)
                .Select(grp => new
                {
                    category_name = categories.First(c => c.Id == grp.Key).NAME,
                    total_quantity = grp.Sum(g => g.quantity * g.price) // actually total revenue
                })
                .OrderByDescending(g => g.total_quantity)
                .First();

            Console.WriteLine("{0}: {1}", category.category_name, category.total_quantity);
        }
    }
}
