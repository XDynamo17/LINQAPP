using LINQAPP.Data;
using LINQAPP.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LINQAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            // 1-List all customers' first and last names along with their email addresses.
            var customers = _context.Customers.Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            });
            foreach (var c in customers)
            {
                Console.WriteLine($"{c.FirstName} {c.LastName} , {c.Email}");
            }

            //2 - Retrieve all orders processed by a specific staff member(e.g., staff_id = 3).
            var staffOrders = _context.Orders.Where(o => o.StaffId == 3);
            foreach (var o in staffOrders)
            {
                Console.WriteLine($"{o.OrderId} , {o.OrderDate} , {o.OrderStatus}");
            }

            // 3- Get all products that belong to a category named "Mountain Bikes".
            var bikes = _context.Products.Include(p => p.Category)
                .Where(p => p.Category.CategoryName == "Mountain Bikes");
            foreach (var p in bikes)
            {
                Console.WriteLine($"{p.ProductId} , {p.ProductName} , {p.ListPrice}");
            }

            // 4-Count the total number of orders per store.
            var storeOrders = _context.Orders.GroupBy(o => o.Store.StoreName).Select(g => new
            {
                g.Key,
                Count = g.Count()
            });
            foreach (var item in storeOrders)
            {
                Console.WriteLine($"{item.Key} , {item.Count}");
            }

            // 5- List all orders that have not been shipped yet (shipped_date is null).
            var notShipped = _context.Orders.Where(o => o.ShippedDate == null);
            foreach (var o in notShipped)
            {
                Console.WriteLine($"{o.OrderId} , {o.OrderDate}");
            }

            // 6- Display each customer’s full name and the number of orders they have placed.
            var custOrders = _context.Customers.Select(c => new
            {
                Name = c.FirstName + " " + c.LastName,
                Count = c.Orders.Count()
            });
            foreach (var item in custOrders)
            {
                Console.WriteLine($"{item.Name} - {item.Count}");
            }

            // 7- List all products that have never been ordered (not found in order_items).
            var notOrdered = _context.Products.Where(p => p.OrderItems.Count() == 0);
            foreach (var p in notOrdered)
            {
                Console.WriteLine($"{p.ProductId} , {p.ProductName}");
            }

            // 8- Display products that have a quantity of less than 5 in any store stock.
            var lowStock = _context.Stocks.Include(s => s.Product).Where(s => s.Quantity < 5);
            foreach (var item in lowStock)
            {
                Console.WriteLine($"{item.Product.ProductName} , {item.Quantity}");
            }

            // 9- Retrieve the first product from the products table.
            var firstProd = _context.Products.FirstOrDefault();
            if (firstProd != null)
            {
                Console.WriteLine($"{firstProd.ProductId} , {firstProd.ProductName} , {firstProd.ListPrice}");
            }

            // 10- Retrieve all products from the products table with a certain model year.
            var prodsByYear = _context.Products.Where(p => p.ModelYear == 2018);
            foreach (var p in prodsByYear)
            {
                Console.WriteLine($"{p.ProductName} , {p.ModelYear}");
            }

            // 11- Display each product with the number of times it was ordered.
            var prodOrderCount = _context.Products.Select(p => new
            {
                p.ProductName,
                Count = p.OrderItems.Count()
            });
            foreach (var item in prodOrderCount)
            {
                Console.WriteLine($"{item.ProductName} - {item.Count}");
            }

            // 12- Count the number of products in a specific category.
            var catCount = _context.Products.Count(p => p.CategoryId == 1);
            Console.WriteLine(catCount);

            // 13- Calculate the average list price of products.
            var avg = _context.Products.Average(p => p.ListPrice);
            Console.WriteLine(avg);

            // 14- Retrieve a specific product from the products table by ID.
            var prod = _context.Products.Find(10);
            if (prod != null)
            {
                Console.WriteLine($"{prod.ProductId} , {prod.ProductName}");
            }

            // 15- List all products that were ordered with a quantity greater than 3 in any order.
            var qtyMore3 = _context.OrderItems.Include(oi => oi.Product).Where(oi => oi.Quantity > 3);
            foreach (var item in qtyMore3)
            {
                Console.WriteLine($"{item.Product.ProductName} , {item.Quantity}");
            }

            // 16- Display each staff member’s name and how many orders they processed.
            var staffCounts = _context.Staffs.Select(s => new
            {
                Name = s.FirstName + " " + s.LastName,
                Count = s.Orders.Count()
            });
            foreach (var item in staffCounts)
            {
                Console.WriteLine($"{item.Name} - {item.Count}");
            }

            // 17- List active staff members only (active = true) along with their phone numbers.
            var activeStaff = _context.Staffs.Where(s => s.Active == 1).Select(s => new
            {
                s.FirstName,
                s.LastName,
                s.Phone
            });
            foreach (var s in activeStaff)
            {
                Console.WriteLine($"{s.FirstName} {s.LastName} , {s.Phone}");
            }

            // 18- List all products with their brand name and category name.
            var products = _context.Products.Include(p => p.Category).Include(p => p.Brand);
            foreach (var item in products)
            {
                Console.WriteLine($"{item.ProductName} - {item.Brand.BrandName} - {item.Category.CategoryName}");
            }

            // 19- Retrieve orders that are completed.
            var completed = _context.Orders.Where(o => o.OrderStatus == 4);
            foreach (var o in completed)
            {
                Console.WriteLine($"{o.OrderId} , {o.OrderDate} , {o.ShippedDate}");
            }

            // 20- List each product with the total quantity sold (sum of quantity from order_items).
            var sold = _context.OrderItems.GroupBy(oi => oi.Product.ProductName).Select(g => new
            {
                g.Key,
                Total = g.Sum(oi => oi.Quantity)
            });
            foreach (var item in sold)
            {
                Console.WriteLine($"{item.Key} - {item.Total}");
            }
        }
    }
}