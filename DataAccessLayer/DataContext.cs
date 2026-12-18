using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace DataAccessLayer
{
    public class DataContext : DbContext
    {
        public DataContext() : base(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User-PC\OneDrive\Desktop\Лаба_1(2)\DataAccessLayer\CaloriesDatabase.mdf;Integrated Security=True")
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<EatenEntry> EatenEntries { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        
    }
}
