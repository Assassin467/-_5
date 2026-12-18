using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Model
{
    public class UserProfile : IDomainObject
    {
        public int Id { get; set; }
        public double WeightKg { get; set; }
        public double HeightCm { get; set; }
        public int Age { get; set; }
        public bool IsMale { get; set; }
        public int ActivityLevel { get; set; }
        public int Goal { get; set; }

        
        public double DailyCalorieNorm { get; set; }
        public double DailyProteinNorm { get; set; }
        public double DailyFatNorm { get; set; }
        public double DailyCarbsNorm { get; set; }

        public UserProfile() { }

        public UserProfile(double weightKg, double heightCm, int age, bool isMale,
                           int activityLevel, int goal,
                           double cal, double p, double f, double c)
        {
            WeightKg = weightKg;
            HeightCm = heightCm;
            Age = age;
            IsMale = isMale;
            ActivityLevel = activityLevel;
            Goal = goal;
            DailyCalorieNorm = cal;
            DailyProteinNorm = p;
            DailyFatNorm = f;
            DailyCarbsNorm = c;
        }
    }
}