using System;
using System.Collections.Generic;
using System.Text;

namespace CarRacing
{
    public delegate void CarHandler(Car car);
    public abstract class Car
    {
        public string Stamp { get; init; }
        public string Model { get; init; }
        public int Position { get; set; }
        public int CurrentSpeed { get; set; }

        public event CarHandler Finished;
        public Car(string stamp, string model)
        {
            Stamp = stamp;
            Model = model;
            Position = 0;
            CurrentSpeed = 0;
        }

        public abstract void UpdateSpeed();
        public virtual void Move()
        {
            Position += CurrentSpeed;
            if (Position >= 1000)
            {
                Position = 1000;
                OnFinished(); // вызываем событие финиша
            }
        }
        protected virtual void OnFinished()
        {
            Finished?.Invoke(this);
        }
        public virtual string GetInfo() =>
            $"Марка: {Stamp}, модель: {Model}, текущая скорость: {CurrentSpeed} км/ч";

        public virtual string StartMessage() =>
            $"{Stamp} {Model} подъехал к стартовой линии";

        public virtual string RaceMessage() =>
            $"{Stamp} {Model} едет со скоростью {CurrentSpeed} км/ч (позиция {Position})";

        public virtual string FinishMessage() =>
            $"{Stamp} {Model} финишировал!";
    }
}
