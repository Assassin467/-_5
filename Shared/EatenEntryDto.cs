using System;

namespace Shared
{
    /// <summary>Передаёт данные записи о съеденном продукте.</summary>
    public sealed class EatenEntryDto : NotifyDto
    {
        private string _productName;
        private double _weightGrams;

        /// <summary>Получает идентификатор записи.</summary>
        public int Id { get; private set; }
        /// <summary>Получает идентификатор продукта.</summary>
        public int ProductId { get; private set; }
        /// <summary>Получает или задаёт название продукта для отображения.</summary>
        public string ProductName
        {
            get { return _productName; }
            set { SetProperty(ref _productName, value); }
        }
        /// <summary>Получает или задаёт массу съеденного продукта в граммах.</summary>
        public double WeightGrams
        {
            get { return _weightGrams; }
            set { SetProperty(ref _weightGrams, value); }
        }

        /// <summary>Создаёт DTO записи о съеденном продукте.</summary>
        public EatenEntryDto(int id, int productId, string productName, double weightGrams)
        {
            Id = id;
            ProductId = productId;
            _productName = productName;
            _weightGrams = weightGrams;
        }
    }
}
