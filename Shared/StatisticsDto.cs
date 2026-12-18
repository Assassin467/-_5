using System;
using System.Collections.Generic;

namespace Shared
{
    /// <summary>Передаёт полную статистику питания за текущий день.</summary>
    public sealed class StatisticsDto : NotifyDto
    {
        private NutritionDto _consumed;
        private NutritionDto _dailyNorm;
        private NutritionDto _remaining;
        private List<EatenGroupDto> _groups;
        /// <summary>Получает или задаёт фактически съеденное КБЖУ.</summary>
        public NutritionDto Consumed
        {
            get { return _consumed; }
            set { SetProperty(ref _consumed, value); }
        }
        /// <summary>Получает или задаёт установленную дневную норму КБЖУ.</summary>
        public NutritionDto DailyNorm
        {
            get { return _dailyNorm; }
            set { SetProperty(ref _dailyNorm, value); }
        }
        /// <summary>Получает или задаёт остаток до дневной нормы КБЖУ.</summary>
        public NutritionDto Remaining
        {
            get { return _remaining; }
            set { SetProperty(ref _remaining, value); }
        }
        /// <summary>Получает или задаёт список сгруппированного съеденного.</summary>
        public List<EatenGroupDto> Groups
        {
            get { return _groups; }
            set { SetProperty(ref _groups, value ?? new List<EatenGroupDto>()); }
        }
        /// <summary>Создаёт DTO статистики за день.</summary>
        public StatisticsDto(NutritionDto consumed, NutritionDto dailyNorm, NutritionDto remaining, List<EatenGroupDto> groups)
        { _consumed = consumed; _dailyNorm = dailyNorm; _remaining = remaining; _groups = groups ?? new List<EatenGroupDto>(); }
    }
}
