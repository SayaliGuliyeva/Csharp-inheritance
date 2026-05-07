namespace Inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zoo zoo = new Zoo();

            Lion lion = new Lion("Simba", "Lion", 5, true);
            Parrot parrot = new Parrot("Rio", "Parrot", 2, true);
            Elephant elephant = new Elephant("Dumbo", "Elephant", 10, true);

            zoo.AddAnimal(lion);
            zoo.AddAnimal(parrot);
            zoo.AddAnimal(elephant);

            zoo.MakeAllSounds();
            zoo.FeedAllAnimals();
            zoo.DisplayZooInfo();
        }
    }

    public class Animal
    {
        public string name;
        public string species;
        public int age;
        public bool IsHungry;

        public Animal(string name, string species, int age, bool isHungry)
        {
            this.name = name;
            this.species = species;
            this.age = age;
            IsHungry = isHungry;
        }

        public virtual void Feed()
        {
        }
        

        public virtual void MakeSound()
        {
        }

        public virtual void DisplayInfo()
        {

            Console.WriteLine($"Name: {name}, Species: {species}, Age: {age}, Hungry: {IsHungry}");
        }

    }

    public class Lion : Animal
    {
        public Lion(string name, string species, int age, bool isHungry) : base(name, species, age, isHungry)
        {
        }

        public override void Feed()
        {
            IsHungry = false;
        }

        public override void MakeSound()
        {
            Console.WriteLine("ROAR!");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("King of the Jungle");
        }


    }

    class Parrot : Animal
    {
        public Parrot(string name, string species, int age, bool isHungry) : base(name, species, age, isHungry)
        {
        }

        public override void Feed()
        {
            Console.WriteLine("Enjoys seeds and fruits");
            IsHungry = false;
        }
        public override void MakeSound()
        {
            Console.WriteLine("Squawk");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Talkative");
        }

    }

    class Elephant : Animal
    {
        public Elephant(string name, string species, int age, bool isHungry) : base(name, species, age, isHungry)
        {
        }

        public override void Feed()
        {
            Console.WriteLine("Plants (a lot)");
            IsHungry = false;
        }

        public override void MakeSound()
        {
            Console.WriteLine("Trumpet");
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine("Gentle Giant");
        }


    }

    class Zoo
    {
        public List<Animal> animals;
        public Zoo()
        {
            this.animals = new List<Animal>();
        }
        public void AddAnimal(Animal animal)
        {
            animals.Add(animal);
        }

        public void AddAnimal(List<Animal> animals1)
        {
            for (int i = 0; i < animals1.Count; i++)
            {
                animals.Add(animals1[i]);
            }
        }

        public void FeedAllAnimals()
        {
            for (int i = 0; i < animals.Count; i++)
            {
                animals[i].Feed();
            }
        }

        public void MakeAllSounds()
        {
            for (int i = 0; i < animals.Count; i++)
            {
                animals[i].MakeSound();
            }
        }

        public void DisplayZooInfo()
        {
            for (int i = 0; i < animals.Count; i++)
            {
                animals[i].DisplayInfo();
            }
        }
    }
}