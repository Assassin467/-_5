using System;

namespace Shared
{
    /// <summary>Передаёт сгруппированные данные о съеденном продукте.</summary>
    public sealed class EatenGroupDto : NotifyDto
    {
        private string _productName;
        private double _totalWeight;
        /// <summary>Получает идентификатор продукта.</summary>
        public int ProductId { get; private set; }
        /// <summary>Получает или задаёт название продукта.</summary>
        public string ProductName
        {
            get { return _productName; }
            set { SetProperty(ref _productName, value); }
        }
        /// <summary>Получает или задаёт общий съеденный вес в граммах.</summary>
        public double TotalWeight
        {
            get { return _totalWeight; }
            set { SetProperty(ref _totalWeight, value); }
        }
        /// <summary>Создаёт DTO сгруппированной записи съеденного.</summary>
        public EatenGroupDto(int productId, string productName, double totalWeight)
        { ProductId = productId; _productName = productName; _totalWeight = totalWeight; }
    }
}
