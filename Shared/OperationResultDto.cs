using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Передаёт результат выполнения операции бизнес-логики.</summary>
    public sealed class OperationResultDto
    {
        /// <summary>Получает признак успешного выполнения операции.</summary>
        public bool IsSuccess { get; private set; }
        /// <summary>Получает текст ошибки либо null при успехе.</summary>
        public string Error { get; private set; }

        /// <summary>Создаёт результат выполнения операции.</summary>
        /// <param name="isSuccess">Признак успешного выполнения.</param>
        /// <param name="error">Описание ошибки; null, если операция успешна.</param>
        public OperationResultDto(bool isSuccess, string error)
        {
            IsSuccess = isSuccess;
            Error = error;
        }
    }
}
