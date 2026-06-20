using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CarRacing
{
    public class BusCar : Car
    {
        public BusCar(string stamp, string model) : base(stamp, model) { }

        public override void UpdateSpeed()
        {
            Random rnd = new Random();
            CurrentSpeed = rnd.Next(1, 116);
        }
    }
}
