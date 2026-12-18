using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Содержит сведения о том, какая часть модели была изменена.</summary>
    public sealed class ModelChangedEventArgs : EventArgs
    {
        /// <summary>Получает флаги изменившихся частей модели.</summary>
        public ModelChangeKind Changes { get; private set; }
        public List<ProductDto> Products { get; private set; }
        public List<EatenEntryDto> Eaten { get; private set; }
        public ProfileDto Profile { get; private set; }
        public StatisticsDto Statistics { get; private set; }

        /// <summary>Создаёт аргументы события изменения модели.</summary>
        /// <param name="changes">Флаги частей модели, которые были изменены.</param>
        public ModelChangedEventArgs(ModelChangeKind changes, List<ProductDto> products, List<EatenEntryDto> eaten, ProfileDto profile, StatisticsDto statistics)
        {
            Changes = changes;
            Products = products;
            Eaten = eaten;
            Profile = profile;
            Statistics = statistics;
        }
    }
}
