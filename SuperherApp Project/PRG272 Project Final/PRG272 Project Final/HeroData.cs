using System;
using System.Collections.Generic;
using System.Linq;

namespace SuperheroApp
{

    // Provides data access operations for Hero entities.
   
    public static class HeroData
    {
        // Internal list storing all heroes.
        
        private static List<Hero> heroes = new List<Hero>();

        // Retrieves a copy of all heroes.
      
        public static List<Hero> GetAllHeroes()
        {
            try
            {
                // Return a copy to prevent external modification
                return heroes.ToList();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to retrieve heroes.", ex);
            }
        }

      // Adds a new hero to the internal list.
      
        public static void AddHero(Hero hero)
        {
            try
            {
                if (hero == null)
                    throw new ArgumentNullException(nameof(hero), "Hero cannot be null.");

                // Check for duplicate HeroID
                if (heroes.Any(h => h.HeroID == hero.HeroID))
                    throw new ArgumentException("A hero with the same ID already exists.");

                heroes.Add(hero);
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to add hero.", ex);
            }
        }

        
        // Updates an existing hero in the internal list.
      
        public static void UpdateHero(Hero updatedHero)
        {
            try
            {
                if (updatedHero == null)
                    throw new ArgumentNullException(nameof(updatedHero), "Updated hero cannot be null.");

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
                else
                {
                    throw new KeyNotFoundException("Hero not found for update.");
                }
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to update hero.", ex);
            }
        }

        // Deletes a hero from the internal list by ID.
   
        public static void DeleteHero(int heroId)
        {
            try
            {
                int removedCount = heroes.RemoveAll(h => h.HeroID == heroId);
                if (removedCount == 0)
                    throw new KeyNotFoundException("Hero not found for deletion.");
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Failed to delete hero.", ex);
            }
        }
    }
}
