using System;
using System.Collections.Generic;
using System.Text;

namespace CarRacing
{
    public delegate void RaceFinishedHandler(Car winner);
    public class Race
    {
        private List<Car> participants = new List<Car>();
        private bool isFinished = false;
        private Car winner = null;

        public event RaceFinishedHandler RaceFinished;

        public void AddParticipant(Car car)
        {
            participants.Add(car);
            car.Finished += OnCarFinished;
        }

        public void Start()
        {
            Console.WriteLine("\n===== СТАРТ ГОНКИ =====");
            foreach (var car in participants)
                Console.WriteLine(car.StartMessage());

            while (!isFinished)
            {
                foreach (var car in participants)
                {
                    car.UpdateSpeed();   
                    car.Move();          
                    Console.WriteLine(car.RaceMessage());
                }
                Console.WriteLine();
                Thread.Sleep(500);
            }

            if (winner != null)
            {
                Console.WriteLine($"\nПОБЕДИТЕЛЬ: {winner.Stamp} {winner.Model}!");
                RaceFinished?.Invoke(winner);
            }
        }

        private void OnCarFinished(Car car)
        {
            if (!isFinished)
            {
                isFinished = true;
                winner = car;
                Console.WriteLine(car.FinishMessage());
            }
        }
    }
}
