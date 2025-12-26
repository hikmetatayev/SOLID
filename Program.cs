using System;

namespace SolidCarExample
{
       abstract class Car
    {
        protected IEngine engine;

        public Car(IEngine engine)
        {
            this.engine = engine;
        }

        public void Start()
        {
            engine.Start();
        }

        public abstract void Drive();
    }
    // SportsCar və FamilyCar rahatlıqla Car yerinə istifadə olunur
    class SportsCar : Car
    {
        public SportsCar(IEngine engine) : base(engine) { }

        public override void Drive()
        {
            Console.WriteLine("Sports car is driving fast");
        }
    }

    class FamilyCar : Car
    {
        public FamilyCar(IEngine engine) : base(engine) { }

        public override void Drive()
        {
            Console.WriteLine("Family car is driving safely");
        }
    }
    // Car konkret engine-lərə yox, abstraksiyaya bağlıdır
    interface IEngine
    {
        void Start();
    }

    // Yeni engine əlavə olunur, mövcud kod dəyişmir
    class PetrolEngine : IEngine
    {
        public void Start()
        {
            Console.WriteLine("Petrol engine started");
        }
    }

    class ElectricEngine : IEngine
    {
        public void Start()
        {
            Console.WriteLine("Electric engine started");
        }
    }

    interface IDrivable
    {
        void Drive();
    }

    interface IFlyable
    {
        void Fly();
    }

    class FlyingCar : IDrivable, IFlyable
    {
        public void Drive()
        {
            Console.WriteLine("Flying car driving");
        }

        public void Fly()
        {
            Console.WriteLine("Flying car flying");
        }
    }

    // Bu class yalnız database/save işinə baxır
    class CarRepository
    {
        public void Save(Car car)
        {
            Console.WriteLine("Car saved to database");
        }
    }
}
