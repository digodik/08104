using System;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace DZ_08_04
{
    record Product(int Id, string Name, string Category, decimal Price, bool IsActive);

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            var products = new List<Product>
                {
                    new(1, "Necronomicon", "Books", 666, true),
                    new(2, "The Witcher: The Last Wish", "Books", 300, true),
                    new(3, "RTX 5060", "Videocards", 15399, false),
                    new(4, "Harry Potertiy", "Books", 250, false),
                    new(5, "Diod", "Electronics", 50, true),
                    new(6, "Fantasy is Scary", "Books", 350, true),
                    new(7, "Keyboard", "Keyboards", 590, true),
                    new(8, "LS27DG500EIXCI", "Monitors", 5500, true)
                };

            decimal minPrice = 250;
            decimal maxPrice = 700;

            Expression<Func<Product, bool>> byCategory = p => p.Category == "Books";
            Expression<Func<Product, bool>> byPriceRange = p => p.Price >= minPrice && p.Price <= maxPrice;
            Expression<Func<Product, bool>> onlyActive = p => p.IsActive;

            var combo = onlyActive.AndAlso(byCategory).AndAlso(byPriceRange);

            var compile = combo.Compile();

            var filter = products
                .Where(compile)
                .OrderBy(p => p.Price)
                .ThenBy(p => p.Name)
                .Select(p => new { p.Id, p.Name, p.Price })
                .ToList();

            Console.WriteLine($"Товари категорії 'Books' з ціною від {minPrice} до {maxPrice}:");
            foreach (var book in filter)
                Console.WriteLine($"ID: {book.Id}, Назва: {book.Name}, Ціна: {book.Price} грн");

            Console.WriteLine("\nФормула об’єднаного виразу:");
            Console.WriteLine(combo);
        }
    }

    static class ExpressionExtensions
    {
        public static Expression<Func<T, bool>> AndAlso<T>(this Expression<Func<T, bool>> expr1, Expression<Func<T, bool>> expr2)
        {
            var param = Expression.Parameter(typeof(T));
            var body = Expression.AndAlso(
                Expression.Invoke(expr1, param),
                Expression.Invoke(expr2, param));

            return Expression.Lambda<Func<T, bool>>(body, param);
        }
    }

}