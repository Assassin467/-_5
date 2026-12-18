using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class EatenEntry : IDomainObject
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public double WeightGrams { get; set; }

        public Product Product { get; set; }

        public EatenEntry() { }
        /// <summary>
        /// Валидация и инициализация
        /// </summary>
        public EatenEntry(int productId, double weightGrams)
        {
            if (weightGrams <= 0)
                throw new ArgumentException("Вес должен быть больше 0.");
            ProductId = productId;
            WeightGrams = weightGrams;
        }
    }
}
