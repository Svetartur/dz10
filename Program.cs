using System;

namespace dz10
{
    internal class Program
    {
        static IEnumerable<T> FilterByTwoCriteria<T>(IEnumerable<T> collection, Predicate<T> p1, Predicate<T> p2)
        {
            List<T> result = new List<T>();

            foreach (var x in collection)
            {
                if (p1(x) && p2(x))
                    result.Add(x);
            }

            return result;
        }
        static void Main(string[] args)
        {
            var numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            var Num = FilterByTwoCriteria(numbers, n => n > 3, n => n % 2 == 0);
            Console.WriteLine("Filtered numbers: " + string.Join(", ", Num));

            var words = new List<string> { "apple", "banana", "cherry", "date", "fig" };
            var Words = FilterByTwoCriteria(words, w => w.Length > 4, w => w.Contains('a'));
            Console.WriteLine("Filtered words: " + string.Join(", ", Words));

            var people = new List<Person>
            {
            new Person("Alice", 25),
            new Person("Bob", 30),
            new Person("Charlie", 20),
            new Person("Diana", 35)
            };
            var People = FilterByTwoCriteria(people, p => p.Age > 20, p => p.Name.StartsWith("A") || p.Name.StartsWith("D"));
            Console.WriteLine("Filtered people: " + string.Join(", ", People.Select(p => p.Name)));

            //dz3

            Apartment a1 = new Apartment();
            a1.AddResident("Іван");
            a1.AddResident("Марія");

            Apartment a2 = new Apartment();
            a2.AddResident("Олег");

            Building b = new Building();a
            b.AddApartment(a1);
            b.AddApartment(a2);

            foreach (var apartment in b)
            {
                Console.WriteLine("Квартира:");
                foreach (var resident in apartment)
                    Console.WriteLine(resident);
            }
        }
    }
}
