using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Контракт представления для просмотра и изменения профиля.</summary>
    public interface IProfileView : IView
    {
        /// <summary>Возникает, когда пользователь подтверждает сохранение профиля.</summary>
        event Action<ProfileEventArgs> SaveProfileRequested;

        /// <summary>Отображает сведения о текущем профиле.</summary>
        /// <param name="profile">DTO профиля либо null, если профиль ещё не создан.</param>
        void DisplayProfile(ProfileDto profile);

        /// <summary>Отображает результат сохранения профиля.</summary>
        /// <param name="result">Результат операции сохранения.</param>
        /// <param name="updatedProfile">Обновлённый профиль при успехе; иначе null.</param>
        void DisplaySaveResult(OperationResultDto result, ProfileDto updatedProfile);
    }
}
