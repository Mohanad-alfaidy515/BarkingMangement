using BarkingMangement.Factory.interfaceies;
using BarkingMangement.Factory.Models;
using BarkingMangement.Strategy.Interfaceies;
using BarkingMangement.Strategy.Models;
using System;

namespace BarkingMangement
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var parking = ParkingLotSingleton.GetInstance();
            IcarFactory factory = new CarFactory();
            IpricingStrategy PricingStrategy;

            while (true)
            {
                parking.ShowStatus();
                Console.WriteLine("\nChoose an action:");
                Console.WriteLine("1 - Park a car");
                Console.WriteLine("2 - Remove a car");
                Console.WriteLine("3 - Search a car");
                Console.WriteLine("4 - Exit");

                string choice = Console.ReadLine()!;
                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Car Type (Sedan/SUV/Truck): ");
                        string carType = Console.ReadLine()!;

                        Console.Write("Enter Car Name: ");
                        string carName = Console.ReadLine()!;

                        Console.Write("Enter Car Model: ");
                        int carModel = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Max Speed: ");
                        double maxSpeed = Convert.ToDouble(Console.ReadLine());

                        Console.Write("Enter Car Color: ");
                        string carColor = Console.ReadLine()!;

                        Console.Write("Please enter Hour expected to park : ");
                        int Hour = Convert.ToInt32(Console.ReadLine());

                        Icar car = factory.CreateCar(carType, carName, carModel, carColor, maxSpeed);
                        parking.ParkCar(car);

                       
                        if (car is Sedan)
                            PricingStrategy = new SedanPricingStrategy();
                        else if (car is SUV)
                            PricingStrategy = new SuvPricingStrategy();
                        else
                            PricingStrategy = new TruckPricingStrategy();

                        parking.SetPricingStrategy(PricingStrategy);

                        double basePrice = parking.CalculateFess(Hour);
                        Console.WriteLine($"Base Price : {basePrice} $");
                        Console.WriteLine("Choose Customer Type:");
                        Console.WriteLine("1-VIP");
                        Console.WriteLine("2-Silver");
                        Console.WriteLine("3-NewOne");

                        string customerType = Console.ReadLine()!;
                        IparkingDiscountStrategy discountStrategy;


                        if (customerType == "1")
                            discountStrategy = new VipDicountStrategy();
                        else if (customerType == "2")
                            discountStrategy = new SilverDiscountStrategy();
                        else
                            discountStrategy = new NewDiscountStrategy();

                        parking.SetDicount(discountStrategy);

                        double finalPrice = parking.CalculateafterDiscount(basePrice);
                        Console.WriteLine($"Final Price After Discount : {finalPrice} $");

                        break;

                    case "2":
                        parking.RemoveCar();
                        break;
                    case "3":
                        Console.Write("Enter Car Name: ");
                        string searchName = Console.ReadLine()!;
                        Console.Write("Enter Car Model: ");
                        int searchModel = Convert.ToInt32(Console.ReadLine());
                        parking.Search(searchName, searchModel);
                        break;

                    case "4":
                        Console.WriteLine("Exiting...");
                        return;

                    default:
                        Console.WriteLine("Invalid choice! Try again.");
                        break;
                }

                Console.WriteLine("\n--------------------------\n");
            }
        }
    }
}