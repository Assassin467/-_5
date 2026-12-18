using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    /// <summary>
    /// Бизнес-операции, относящиеся к съеденному.
    /// </summary>
    public class EatenService
    {
        private readonly IUnitOfWork<Product, EatenEntry, UserProfile> _unitOfWork;
        public EatenService(IUnitOfWork<Product, EatenEntry, UserProfile> unitOfWork)
        {
            if (unitOfWork == null)
                throw new ArgumentNullException(nameof(unitOfWork));
            _unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Добавление съеденного в базу
        /// </summary>
        public (bool success, string error) AddEaten(int productId, double weightGrams)
        {
            var product = _unitOfWork.Products.ReadById(productId);
            if (product == null)
                return (false, "Продукт не найден.");

            try
            {
                var entry = new EatenEntry(productId, weightGrams);
                entry.Product = product;
                _unitOfWork.EatenEntries.Create(entry);
                return (true, null);
            }
            catch (ArgumentException ex)
            {
                return (false, ex.Message);
            }
        }
        /// <summary>
        /// Получение списка съеденного и привязка продукта
        /// </summary>
        public List<EatenEntry> GetEaten()
        {
            var eaten = _unitOfWork.EatenEntries.ReadAll().ToList();

            foreach (var e in eaten)
            {
                if (e.Product == null)
                    e.Product = _unitOfWork.Products.ReadById(e.ProductId);
            }
            return eaten;
        }
        /// <summary>
        /// Удаление съеденного
        /// </summary>
        public bool RemoveEaten(int index)
        {
            var eatenList = GetEaten();
            if (index < 0 || index >= eatenList.Count)
                return false;

            _unitOfWork.EatenEntries.Delete(eatenList[index]);
            return true;
        }
        /// <summary>Создаёт новый день (очищает всё съеденное из БД).</summary>
        public void ResetDay()
        {
            var allEaten = _unitOfWork.EatenEntries.ReadAll().ToList();
            foreach (var entry in allEaten)
            {
                _unitOfWork.EatenEntries.Delete(entry);
            }
        }
        public void RemoveByProductId(int productId)
        {
            var relatedEntries = _unitOfWork.EatenEntries.ReadAll().Where(entry => entry.ProductId == productId).ToList();

            foreach (var entry in relatedEntries)
                _unitOfWork.EatenEntries.Delete(entry);
        }
    }
}
