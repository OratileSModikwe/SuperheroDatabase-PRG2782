using System.Collections.Generic;
using System.Linq;

namespace SuperheroApp
{
    public static class HeroData
    {
        private static List<Hero> heroes = new List<Hero>();

        public static List<Hero> GetAllHeroes()
        {
            return heroes.ToList();
        }

        public static void AddHero(Hero hero)
        {
            heroes.Add(hero);
        }

        public static void UpdateHero(Hero updatedHero)
        {
            var hero = heroes.FirstOrDefault(h => h.HeroID == updatedHero.HeroID);
            if (hero != null)
            {
                hero.Name = updatedHero.Name;
                hero.Age = updatedHero.Age;
                hero.Superpower = updatedHero.Superpower;
                hero.ExamScore = updatedHero.ExamScore;
                hero.Rank = updatedHero.Rank;
                hero.ThreatLevel = updatedHero.ThreatLevel;
            }
        }

        public static void DeleteHero(int heroId)
        {
            heroes.RemoveAll(h => h.HeroID == heroId);
        }
    }
}
