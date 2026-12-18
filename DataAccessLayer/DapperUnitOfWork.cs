using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace DataAccessLayer
{
    public class DapperUnitOfWork : IUnitOfWork<Product, EatenEntry, UserProfile>
    {
        public IRepository<Product> Products { get; private set; }
        public IRepository<EatenEntry> EatenEntries { get; private set; }
        public IRepository<UserProfile> UserProfiles { get; private set; }
        public DapperUnitOfWork(string connectionString)
        {
            Products = new DapperRepository<Product>(connectionString);
            EatenEntries = new DapperRepository<EatenEntry>(connectionString);
            UserProfiles = new DapperRepository<UserProfile>(connectionString);
        }
    }
}
