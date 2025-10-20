namespace SuperheroApp
{
    public static class HeroBusiness
    {
        public static void AddHero(int id, string name, int age, string power, double score)
        {
            string rank = score >= 80 ? "A" : score >= 60 ? "B" : "C";
            string threat = score >= 80 ? "High" : score >= 60 ? "Medium" : "Low";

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
            HeroData.AddHero(newHero);
        }

        public static void UpdateHero(int id, string name, int age, string power, double score)
        {
            string rank = score >= 80 ? "A" : score >= 60 ? "B" : "C";
            string threat = score >= 80 ? "High" : score >= 60 ? "Medium" : "Low";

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
            HeroData.UpdateHero(updatedHero);
        }

        public static void DeleteHero(int id)
        {
            HeroData.DeleteHero(id);
        }

        public static System.Collections.Generic.List<Hero> ViewAllHeroes()
        {
            return HeroData.GetAllHeroes();
        }
    }
}
