using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>Содержит данные, введённые пользователем в форме профиля.</summary>
    public sealed class ProfileEventArgs : EventArgs
    {
        /// <summary>Получает DTO с введёнными данными профиля.</summary>
        public ProfileDto Profile { get; private set; }

        /// <summary>Создаёт аргументы события сохранения профиля.</summary>
        /// <param name="profile">Данные профиля пользователя.</param>
        public ProfileEventArgs(ProfileDto profile)
        {
            Profile = profile ?? throw new ArgumentNullException(nameof(profile));
        }
    }
}
