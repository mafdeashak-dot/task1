using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace HeroSquadManager
{
    class Hero
    {
        public string Name { get; set; }
        public int Level { get; set; }

        public Hero(string name, int level)
        {
            Name = name;
            Level = level;
        }
    }

    class Squad<T> : IEnumerable<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    class Program
    {
        static void Main()
        {
            Squad<Hero> squad = new Squad<Hero>();

            squad.Add(new Hero("Batman", 70));
            squad.Add(new Hero("Superman", 95));

            var strongHeroes = squad.Where(h => h.Level > 50);

            Console.WriteLine("Heroes with Level > 50:");
            foreach (var hero in strongHeroes)
            {
                Console.WriteLine($"{hero.Name} - {hero.Level}");
            }


            var foundHero = squad.FirstOrDefault(delegate (Hero h)
            {
                return h.Name == "Batman";
            });

            if (foundHero != null)
                Console.WriteLine($"Found Hero: {foundHero.Name} - {foundHero.Level}");
            else
                Console.WriteLine("Hero not found");
        }
    }

}
