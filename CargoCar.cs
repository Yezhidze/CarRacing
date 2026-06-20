using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CarRacing
{
    public class CargoCar : Car
    {
        public CargoCar(string stamp, string model) : base(stamp, model) { }

        public override void UpdateSpeed()
        {
            Random rnd = new Random();
            CurrentSpeed = rnd.Next(1, 156);
        }
    }
}
