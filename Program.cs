namespace routeTaskAdvanced1
{
    using System;
    using System.Collections.Generic;
    using System.Threading;

    #region Q2: Container<T>
    public class Container<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public T Get(int index)
        {
            return items[index];
        }
    }
    #endregion

    #region Q3: Pair<TKey, TValue>
    public class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public override string ToString()
        {
            return Key + " => " + Value;
        }
    }
    #endregion

    #region Q4 & Q5: Generic Methods
    public static class GenericMethods
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];
            for (int i = 1; i < items.Length; i++)
            {
                if (items[i].CompareTo(max) > 0)
                    max = items[i];
            }
            return max;
        }
    }
    #endregion

    #region Q6: IRepository<T>
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int index);
        IEnumerable<T> GetAll();
        bool Remove(T item);
    }

    public class InMemoryRepository<T> : IRepository<T>
    {
        private List<T> items = new List<T>();

        public void Add(T item) { items.Add(item); }
        public T Get(int index) { return items[index]; }
        public IEnumerable<T> GetAll() { return items; }
        public bool Remove(T item) { return items.Remove(item); }
    }
    #endregion

    #region Q7: struct constraint
    public class NumberBox<T> where T : struct
    {
        public T Value { get; set; }
        public T? AsNullable()
        {
            return Value;
        }
    }
    #endregion

    #region Q8: class constraint
    public static class ClassConstraintDemo
    {
        public static bool IsNull<T>(T item) where T : class
        {
            return item == null;   
        }
    }
    #endregion

    #region Q9: new() constraint
    public static class NewConstraintDemo
    {
        public static T Create<T>() where T : new()
        {
            return new T();
        }
    }
    #endregion

    #region Q10: interface constraint
    public interface IPrintable
    {
        void Print();
    }

    public class Book : IPrintable
    {
        public string Title = "Unknown";

        public void Print()
        {
            Console.WriteLine("Book: " + Title);
        }
    }

    public static class InterfaceConstraintDemo
    {
        public static void PrintAll<T>(List<T> items) where T : IPrintable
        {
            foreach (T item in items)
                item.Print();
        }
    }
    #endregion

    #region Q11: base class constraint
    public class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("Some sound");
        }
    }

    public class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("Woof");
        }
    }

    public class AnimalShelter<T> where T : Animal
    {
        private List<T> animals = new List<T>();

        public void Add(T animal) { animals.Add(animal); }

        public void MakeAllSpeak()
        {
            foreach (T a in animals)
                a.Speak();   
        }
    }
    #endregion

    #region Q12: multiple constraints
    public class SmartRepo<T> where T : class, IPrintable, new()
    {
        public T CreateAndPrint()
        {
            T item = new T();   
            item.Print();       
            return item;
        }
    }
    #endregion

    #region Q13 & Q14: default + SafeList<T>
    public class SafeList<T>
    {
        private List<T> items = new List<T>();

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

    #region Q15: Covariance (out)
    public interface IProducer<out T>
    {
        T Produce();
    }

    public class DogProducer : IProducer<Dog>
    {
        public Dog Produce() { return new Dog(); }
    }
    #endregion

    #region Q16: Contravariance (in)
    public interface IAnimalPrinter<in T>
    {
        void PrintAnimal(T item);
    }

    public class GeneralAnimalPrinter : IAnimalPrinter<Animal>
    {
        public void PrintAnimal(Animal item)
        {
            Console.WriteLine("Printing an animal of type: " + item.GetType().Name);
        }
    }
    #endregion

    #region Q18: static members in generic types
    public class Counter<T>
    {
        public static int Count;

        public Counter()
        {
            Count++;
        }
    }
    #endregion

    #region Q19: inheriting from a generic class
    public class BaseBox<T>
    {
        public T Value { get; set; }
    }


    public class IntBox : BaseBox<int> { }

    public class SmartBox<T> : BaseBox<T> { }
    public class StructBox<T> : BaseBox<T> where T : struct { }
    #endregion

    #region Q20: Cache<TKey, TValue>
    public class Cache<TKey, TValue> where TKey : notnull
    {
        private class CacheItem
        {
            public TValue Value;
            public DateTime? ExpiresAt;

            public CacheItem(TValue value, DateTime? expiresAt)
            {
                Value = value;
                ExpiresAt = expiresAt;
            }
        }

        private Dictionary<TKey, CacheItem> items = new Dictionary<TKey, CacheItem>();

        private bool IsExpired(CacheItem item)
        {
            return item.ExpiresAt.HasValue && DateTime.UtcNow >= item.ExpiresAt.Value;
        }

        public void Add(TKey key, TValue value, TimeSpan? expiration = null)
        {
            DateTime? expiresAt = null;
            if (expiration.HasValue)
                expiresAt = DateTime.UtcNow + expiration.Value;

            items[key] = new CacheItem(value, expiresAt);  
        }

        public TValue Get(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem item))
                return default;

            if (IsExpired(item))
            {
                items.Remove(key);
                return default;
            }

            return item.Value;
        }

        public bool Contains(TKey key)
        {
            if (!items.TryGetValue(key, out CacheItem item))
                return false;

            if (IsExpired(item))
            {
                items.Remove(key);
                return false;
            }

            return true;
        }

        public bool Remove(TKey key)
        {
            return items.Remove(key);
        }
    }
    #endregion

    class Program
    {
        static void Main()
        {
            #region Q2 Demo
            Console.WriteLine("--- Q2 ---");
            Container<string> names = new Container<string>();
            names.Add("Ali");
            names.Add("Omar");
            Console.WriteLine(names.Get(1));              
            #endregion

            #region Q3 Demo
            Console.WriteLine("--- Q3 ---");
            Pair<string, int> pair = new Pair<string, int>("Age", 20);
            Console.WriteLine(pair);                     
            #endregion

            #region Q4 Demo
            Console.WriteLine("--- Q4 ---");
            int x = 1, y = 2;
            GenericMethods.Swap(ref x, ref y);
            Console.WriteLine(x + " " + y);               
            #endregion

            #region Q5 Demo
            Console.WriteLine("--- Q5 ---");
            Console.WriteLine(GenericMethods.FindMax(new int[] { 3, 9, 4 }));            
            Console.WriteLine(GenericMethods.FindMax(new string[] { "a", "z", "m" }));  
            #endregion

            #region Q6 Demo
            Console.WriteLine("--- Q6 ---");
            IRepository<string> repo = new InMemoryRepository<string>();
            repo.Add("Clean Code");
            repo.Add("Refactoring");
            foreach (string s in repo.GetAll())
                Console.WriteLine(s);
            #endregion

            #region Q7 Demo
            Console.WriteLine("--- Q7 ---");
            NumberBox<int> box = new NumberBox<int>();
            box.Value = 5;
            Console.WriteLine(box.AsNullable());          // 5
            #endregion

            #region Q8 Demo
            Console.WriteLine("--- Q8 ---");
            Console.WriteLine(ClassConstraintDemo.IsNull<string>(null));   // True
            #endregion

            #region Q9 Demo
            Console.WriteLine("--- Q9 ---");
            List<int> created = NewConstraintDemo.Create<List<int>>();
            Console.WriteLine(created.Count);             // 0
            #endregion

            #region Q10 Demo
            Console.WriteLine("--- Q10 ---");
            List<Book> books = new List<Book>
        {
            new Book { Title = "Clean Code" },
            new Book { Title = "Refactoring" }
        };
            InterfaceConstraintDemo.PrintAll(books);
            #endregion

            #region Q11 Demo
            Console.WriteLine("--- Q11 ---");
            AnimalShelter<Dog> shelter = new AnimalShelter<Dog>();
            shelter.Add(new Dog());
            shelter.MakeAllSpeak();                       // Woof
            #endregion

            #region Q12 Demo
            Console.WriteLine("--- Q12 ---");
            SmartRepo<Book> smartRepo = new SmartRepo<Book>();
            smartRepo.CreateAndPrint();                   // Book: Unknown
            #endregion

            #region Q13 & Q14 Demo
            Console.WriteLine("--- Q13 & Q14 ---");
            SafeList<int> numbers = new SafeList<int>();
            numbers.Add(10);
            Console.WriteLine(numbers.Get(0));            // 10
            Console.WriteLine(numbers.Get(5));            // 0 (default)

            SafeList<string> words = new SafeList<string>();
            Console.WriteLine(words.Get(3) == null);      
            #endregion

            #region Q15 Demo
            Console.WriteLine("--- Q15 ---");
            IProducer<Animal> producer = new DogProducer();   
            Animal a = producer.Produce();
            a.Speak();                                    
            #endregion

            #region Q16 Demo
            Console.WriteLine("--- Q16 ---");
            IAnimalPrinter<Dog> printer = new GeneralAnimalPrinter(); 
            printer.PrintAnimal(new Dog());
            #endregion

            #region Q18 Demo
            Console.WriteLine("--- Q18 ---");
            new Counter<int>();
            new Counter<int>();
            new Counter<string>();
            Console.WriteLine(Counter<int>.Count);        
            Console.WriteLine(Counter<string>.Count);     
            #endregion

            #region Q19 Demo
            Console.WriteLine("--- Q19 ---");
            IntBox intBox = new IntBox { Value = 7 };
            SmartBox<string> smartBox = new SmartBox<string> { Value = "Hi" };
            StructBox<double> structBox = new StructBox<double> { Value = 2.5 };
            Console.WriteLine(intBox.Value + " " + smartBox.Value + " " + structBox.Value);
            #endregion

            #region Q20 Demo
            Console.WriteLine("--- Q20 ---");
            Cache<string, string> cache = new Cache<string, string>();
            cache.Add("user", "Ahmed", TimeSpan.FromSeconds(2));
            cache.Add("city", "Cairo");                 

            Console.WriteLine(cache.Contains("user"));    
            Console.WriteLine(cache.Get("user"));         

            Thread.Sleep(2500);                        
            Console.WriteLine(cache.Contains("user"));   
            Console.WriteLine(cache.Get("user") == null); 
            Console.WriteLine(cache.Get("city"));         

            cache.Remove("city");
            Console.WriteLine(cache.Contains("city"));    
            #endregion
        }
    }
}
