using System;
using System.Collections.Generic;   
using System.Linq;


namespace DigitalproductImevntoryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            
            List<ProtectedBase> products = new List<ProtectedBase>();
            List<CategoryBase> categories = new List<CategoryBase>();

            ProtectedBase digitalBook = FactoryPattern<DigitalBook, ProtectedBase>.GetInstance();

            AddPropertiesToProduct(digitalBook, 1, "The Old Man and the Sea", 1);

            products.Add(digitalBook);

            ProtectedBase movie = FactoryPattern<Movie, ProtectedBase>.GetInstance();

            AddPropertiesToProduct(movie, 2, "Highlander", 2);

            products.Add(movie);

            movie = FactoryPattern<Movie, ProtectedBase>.GetInstance();

            AddPropertiesToProduct(movie, 3, "Shawshank Redemption", 2);

            products.Add(movie);

            ProtectedBase album = FactoryPattern<MusicRecording, ProtectedBase>.GetInstance();

            AddPropertiesToProduct(album, 4, "Iron Man Soundtrack", 3);

            products.Add(album);

            CategoryBase digitalBookCategory = FactoryPattern<CategoryDigital, CategoryBase>.GetInstance();

            AddPropertiesToCategory(digitalBookCategory, 1, "Book", "Books digitised for download");

            categories.Add(digitalBookCategory);

            CategoryBase movieCategory = FactoryPattern<CategoryMovies, CategoryBase>.GetInstance();

            AddPropertiesToCategory(movieCategory, 2, "Movie", "Movies digitised for download");

            categories.Add(movieCategory);

            CategoryBase musicCategory = FactoryPattern<CategoryMuzik, CategoryBase>.GetInstance();

            AddPropertiesToCategory(musicCategory, 3, "Music", "Music digitised for download");

            categories.Add(musicCategory);

            var queryResults = GetProducts(products, categories);


            foreach (var result in queryResults)
            {
                Console.WriteLine($"Product Id: {result.ProductId}");
                Console.WriteLine($"Title: {result.Title}");
                Console.WriteLine($"Category: {result.Category}");
                Console.WriteLine($"Category Description: {result.CategoryDescription}");
                Console.WriteLine();

            }


            Console.ReadKey();
        }
        private static IEnumerable<ProductViewModel> GetProducts(List<ProtectedBase> products, List<CategoryBase> categories)
        {

            return from p in products
                join c in categories on p.CategoryId equals c.Id
                select new ProductViewModel
                {
                    ProductId = p.Id,
                    Title = p.Title,
                    Category = c.Title,
                    CategoryDescription = c.Description
                };

        }

        private static void AddPropertiesToCategory(CategoryBase category, int id, string title, string description)
        {
            category.Id = id;
            category.Title = title;
            category.Description = description;
        }

        private static void AddPropertiesToProduct(ProtectedBase product, int id, string title, int categoryId)
        {
            product.Id = id;
            product.Title = title;
            product.CategoryId = categoryId;

        }
    }


    public interface IPrimeryPropertis
    {
        int Id { get; set; }
        string Title { get; set; }
        
    }
    
    public static class FactoryPattern<T, U> where T : class, U,new() 
                                              where U : class,IPrimeryPropertis
    {
        public static U GetInstance()
        {
            U objectT;
            objectT = new T();
            return objectT;

        }
        
    }
    
    
    public class ProductViewModel
    { 
        public int ProductId { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string CategoryDescription { get; set; }
    }
    
    public abstract class ProtectedBase : IPrimeryPropertis
    {
        public int Id { get; set; }
        public string Title { get; set; }
        
        public int CategoryId { get; set; }
        
            
    }

    public class CategoryBase : IPrimeryPropertis
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        
        
    }
    
    
    public class Movie : ProtectedBase
    { 
        public string Director { get; set; }
        public string Producer { get; set; }
    }

    public class DigitalBook : ProtectedBase
    { 
        public string Author { get; set; }
    }

    public class MusicRecording : ProtectedBase
    { 
        public string RecordCompany { get; set; }
    }
    
    
    public class CategoryMuzik : CategoryBase
    {
       // public override int Id { get; set; }
    }
    
    public class CategoryMovies : CategoryBase
    {
       // public override int Id { get; set; }
        
    }
    public class CategoryDigital : CategoryBase
    {
       // public override int Id { get; set; }
    }
    
    
}

