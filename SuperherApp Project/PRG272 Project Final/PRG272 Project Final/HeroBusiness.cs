using System;

namespace SuperheroApp
{
    public static class HeroBusiness
    {
       
            // Adds a new hero to the data store.
          
            public static void AddHero(int id, string name, int age, string power, double score)
            {
                try
                {
                    // Validate input parameters
                    if (string.IsNullOrWhiteSpace(name))
                        throw new ArgumentException("Hero name cannot be empty.");
                    if (string.IsNullOrWhiteSpace(power))
                        throw new ArgumentException("Superpower cannot be empty.");
                    if (age < 0)
                        throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative.");
                    if (score < 0 || score > 100)
                        throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");

                    // Determine rank and threat level based on score
                    string rank = score >= 80 ? "A" : score >= 60 ? "B" : "C";
                    string threat = score >= 80 ? "High" : score >= 60 ? "Medium" : "Low";

                    // Create new hero object
                    Hero newHero = new Hero
                    {
                        HeroID = id,
                        Name = name,
                        Age = age,
                        Superpower = power,
                        ExamScore = score,
                        Rank = rank,
                        ThreatLevel = threat
                    };

                    // Add hero to data store
                    HeroData.AddHero(newHero);
                }
                catch (Exception ex)
                {
                    // Log or handle exception as needed
                    throw new ApplicationException("Failed to add hero.", ex);
                }
           }
              // Updates an existing hero in the data store.

            public static void UpdateHero(int id, string name, int age, string power, double score)
            {
                try
                {
                    // Validate input parameters
                    if (string.IsNullOrWhiteSpace(name))
                        throw new ArgumentException("Hero name cannot be empty.");
                    if (string.IsNullOrWhiteSpace(power))
                        throw new ArgumentException("Superpower cannot be empty.");
                    if (age < 0)
                        throw new ArgumentOutOfRangeException(nameof(age), "Age cannot be negative.");
                    if (score < 0 || score > 100)
                        throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");

                    // Determine rank and threat level based on score
                    string rank = score >= 80 ? "A" : score >= 60 ? "B" : "C";
                    string threat = score >= 80 ? "High" : score >= 60 ? "Medium" : "Low";

                    // Create updated hero object
                    Hero updatedHero = new Hero
                    {
                        HeroID = id,
                        Name = name,
                        Age = age,
                        Superpower = power,
                        ExamScore = score,
                        Rank = rank,
                        ThreatLevel = threat
                    };

                    // Update hero in data store
                    HeroData.UpdateHero(updatedHero);
                }
                catch (Exception ex)
                {
                    // Log or handle exception as needed
                    throw new ApplicationException("Failed to update hero.", ex);
                }
            }

          
            // Deletes a hero from the data store by ID.
        
            public static void DeleteHero(int id)
            {
                try
                {
                    // Delete hero from data store
                    HeroData.DeleteHero(id);
                }
                catch (Exception ex)
                {
                    // Log or handle exception as needed
                    throw new ApplicationException("Failed to delete hero.", ex);
                }
            }

           
            // Retrieves all heroes from the data store.
       
            public static System.Collections.Generic.List<Hero> ViewAllHeroes()
            {
                try
                {
                    return HeroData.GetAllHeroes();
                }
                catch (Exception ex)
                {
                    // Log or handle exception as needed
                    throw new ApplicationException("Failed to retrieve heroes.", ex);
                }
            }
        }
    }
