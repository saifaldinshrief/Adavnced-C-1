namespace Adavnced_C__1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using FileSystemInfo;
            using System.Collections.Generic;

namespace GenericsQuestions
    {
        #region Q6 - IRepository<T>
        public interface IRepository<T>
        {
            void Add(T item);
            T Get(int id);
            void Remove(T item);
        }
        #endregion

        #region Q10 - Interface Constraint Support
        public interface IPrintable
        {
            void Print();
        }
        #endregion

        #region Q11 - Base Class Constraint Support
        public class Person
        {
            public string Name { get; set; }
        }
        #endregion

        #region Q1 - Generic Class Explanation
        /*
         Generic Class:
         A class that can work with different data types.

         Benefits:
         1. Code Reusability
         2. Type Safety
         3. Better Performance
         4. No Casting Required
        */
        #endregion

        #region Q2 - Container<T>
        public class Container<T>
        {
            private T _value;

            public void Add(T value)
            {
                _value = value;
            }

            public T Get()
            {
                return _value;
            }
        }
        #endregion

        #region Q3 - Pair<TKey, TValue>
        public class Pair<TKey, TValue>
        {
            public TKey Key { get; set; }
            public TValue Value { get; set; }

            public Pair(TKey key, TValue value)
            {
                Key = key;
                Value = value;
            }
        }
        #endregion

        #region Q4 - Generic Swap<T> Method
        public static class SwapHelper
        {
            public static void Swap<T>(ref T a, ref T b)
            {
                T temp = a;
                a = b;
                b = temp;
            }
        }
        #endregion

        #region Q5 - FindMax<T>
        public static class MaxHelper
        {
            public static T FindMax<T>(T a, T b)
                where T : IComparable<T>
            {
                return a.CompareTo(b) > 0 ? a : b;
            }
        }
        #endregion

        #region Q7 - Struct Constraint
        public class NumberContainer<T>
            where T : struct
        {
            public T Value { get; set; }
        }
        #endregion

        #region Q8 - Class Constraint
        public class ReferenceContainer<T>
            where T : class
        {
            public T Data { get; set; }
        }
        #endregion

        #region Q9 - new() Constraint
        public class Factory<T>
            where T : new()
        {
            public T Create()
            {
                return new T();
            }
        }
        #endregion

        #region Q10 - Interface Constraint
        public class PrintableManager<T>
            where T : IPrintable
        {
            public void Print(T item)
            {
                item.Print();
            }
        }
        #endregion

        #region Q11 - Base Class Constraint
        public class Repository<T>
            where T : Person
        {
            public void Save(T person)
            {
                Console.WriteLine(person.Name);
            }
        }
        #endregion

        #region Q12 - Multiple Constraints
        public class Service<T>
            where T : Person, IPrintable, new()
        {
            public T Create()
            {
                return new T();
            }
        }
        #endregion

        #region Q13 - default Keyword
        /*
          default returns the default value of a type.

          int      => 0
          double   => 0.0
          bool     => false
          string   => null
          class    => null

          Example:
          T value = default;
        */
        #endregion

        #region Q14 - SafeList<T>
        public class SafeList<T>
        {
            private readonly List<T> items = new();

            public void Add(T item)
            {
                items.Add(item);
            }

            public T Get(int index)
            {
                if (index < 0 || index >= items.Count)
                    return default;

                return items[index];
            }
        }
        #endregion

        #region Q15 - Covariance (out)
        /*
          Covariance allows assigning a more derived type
          to a less derived type.

          Example:

          IEnumerable<string> names = new List<string>();
          IEnumerable<object> objects = names;
        */

        public interface IProducer<out T>
        {
            T Get();
        }
        #endregion

        #region Q16 - Contravariance (in)
        /*
          Contravariance allows assigning a less derived type
          to a more derived type.
        */

        public interface IConsumer<in T>
        {
            void Consume(T item);
        }
        #endregion

        #region Q17 - Covariance vs Contravariance
        /*
          Covariance:
          - Uses out
          - Used with Return Types

          Contravariance:
          - Uses in
          - Used with Input Parameters
        */
        #endregion

        #region Q18 - Static Members in Generic Types
        public class Counter<T>
        {
            public static int Count;
        }
        #endregion

        #region Q19 - Inheriting from Generic Class
        public class BaseRepository<T>
        {
            public void Add(T item)
            {
            }
        }

        public class User
        {
        }

        public class UserRepository : BaseRepository<User>
        {
        }
        #endregion

        #region Q20 - Generic Cache<TKey, TValue>

        public class CacheItem<TValue>
        {
            public TValue Value { get; set; }
            public DateTime ExpirationTime { get; set; }
        }

        public class Cache<TKey, TValue>
        {
            private readonly Dictionary<TKey, CacheItem<TValue>> cache
                = new();

            public void Add(TKey key, TValue value, TimeSpan duration)
            {
                cache[key] = new CacheItem<TValue>
                {
                    Value = value,
                    ExpirationTime = DateTime.Now.Add(duration)
                };
            }

            public TValue Get(TKey key)
            {
                if (!cache.ContainsKey(key))
                    return default;

                var item = cache[key];

                if (DateTime.Now > item.ExpirationTime)
                {
                    cache.Remove(key);
                    return default;
                }

                return item.Value;
            }

            public bool Remove(TKey key)
            {
                return cache.Remove(key);
            }

            public bool Contains(TKey key)
            {
                if (!cache.ContainsKey(key))
                    return false;

                return DateTime.Now <= cache[key].ExpirationTime;
            }
        }

        #endregion

        class Program
        {
            static void Main()
            {
                // Q2
                Container<int> container = new();
                container.Add(100);
                Console.WriteLine(container.Get());

                // Q3
                Pair<int, string> pair = new(1, "Ahmed");

                // Q4
                int x = 10, y = 20;
                SwapHelper.Swap(ref x, ref y);

                // Q5
                Console.WriteLine(MaxHelper.FindMax(10, 50));

                // Q14
                SafeList<string> list = new();
                list.Add("Ali");
                Console.WriteLine(list.Get(0));
                Console.WriteLine(list.Get(5));

                // Q20
                Cache<int, string> cache = new();
                cache.Add(1, "Hello", TimeSpan.FromMinutes(5));

                Console.WriteLine(cache.Get(1));
                Console.WriteLine(cache.Contains(1));

            }
        }
    }
}
    }
}
