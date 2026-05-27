using System;
using System.Collections.Generic;
using System.Linq;

namespace RGR
{
    public class Water { public int X, Y; public Water(int x, int y) { X = x; Y = y; } }
    public class Carrot { public int X, Y; public Carrot(int x, int y) { X = x; Y = y; } }

    public abstract class Animal
    {
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsAlive { get; set; } = true;
        protected static Random rnd = new Random();

        public Animal(int x, int y) { X = x; Y = y; }

        public abstract void Act(Island island);

        protected void RandomMove(Island island)
        {
            int dx = rnd.Next(-1, 2);
            int dy = rnd.Next(-1, 2);
            int newX = X + dx;
            int newY = Y + dy;

            if (newX >= 0 && newX < 20 && newY >= 0 && newY < 20)
            {
                if (!island.Waters.Any(w => w.X == newX && w.Y == newY))
                {
                    X = newX;
                    Y = newY;
                }
            }
        }
    }

    public class Rabbit : Animal
    {
        public Rabbit(int x, int y) : base(x, y) { }

        public override void Act(Island island)
        {
            if (rnd.Next(9) != 8) RandomMove(island);

            // Розмноження
            if (rnd.NextDouble() < 0.2 && island.Animals.Count < 300)
            {
                island.AddBornAnimal(new Rabbit(X, Y));
            }

            // Поїдання моркви
            var carrot = island.Carrots.FirstOrDefault(c => c.X == X && c.Y == Y);
            if (carrot != null)
            {
                island.Carrots.Remove(carrot);
                for (int i = 0; i < 3; i++) island.AddBornAnimal(new Rabbit(X, Y));
            }
        }
    }

    public class SheWolf : Animal
    {
        public double Energy { get; set; } = 1.0;
        private const double MaxEnergy = 3.0;

        public SheWolf(int x, int y) : base(x, y) { }

        public override void Act(Island island)
        {
            var rabbits = island.GetAnimalsNear<Rabbit>(X, Y);
            if (rabbits.Count > 0)
            {
                var target = rabbits[0];
                X = target.X; Y = target.Y;
                target.IsAlive = false;
                Energy += 1.0;
                if (Energy > MaxEnergy) Energy = MaxEnergy;
            }
            else
            {
                RandomMove(island);
                Energy -= 0.1;
            }
            if (Energy <= 0) IsAlive = false;
        }
    }

    public class Wolf : Animal
    {
        public double Energy { get; set; } = 1.0;
        private const double MaxEnergy = 3.0;

        public Wolf(int x, int y) : base(x, y) { }

        public override void Act(Island island)
        {
            var rabbits = island.GetAnimalsNear<Rabbit>(X, Y);
            if (rabbits.Count > 0)
            {
                var target = rabbits[0];
                X = target.X; Y = target.Y;
                target.IsAlive = false;
                Energy += 1.0;
                if (Energy > MaxEnergy) Energy = MaxEnergy;
            }
            else
            {
                var sheWolves = island.GetAnimalsNear<SheWolf>(X, Y);
                if (sheWolves.Count > 0)
                {
                    var target = sheWolves[0];
                    X = target.X; Y = target.Y;
                    if (island.GetAnimalsAt<Rabbit>(X, Y).Count == 0 && island.Animals.Count < 300)
                    {
                        if (rnd.Next(2) == 0) island.AddBornAnimal(new Wolf(X, Y));
                        else island.AddBornAnimal(new SheWolf(X, Y));
                    }
                }
                else
                {
                    RandomMove(island);
                }
                Energy -= 0.1;
            }
            if (Energy <= 0) IsAlive = false;
        }
    }

    public class Island
    {
        public List<Animal> Animals { get; private set; } = new List<Animal>();
        public List<Water> Waters { get; private set; } = new List<Water>();
        public List<Carrot> Carrots { get; private set; } = new List<Carrot>();

        private List<Animal> NewBorns = new List<Animal>();
        private Random rnd = new Random();

        public int SafeZoneRadius = 11;
        private int turnCount = 0;

        public Island()
        {
            for (int i = 0; i < 10; i++) Waters.Add(new Water(rnd.Next(5, 15), rnd.Next(5, 15)));

            for (int i = 0; i < 40; i++) Animals.Add(new Rabbit(rnd.Next(20), rnd.Next(20)));
            for (int i = 0; i < 4; i++) Animals.Add(new Wolf(rnd.Next(20), rnd.Next(20)));
            for (int i = 0; i < 4; i++) Animals.Add(new SheWolf(rnd.Next(20), rnd.Next(20)));
        }

        public void MakeTurn()
        {
            turnCount++;

            // Звуження зони
            if (turnCount % 50 == 0 && SafeZoneRadius > 2) SafeZoneRadius--;

            // Синя зона поглинає моркву! Якщо морква опинилася за зоною - вона зникає.
            Carrots.RemoveAll(c => Math.Abs(c.X - 10) >= SafeZoneRadius || Math.Abs(c.Y - 10) >= SafeZoneRadius);

            // Спавн нової моркви в безпечній зоні
            if (rnd.Next(10) == 0 && Carrots.Count < 5)
            {
                int limit = SafeZoneRadius - 1;
                if (limit > 0)
                {
                    int cx = 10 + rnd.Next(-limit, limit + 1);
                    int cy = 10 + rnd.Next(-limit, limit + 1);

                    // Захист від виходу за межі масиву
                    if (cx < 0) cx = 0; if (cx > 19) cx = 19;
                    if (cy < 0) cy = 0; if (cy > 19) cy = 19;

                    // Спавнимо тільки якщо там немає озера
                    if (!Waters.Any(w => w.X == cx && w.Y == cy))
                    {
                        Carrots.Add(new Carrot(cx, cy));
                    }
                }
            }

            foreach (var animal in Animals)
            {
                if (animal.IsAlive) animal.Act(this);

                // Тварини вмирають за зоною
                if (Math.Abs(animal.X - 10) >= SafeZoneRadius || Math.Abs(animal.Y - 10) >= SafeZoneRadius)
                {
                    animal.IsAlive = false;
                }
            }

            Animals.AddRange(NewBorns);
            NewBorns.Clear();
            Animals.RemoveAll(a => !a.IsAlive);
        }

        public void AddBornAnimal(Animal a) => NewBorns.Add(a);

        public void ClearAnimals()
        {
            Animals.Clear();
            NewBorns.Clear();
        }

        public List<T> GetAnimalsNear<T>(int x, int y) where T : Animal
        {
            return Animals.OfType<T>().Where(a => a.IsAlive && Math.Abs(a.X - x) <= 1 && Math.Abs(a.Y - y) <= 1 && !(a.X == x && a.Y == y)).ToList();
        }
        public List<T> GetAnimalsAt<T>(int x, int y) where T : Animal
        {
            return Animals.OfType<T>().Where(a => a.IsAlive && a.X == x && a.Y == y).ToList();
        }
    }
}