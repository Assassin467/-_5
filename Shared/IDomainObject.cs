using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Определяет общий контракт доменных объектов, имеющих идентификатор.</summary>
    public interface IDomainObject
    {
        /// <summary>Получает или задаёт уникальный идентификатор объекта.</summary>
        int Id { get; set; }
    }
}
