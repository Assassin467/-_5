using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;
using Shared;

namespace DataAccessLayer
{
    public class EntityUnitOfWork : IUnitOfWork<Product, EatenEntry, UserProfile>
    {
        private readonly DataContext _context;
        public IRepository<Product> Products { get; private set; }
        public IRepository<EatenEntry> EatenEntries { get; private set; }
        public IRepository<UserProfile> UserProfiles { get; private set; }
        public EntityUnitOfWork()
        {
            _context = new DataContext();
            Products = new EntityRepository<Product>(_context);
            EatenEntries = new EntityRepository<EatenEntry>(_context);
            UserProfiles = new EntityRepository<UserProfile>(_context);


        }
    }

}
