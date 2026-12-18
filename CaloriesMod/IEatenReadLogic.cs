using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    /// <summary>Определяет операции чтения записей о съеденных продуктах.</summary>
    public interface IEatenReadLogic
    {
        /// <summary>Возвращает все записи о съеденном и связанные сведения о продуктах.</summary>
        /// <returns>Список записей о съеденном; пустой список, если записей нет.</returns>
        List<EatenEntry> GetEaten();
    }
}
