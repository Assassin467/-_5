using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class ProfileService
    {
        private readonly IUnitOfWork<Product, EatenEntry, UserProfile> _unitOfWork;

        public double DailyCalorieNorm { get; private set; } = 2000;
        public double DailyProteinNorm { get; private set; } = 100;
        public double DailyFatNorm { get; private set; } = 70;
        public double DailyCarbsNorm { get; private set; } = 250;
        public ProfileService(IUnitOfWork<Product, EatenEntry, UserProfile> unitOfWork)
        {
            if (unitOfWork == null)
                throw new ArgumentNullException(nameof(unitOfWork));
            _unitOfWork = unitOfWork;
        }
        /// <summary>Устанавливает дневную норму калорий.</summary>
        private void SetDailyNorm(double cal, double p, double f, double c)
        {
            DailyCalorieNorm = cal;
            DailyProteinNorm = p;
            DailyFatNorm = f;
            DailyCarbsNorm = c;
        }
        /// <summary>Загружает профиль из БД при старте.</summary>
        public bool LoadProfileIfExists()
        {
            var profile = _unitOfWork.UserProfiles.ReadAll().FirstOrDefault();
            if (profile != null)
            {
                SetDailyNorm(profile.DailyCalorieNorm, profile.DailyProteinNorm, profile.DailyFatNorm, profile.DailyCarbsNorm);
                return true;
            }
            return false;
        }
        /// <summary>
        /// Рассчитывает норму через UserStats и сохраняет профиль в БД.
        /// </summary>
        public (bool success, string error) SetUserProfile(double weight, double height, int age, bool isMale, int activityLevel, int goal)
        {
            try
            {
                var stats = new UserStats(weight, height, age, isMale, activityLevel, goal);
                double cal = stats.CalculateCalorieNorm();
                var (p, f, c) = stats.CalculateNormPFC();

                var newProfile = new UserProfile(weight, height, age, isMale, activityLevel, goal, cal, p, f, c);

                var existing = _unitOfWork.UserProfiles.ReadAll().FirstOrDefault();
                if (existing != null)
                {
                    newProfile.Id = existing.Id;
                    _unitOfWork.UserProfiles.Update(newProfile);
                }
                else
                {
                    _unitOfWork.UserProfiles.Create(newProfile);
                }

                SetDailyNorm(cal, p, f, c);
                return (true, null);
            }
            catch (ArgumentException ex)
            {
                return (false, ex.Message);
            }
        }
        /// <summary>
        /// Получение профиля
        /// </summary>
        public UserProfile GetProfile()
        {
            return _unitOfWork.UserProfiles.ReadAll().FirstOrDefault();
        }
    }
}
