using System.Data.Entity;
using MVC2.Models;
using System.Collections.Generic;

namespace MVC2.Data
{
    public class MVCContext : DbContext
    {
        public MVCContext() : base("name=MVCContext")
        {
            // 完全禁用任何数据库初始化
            Database.SetInitializer<MVCContext>(null);
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }
    }

    // 添加初始化器
    public class MVCInitializer : DropCreateDatabaseIfModelChanges<MVCContext>
    {
        protected override void Seed(MVCContext context)
        {
            // 添加初始类别
            var categories = new List<Category>
            {
                new Category { Name = "Electronics" },
                new Category { Name = "Clothing" },
                new Category { Name = "Books" },
                new Category { Name = "Home & Garden" }
            };

            categories.ForEach(c => context.Categories.Add(c));
            context.SaveChanges();

            // 添加初始校园
            var campuses = new List<UniversityCampus>
            {
                new UniversityCampus { Name = "Main Campus" },
                new UniversityCampus { Name = "North Campus" },
                new UniversityCampus { Name = "South Campus" }
            };

            campuses.ForEach(c => context.UniversityCampuses.Add(c));
            context.SaveChanges();

            // 添加初始学生
            var students = new List<Student>
            {
                new Student { Name = "John Smith", Address = "123 Main St", CampusID = 1 },
                new Student { Name = "Jane Doe", Address = "456 Oak Ave", CampusID = 1 },
                new Student { Name = "Mike Johnson", Address = "789 Pine Rd", CampusID = 2 },
                new Student { Name = "Sarah Wilson", Address = "321 Elm St", CampusID = 3 }
            };

            students.ForEach(s => context.Students.Add(s));
            context.SaveChanges();

            // 添加初始产品
            var products = new List<Product>
            {
                new Product { Name = "Laptop", Price = 999.99m, Description = "High-performance laptop", CategoryID = 1 },
                new Product { Name = "T-Shirt", Price = 19.99m, Description = "Cotton t-shirt", CategoryID = 2 },
                new Product { Name = "Programming Book", Price = 49.99m, Description = "Learn C# programming", CategoryID = 3 }
            };

            products.ForEach(p => context.Products.Add(p));
            context.SaveChanges();
        }
    }
}