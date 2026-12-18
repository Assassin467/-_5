using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Контракт представления для операций со съеденными продуктами.</summary>
    public interface IEatenView : IView
    {
        /// <summary>Возникает, когда пользователь запрашивает добавление съеденного.</summary>
        event Action<AddEatenEventArgs> AddEatenRequested;
        /// <summary>Возникает, когда пользователь запрашивает удаление записи о съеденном.</summary>
        event Action<RemoveEatenEventArgs> RemoveEatenRequested;
        /// <summary>Возникает, когда пользователь запрашивает начало нового дня.</summary>
        event Action ResetDayRequested;

        /// <summary>Отображает актуальный список съеденных продуктов.</summary>
        /// <param name="eaten">Список DTO записей о съеденном.</param>
        void DisplayEaten(List<EatenEntryDto> eaten);
    }
}
