using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Содержит индекс записи для события удаления съеденного.</summary>
    public sealed class RemoveEatenEventArgs : EventArgs
    {
        /// <summary>Получает индекс удаляемой записи в отображаемом списке.</summary>
        public int Index { get; private set; }

        /// <summary>Создаёт аргументы события удаления записи.</summary>
        /// <param name="index">Индекс удаляемой записи.</param>
        public RemoveEatenEventArgs(int index)
        {
            Index = index;
        }
    }
}
