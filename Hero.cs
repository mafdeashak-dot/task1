using System.Collections;

namespace HeroApp
{
    class Hero
    {
        public string Name;
        public int Level;

        public Hero(string name, int level)
        {
            Name = name;
            Level = level;
        }
    }

    class Squad<T> : IEnumerable<T>
    {
        private List<T> list = new List<T>();

        public void Add(T item)
        {
            list.Add(item);
        }

        public IEnumerator<T> GetEnumerator()
        {
            return list.GetEnumerator();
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
            squad.Add(new Hero("Superman", 90));
            squad.Add(new Hero("Flash", 40));

            Console.WriteLine("Heroes Level > 50:");
            foreach (var hero in squad)
            {
                if (hero.Level > 50)
                {
                    Console.WriteLine(hero.Name);
                }
            }


            Hero found = null;

            foreach (var hero in squad)
            {
                Func<Hero, bool> check = delegate (Hero h)
                {
                    return h.Name == "Batman";
                };

                if (check(hero))
                {
                    found = hero;
                    break;
                }
            }

            if (found != null)
                Console.WriteLine("Found: " + found.Name);
            else
                Console.WriteLine("Not Found");
        }
    }
}