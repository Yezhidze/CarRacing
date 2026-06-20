using CarRacing;

SportCar ferrari = new SportCar("Ferrari", "SF90");
PassengerCar reno = new PassengerCar("Renault", "Logan");
CargoCar fiat = new CargoCar("Fiat", "Ducato");
BusCar gazel = new BusCar("ГАЗель", "City");

Console.WriteLine(ferrari.GetInfo());
Console.WriteLine(reno.GetInfo());
Console.WriteLine(fiat.GetInfo());
Console.WriteLine(gazel.GetInfo());

Console.WriteLine("\n===== ВЫБОР АВТОМОБИЛЕЙ =====");
Console.WriteLine("1. Ferrari SF90");
Console.WriteLine("2. Renault Logan");
Console.WriteLine("3. Fiat Ducato");
Console.WriteLine("4. ГАЗель City");

Console.Write("Выберите первый автомобиль (1-4): ");
int c1 = int.Parse(Console.ReadLine());
Console.Write("Выберите второй автомобиль (1-4): ");
int c2 = int.Parse(Console.ReadLine());

Car car1 = GetCar(c1, ferrari, reno, fiat, gazel);
Car car2 = GetCar(c2, ferrari, reno, fiat, gazel);

if (car1 == null || car2 == null)
{
    Console.WriteLine("Неверный выбор!");
    return;
}

Race race = new Race();
race.AddParticipant(car1);
race.AddParticipant(car2);

race.RaceFinished += winner => Console.WriteLine($"{winner.Stamp} {winner.Model} – чемпион гонки!");

race.Start();

return;
static Car? GetCar(int choice, SportCar ferrari, PassengerCar reno, CargoCar fiat, BusCar gazel)
{
    return choice switch
    {
        1 => ferrari,
        2 => reno,
        3 => fiat,
        4 => gazel,
        _ => null
    };
}


/*using CarRacing;
using System.Collections;
using System.Reflection;

SportCar ferrari = new SportCar("Ferrari","SF90", 340, 1704);
Console.WriteLine(ferrari.SportCarInfo());

PassengerCar reno = new PassengerCar("Renault","Logan", 180, 1050);
Console.WriteLine(reno.PassengerCarInfo());
CargoCar fiat = new CargoCar("Fiat","Ducato", 155, 2770);
Console.WriteLine(fiat.CargoCarInfo());

BusCar gazel = new BusCar("ГАЗель","City", 115, 4950);
Console.WriteLine(gazel.BusCarInfo());

Console.WriteLine();

Menu();

Console.WriteLine();

Console.Write("Выберете автомобиль для гонки: ");
var enter1 = Convert.ToInt32(Console.ReadLine());
InputCar(enter1);

Console.WriteLine();

Menu();

Console.WriteLine();

Console.Write("Выберете автомобиль для гонки: ");
var enter2 = Convert.ToInt32(Console.ReadLine());
InputCar(enter2);

Console.WriteLine();

Console.WriteLine("Гонка началась!");
InputCar(enter1);
InputCar(enter2);



return;

int RandomSpeed(int from, int before)
{
    Random random = new Random();
    return random.Next(from, before);
}

void Menu()
{
    Console.WriteLine("===== Выбор авто =====");
    Console.WriteLine("1. Ferrari SF90");
    Console.WriteLine("2. Renault Logan");
    Console.WriteLine("3. Fiat Ducato");
    Console.WriteLine("4. ГАЗель City");
}

int InputCar(int enter)
{
    switch (enter)
    {
        case 1:
            Console.WriteLine(ferrari.StartSportCar());
            break;
        case 2:
            Console.WriteLine(reno.StartPassengerCar());
            break;
        case 3:
            Console.WriteLine(fiat.StartCargoCar());
            break;
        case 4:
            Console.WriteLine(gazel.StartBusCar());
            break;
        default:
            Console.WriteLine("Неверный выбор.");
            break;
    }
    return enter;
}*/