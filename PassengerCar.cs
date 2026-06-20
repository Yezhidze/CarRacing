using System;
using System.Collections.Generic;
using System.Text;

namespace CarRacing
{
    public class PassengerCar : Car
    {
        
        public PassengerCar(string stamp, string model) : base(stamp, model) {}

        public override void UpdateSpeed()
        {
            Random rnd = new Random();
            CurrentSpeed = rnd.Next(1, 181);
        }
    }
}

