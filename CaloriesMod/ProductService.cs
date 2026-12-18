using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    /// <summary>
    /// Бизнес-операции, относящиеся к продуктам.
    /// </summary>
    public class ProductService
    {
        private readonly IUnitOfWork<Product, EatenEntry, UserProfile> _unitOfWork;
        public ProductService(IUnitOfWork<Product, EatenEntry, UserProfile> unitOfWork)
        {
            if (unitOfWork == null)
                throw new ArgumentNullException(nameof(unitOfWork));
            _unitOfWork = unitOfWork;
        }
        public (bool success, string error) AddProduct(string name, double p, double f, double c, double cal)
        {
            try
            {
                var product = new Product(0, name, p, f, c, cal);
                _unitOfWork.Products.Create(product);
                return (true, null);
            }
            catch (ArgumentException ex)
            {
                return (false, ex.Message);
            }
        }
        /// <summary>
        /// Получение списка продуктов из базы
        /// </summary>
        public List<Product> GetAllProducts() => _unitOfWork.Products.ReadAll().ToList();
        /// <summary>
        /// Поиск продукта по id
        /// </summary>
        public Product GetProductById(int id) => _unitOfWork.Products.ReadById(id);
        public (bool success, string error) UpdateProduct(int id, string name, double p, double f, double c, double cal)
        {
            var product = GetProductById(id);
            if (product == null)
                return (false, "Продукт не найден.");

            try
            {
                product.Update(name, p, f, c, cal);
                _unitOfWork.Products.Update(product);
                return (true, null);
            }
            catch (ArgumentException ex)
            {
                return (false, ex.Message);
            }
        }
        /// <summary>
        /// Удаляет продукт.
        /// </summary>
        public bool DeleteProduct(int id)
        {
            var product = GetProductById(id);
            if (product == null)
                return false;

            _unitOfWork.Products.Delete(product);
            return true;
        }
    }
}
